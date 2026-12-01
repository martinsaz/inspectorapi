using checklistWs.Models.Comercial;

namespace checklistWs.Services.Comercial;

public sealed record ComercialPaymentCapabilityContext(
    Guid IdEmpresa,
    Guid IdSucursal,
    Guid? IdCliente,
    Guid IdUsuario,
    ComercialPagoCommand Pago);

public interface IComercialPaymentCapabilityAdapter
{
    ComercialFormaPagoFamilia Family { get; }
    Task ValidateAsync(ComercialPaymentCapabilityContext context, CancellationToken cancellationToken = default);
}

public sealed record ComercialPaymentApplicationContext(
    Guid IdEmpresa,
    Guid IdSucursal,
    Guid? IdCliente,
    Guid IdUsuario,
    Guid IdVenta,
    ComercialPagoCommand Pago,
    IComercialTransaction Transaction);

/// <summary>
/// Las capacidades que consumen saldo o crean cartera deben revalidar y aplicar
/// dentro de la misma transacción Serializable que crea la venta. Una validación
/// previa por sí sola no habilita la familia por riesgo de doble consumo.
/// </summary>
public interface IComercialTransactionalPaymentCapabilityAdapter : IComercialPaymentCapabilityAdapter
{
    Task ApplyAsync(ComercialPaymentApplicationContext context, CancellationToken cancellationToken = default);
}

/// <summary>
/// Exige un adaptador real para capacidades con contratos externos. Las formas
/// básicas conservan la validación monetaria central; ninguna capacidad avanzada
/// se degrada silenciosamente a un pago genérico.
/// </summary>
public sealed class ComercialPaymentCapabilityRegistry
{
    private readonly IReadOnlyDictionary<ComercialFormaPagoFamilia, IComercialPaymentCapabilityAdapter> _adapters;

    public ComercialPaymentCapabilityRegistry(IEnumerable<IComercialPaymentCapabilityAdapter>? adapters = null)
    {
        IComercialPaymentCapabilityAdapter[] values = (adapters ?? Array.Empty<IComercialPaymentCapabilityAdapter>()).ToArray();
        if (values.GroupBy(item => item.Family).Any(group => group.Count() > 1))
            throw new ComercialDomainException("CAPACIDAD_PAGO_DUPLICADA");
        _adapters = values.ToDictionary(item => item.Family);
    }

    public async Task ValidateAsync(
        Guid idEmpresa,
        Guid idSucursal,
        Guid? idCliente,
        Guid idUsuario,
        IReadOnlyCollection<ComercialPagoCommand>? payments,
        CancellationToken cancellationToken = default)
    {
        if (idEmpresa == Guid.Empty || idSucursal == Guid.Empty || idUsuario == Guid.Empty)
            throw new ComercialDomainException("CONTEXTO_PAGO_INVALIDO");

        foreach (ComercialPagoCommand payment in payments ?? Array.Empty<ComercialPagoCommand>())
        {
            if (payment == null)
                throw new ComercialDomainException("PAGO_INVALIDO");
            if (!Enum.IsDefined(payment.Familia))
                throw new ComercialDomainException("FORMA_PAGO_FAMILIA_INVALIDA");
            if (!RequiresAdapter(payment.Familia)) continue;
            if (!_adapters.TryGetValue(payment.Familia, out IComercialPaymentCapabilityAdapter? adapter)
                || adapter is not IComercialTransactionalPaymentCapabilityAdapter)
                throw new ComercialDomainException(UnavailableCode(payment.Familia));
            await adapter.ValidateAsync(new ComercialPaymentCapabilityContext(
                idEmpresa, idSucursal, idCliente, idUsuario, payment), cancellationToken);
        }
    }

    public async Task ApplyAsync(
        Guid idEmpresa,
        Guid idSucursal,
        Guid? idCliente,
        Guid idUsuario,
        Guid idVenta,
        IReadOnlyCollection<ComercialPagoCommand>? payments,
        IComercialTransaction transaction,
        CancellationToken cancellationToken = default)
    {
        if (idVenta == Guid.Empty || transaction == null)
            throw new ComercialDomainException("CONTEXTO_APLICACION_PAGO_INVALIDO");
        foreach (ComercialPagoCommand payment in payments ?? Array.Empty<ComercialPagoCommand>())
        {
            if (!RequiresAdapter(payment.Familia)) continue;
            if (!_adapters.TryGetValue(payment.Familia, out IComercialPaymentCapabilityAdapter? adapter)
                || adapter is not IComercialTransactionalPaymentCapabilityAdapter transactional)
                throw new ComercialDomainException(UnavailableCode(payment.Familia));
            await transactional.ApplyAsync(new ComercialPaymentApplicationContext(
                idEmpresa,idSucursal,idCliente,idUsuario,idVenta,payment,transaction),cancellationToken);
        }
    }

    public static bool RequiresAdapter(ComercialFormaPagoFamilia family)
        => family is ComercialFormaPagoFamilia.CuponGiftCard
            or ComercialFormaPagoFamilia.Credito
            or ComercialFormaPagoFamilia.Monedero
            or ComercialFormaPagoFamilia.Fiscal
            or ComercialFormaPagoFamilia.Billetiza;

    public ComercialPaymentCapabilityAvailability GetAvailability(ComercialFormaPagoFamilia family)
    {
        if (!Enum.IsDefined(family))
            return new(false, "FORMA_PAGO_FAMILIA_INVALIDA");
        return !RequiresAdapter(family) || (_adapters.TryGetValue(family,out IComercialPaymentCapabilityAdapter? adapter)
            && adapter is IComercialTransactionalPaymentCapabilityAdapter)
            ? new(true, null)
            : new(false, UnavailableCode(family));
    }

    private static string UnavailableCode(ComercialFormaPagoFamilia family) => family switch
    {
        ComercialFormaPagoFamilia.CuponGiftCard => "CAPACIDAD_CUPON_GIFTCARD_NO_CONFIGURADA",
        ComercialFormaPagoFamilia.Credito => "CAPACIDAD_CREDITO_NO_CONFIGURADA",
        ComercialFormaPagoFamilia.Monedero => "CAPACIDAD_MONEDERO_NO_CONFIGURADA",
        ComercialFormaPagoFamilia.Fiscal => "CAPACIDAD_FISCAL_NO_CONFIGURADA",
        ComercialFormaPagoFamilia.Billetiza => "CAPACIDAD_BILLETIZA_NO_CONFIGURADA",
        _ => "CAPACIDAD_PAGO_NO_CONFIGURADA"
    };
}

public sealed record ComercialPaymentCapabilityAvailability(bool Disponible, string? CodigoNoDisponible);
