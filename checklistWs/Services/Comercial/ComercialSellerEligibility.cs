using checklistWs.Models.Comercial;

namespace checklistWs.Services.Comercial;

public enum ComercialUsuarioCapacidad : byte
{
    Vendedor = 1
}

public enum AsistenciaTipoMovimiento : byte
{
    Entrada = 1,
    Salida = 2
}

public sealed record ComercialSellerUserSnapshot(
    Guid IdEmpresa,
    Guid IdUsuario,
    Guid? IdSucursal,
    string Nombre,
    bool Borrado,
    bool? Estado,
    bool? Estatus);

public sealed record ComercialSellerCapabilitySnapshot(
    Guid IdEmpresa,
    Guid IdUsuario,
    ComercialUsuarioCapacidad Capacidad,
    bool Activo,
    DateTime VigenteDesdeUtc,
    DateTime? VigenteHastaUtc);

public sealed record ComercialSellerAttendanceSnapshot(
    Guid Id,
    Guid IdEmpresa,
    Guid IdUsuario,
    Guid IdSucursal,
    AsistenciaTipoMovimiento TipoMovimiento,
    DateTime FechaHoraUtc,
    DateOnly FechaNegocioLocal);

/// <summary>
/// Snapshot ya unido por infraestructura. LastMovement debe ser el movimiento
/// autoritativo ordenado por FechaHoraUtc DESC, id DESC para el día solicitado.
/// </summary>
public sealed record ComercialSellerEligibilitySnapshot(
    ComercialSellerUserSnapshot User,
    ComercialSellerCapabilitySnapshot? Capability,
    ComercialSellerAttendanceSnapshot? LastMovement);

public sealed record ComercialSellerOption(Guid IdUsuario, string Nombre);

public sealed record ComercialSellerEligibilityResult(bool IsEligible, string Code, ComercialSellerOption? Seller)
{
    public static ComercialSellerEligibilityResult Eligible(ComercialSellerUserSnapshot user)
        => new(true, "OK", new ComercialSellerOption(user.IdUsuario, user.Nombre.Trim()));

    public static ComercialSellerEligibilityResult Rejected(string code) => new(false, code, null);
}

public interface IComercialSellerEligibilitySource
{
    Task<IReadOnlyCollection<ComercialSellerEligibilitySnapshot>> GetCandidatesAsync(
        Guid idEmpresa,
        Guid idSucursal,
        DateOnly businessDate,
        CancellationToken cancellationToken = default);

    Task<ComercialSellerEligibilitySnapshot?> GetCandidateAsync(
        Guid idEmpresa,
        Guid idSucursal,
        Guid idUsuario,
        DateOnly businessDate,
        CancellationToken cancellationToken = default);
}

public interface IComercialSellerEligibilityProvider
{
    Task<IReadOnlyList<ComercialSellerOption>> GetEligibleAsync(
        Guid idEmpresa,
        Guid idSucursal,
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default);

    Task<ComercialSellerEligibilityResult> EvaluateAsync(
        Guid idEmpresa,
        Guid idSucursal,
        Guid idUsuario,
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default);

    Task<ComercialSellerOption> EnsureEligibleAsync(
        Guid idEmpresa,
        Guid idSucursal,
        Guid idUsuario,
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Regla única para catálogo y confirmación. No concede permisos de pantalla y
/// no usa puesto/rol/cajero como fallback de vendedor.
/// </summary>
public sealed class ComercialSellerEligibilityProvider : IComercialSellerEligibilityProvider
{
    private readonly IComercialSellerEligibilitySource _source;
    private readonly TimeZoneInfo _businessTimeZone;

    public ComercialSellerEligibilityProvider(
        IComercialSellerEligibilitySource source,
        TimeZoneInfo? businessTimeZone = null)
    {
        _source = source ?? throw new ArgumentNullException(nameof(source));
        _businessTimeZone = businessTimeZone ?? ResolveMexicoCityTimeZone();
    }

    public async Task<IReadOnlyList<ComercialSellerOption>> GetEligibleAsync(
        Guid idEmpresa,
        Guid idSucursal,
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(idEmpresa, idSucursal);
        DateOnly date = GetBusinessDate(utcNow, _businessTimeZone);
        IReadOnlyCollection<ComercialSellerEligibilitySnapshot> candidates =
            await _source.GetCandidatesAsync(idEmpresa, idSucursal, date, cancellationToken);

        return candidates
            .Select(snapshot => Evaluate(snapshot, idEmpresa, idSucursal, date, utcNow.UtcDateTime))
            .Where(result => result.IsEligible)
            .Select(result => result.Seller!)
            .OrderBy(result => result.Nombre, StringComparer.OrdinalIgnoreCase)
            .ThenBy(result => result.IdUsuario)
            .ToArray();
    }

    public async Task<ComercialSellerEligibilityResult> EvaluateAsync(
        Guid idEmpresa,
        Guid idSucursal,
        Guid idUsuario,
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(idEmpresa, idSucursal);
        if (idUsuario == Guid.Empty)
            return ComercialSellerEligibilityResult.Rejected("VENDEDOR_REQUERIDO");

        DateOnly date = GetBusinessDate(utcNow, _businessTimeZone);
        ComercialSellerEligibilitySnapshot? snapshot =
            await _source.GetCandidateAsync(idEmpresa, idSucursal, idUsuario, date, cancellationToken);
        return snapshot == null
            ? ComercialSellerEligibilityResult.Rejected("VENDEDOR_NO_ELEGIBLE")
            : Evaluate(snapshot, idEmpresa, idSucursal, date, utcNow.UtcDateTime);
    }

    public async Task<ComercialSellerOption> EnsureEligibleAsync(
        Guid idEmpresa,
        Guid idSucursal,
        Guid idUsuario,
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default)
    {
        ComercialSellerEligibilityResult result = await EvaluateAsync(
            idEmpresa, idSucursal, idUsuario, utcNow, cancellationToken);
        return result.IsEligible
            ? result.Seller!
            : throw new ComercialDomainException(result.Code);
    }

    public static DateOnly GetBusinessDate(DateTimeOffset instant, TimeZoneInfo businessTimeZone)
    {
        if (businessTimeZone == null) throw new ArgumentNullException(nameof(businessTimeZone));
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, businessTimeZone).DateTime);
    }

