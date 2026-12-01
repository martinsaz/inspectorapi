using System.Data;
using System.Data.SqlClient;
using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

/// <summary>
/// Fuente SQL única para catálogo y confirmación de vendedor. No infiere la
/// capacidad desde Rol/Puesto y nunca crea asistencia o asignaciones.
/// </summary>
public sealed class SqlComercialSellerEligibilitySource : IComercialSellerEligibilitySource
{
    private readonly ITenantSqlConnectionFactory _connections;
    private readonly TenantDatabaseDescriptor _tenant;

    public SqlComercialSellerEligibilitySource(
        ITenantSqlConnectionFactory connections,
        TenantDatabaseDescriptor tenant)
    {
        _connections = connections;
        _tenant = tenant;
    }

    public async Task<IReadOnlyCollection<ComercialSellerEligibilitySnapshot>> GetCandidatesAsync(
        Guid idEmpresa,
        Guid idSucursal,
        DateOnly businessDate,
        CancellationToken cancellationToken = default)
    {
        EnsureTenant(idEmpresa);
        const string sql = BaseSelect + @"
WHERE u.idEmpresa=@Empresa AND u.idSucursal=@Sucursal
ORDER BY u.Nombre,u.apellidoPaterno,u.apellidoMaterno,u.id;";
        return await QueryAsync(sql, idEmpresa, idSucursal, businessDate, null, cancellationToken);
    }

    public async Task<ComercialSellerEligibilitySnapshot?> GetCandidateAsync(
        Guid idEmpresa,
        Guid idSucursal,
        Guid idUsuario,
        DateOnly businessDate,
        CancellationToken cancellationToken = default)
    {
        EnsureTenant(idEmpresa);
        const string sql = BaseSelect + @"
WHERE u.idEmpresa=@Empresa AND u.idSucursal=@Sucursal AND u.id=@Usuario;";
        IReadOnlyCollection<ComercialSellerEligibilitySnapshot> rows =
            await QueryAsync(sql, idEmpresa, idSucursal, businessDate, idUsuario, cancellationToken);
        return rows.SingleOrDefault();
    }

    private async Task<IReadOnlyCollection<ComercialSellerEligibilitySnapshot>> QueryAsync(
        string sql,
        Guid idEmpresa,
        Guid idSucursal,
        DateOnly businessDate,
        Guid? idUsuario,
        CancellationToken cancellationToken)
    {
        try
        {
            await using SqlConnection connection = _connections.CreateConnection(_tenant);
            await connection.OpenAsync(cancellationToken);
            using SqlCommand command = new(sql, connection);
            command.Parameters.Add("@Empresa", SqlDbType.UniqueIdentifier).Value = idEmpresa;
            command.Parameters.Add("@Sucursal", SqlDbType.UniqueIdentifier).Value = idSucursal;
            command.Parameters.Add("@Fecha", SqlDbType.Date).Value = businessDate.ToDateTime(TimeOnly.MinValue);
            if (idUsuario.HasValue)
                command.Parameters.Add("@Usuario", SqlDbType.UniqueIdentifier).Value = idUsuario.Value;

            List<ComercialSellerEligibilitySnapshot> result = new();
            using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken)) result.Add(Read(reader));
            return result;
        }
        catch (SqlException ex) when (ex.Number is 207 or 208)
        {
            throw new ComercialDomainException("VENDEDORES_ASISTENCIA_NO_CONFIGURADA");
        }
    }

    private static ComercialSellerEligibilitySnapshot Read(SqlDataReader reader)
    {
        var user = new ComercialSellerUserSnapshot(
            reader.GetGuid(0), reader.GetGuid(1), reader.IsDBNull(2) ? null : reader.GetGuid(2),
            reader.GetString(3), reader.GetBoolean(4), reader.IsDBNull(5) ? null : reader.GetBoolean(5),
            reader.IsDBNull(6) ? null : reader.GetBoolean(6));
        ComercialSellerCapabilitySnapshot? capability = reader.IsDBNull(7) ? null : new(
            reader.GetGuid(7), reader.GetGuid(8), (ComercialUsuarioCapacidad)reader.GetByte(9),
            reader.GetBoolean(10), reader.GetDateTime(11), reader.IsDBNull(12) ? null : reader.GetDateTime(12));
        ComercialSellerAttendanceSnapshot? movement = reader.IsDBNull(13) ? null : new(
            reader.GetGuid(13), reader.GetGuid(14), reader.GetGuid(15), reader.GetGuid(16),
            (AsistenciaTipoMovimiento)reader.GetByte(17), reader.GetDateTime(18),
            DateOnly.FromDateTime(reader.GetDateTime(19)));
        return new(user, capability, movement);
    }

    private void EnsureTenant(Guid idEmpresa)
    {
        if (idEmpresa == Guid.Empty || idEmpresa != _tenant.IdEmpresa)
            throw new ComercialDomainException("COMERCIAL_TENANT_MISMATCH");
    }

    private const string BaseSelect = @"
SELECT u.idEmpresa,u.id,u.idSucursal,
       LTRIM(RTRIM(CONCAT(ISNULL(u.Nombre,N''),N' ',ISNULL(u.apellidoPaterno,N''),N' ',ISNULL(u.apellidoMaterno,N'')))) Nombre,
       CONVERT(bit,ISNULL(u.borrado,0)),CONVERT(bit,u.Estado),CONVERT(bit,u.Estatus),
       cap.idEmpresa,cap.idUsuario,cap.Capacidad,cap.Activo,cap.VigenteDesdeUtc,cap.VigenteHastaUtc,
       mov.id,mov.idEmpresa,mov.idUsuario,mov.idSucursal,mov.TipoMovimiento,mov.FechaHoraUtc,mov.FechaNegocioLocal
FROM dbo.Usuarios u
LEFT JOIN dbo.ComercialUsuariosCapacidades cap
  ON cap.idEmpresa=u.idEmpresa AND cap.idUsuario=u.id AND cap.Capacidad=1
OUTER APPLY (
    SELECT TOP(1) a.id,a.idEmpresa,a.idUsuario,a.idSucursal,a.TipoMovimiento,a.FechaHoraUtc,a.FechaNegocioLocal
    FROM dbo.UsuariosAsistenciaMovimientos a
    WHERE a.idEmpresa=u.idEmpresa AND a.idUsuario=u.id AND a.FechaNegocioLocal=@Fecha
    ORDER BY a.FechaHoraUtc DESC,a.id DESC
) mov ";
}