    public static ComercialSellerAttendanceSnapshot? SelectLastMovement(
        IEnumerable<ComercialSellerAttendanceSnapshot> movements,
        Guid idEmpresa,
        Guid idUsuario,
        DateOnly businessDate)
    {
        ArgumentNullException.ThrowIfNull(movements);
        return movements
            .Where(x => x.IdEmpresa == idEmpresa && x.IdUsuario == idUsuario && x.FechaNegocioLocal == businessDate)
            .OrderByDescending(x => x.FechaHoraUtc)
            .ThenByDescending(x => x.Id)
            .FirstOrDefault();
    }

    public static ComercialSellerEligibilityResult Evaluate(
        ComercialSellerEligibilitySnapshot snapshot,
        Guid expectedTenant,
        Guid expectedBranch,
        DateOnly expectedBusinessDate,
        DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ComercialSellerUserSnapshot user = snapshot.User;
        if (user.IdEmpresa != expectedTenant || user.IdUsuario == Guid.Empty)
            return ComercialSellerEligibilityResult.Rejected("VENDEDOR_NO_ELEGIBLE");
        if (user.Borrado || !(user.Estado == true || user.Estatus == true))
            return ComercialSellerEligibilityResult.Rejected("VENDEDOR_INACTIVO");
        if (user.IdSucursal != expectedBranch)
            return ComercialSellerEligibilityResult.Rejected("VENDEDOR_SUCURSAL_NO_COINCIDE");

        ComercialSellerCapabilitySnapshot? capability = snapshot.Capability;
        if (capability == null || capability.IdEmpresa != expectedTenant || capability.IdUsuario != user.IdUsuario ||
            capability.Capacidad != ComercialUsuarioCapacidad.Vendedor || !capability.Activo ||
            capability.VigenteDesdeUtc > utcNow ||
            (capability.VigenteHastaUtc.HasValue && capability.VigenteHastaUtc.Value < utcNow))
            return ComercialSellerEligibilityResult.Rejected("VENDEDOR_CAPACIDAD_REQUERIDA");

        ComercialSellerAttendanceSnapshot? movement = snapshot.LastMovement;
        if (movement == null || movement.IdEmpresa != expectedTenant || movement.IdUsuario != user.IdUsuario ||
            movement.IdSucursal != expectedBranch || movement.FechaNegocioLocal != expectedBusinessDate ||
            movement.TipoMovimiento != AsistenciaTipoMovimiento.Entrada)
            return ComercialSellerEligibilityResult.Rejected("VENDEDOR_SIN_ENTRADA_ABIERTA");

        if (string.IsNullOrWhiteSpace(user.Nombre))
            return ComercialSellerEligibilityResult.Rejected("VENDEDOR_NO_ELEGIBLE");
        return ComercialSellerEligibilityResult.Eligible(user);
    }

    private static void ValidateRequest(Guid idEmpresa, Guid idSucursal)
    {
        if (idEmpresa == Guid.Empty) throw new ComercialDomainException("EMPRESA_REQUERIDA");
        if (idSucursal == Guid.Empty) throw new ComercialDomainException("SUCURSAL_REQUERIDA");
    }

    private static TimeZoneInfo ResolveMexicoCityTimeZone()
    {
        foreach (string id in new[] { "America/Mexico_City", "Central Standard Time (Mexico)" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }
        throw new InvalidOperationException("MEXICO_CITY_TIMEZONE_NOT_AVAILABLE");
    }
}
