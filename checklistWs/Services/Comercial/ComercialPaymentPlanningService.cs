using checklistWs.Models.Comercial;

namespace checklistWs.Services.Comercial;

/// <summary>
/// Reglas comprobadas en sazapi para cobertura del cobro. Las validaciones externas
/// de crédito, monedero, gift card, Billetiza y fiscal permanecen en adaptadores de
/// capacidad; este servicio nunca las convierte en pagos genéricos sin validar.
/// </summary>
public sealed class ComercialPaymentPlanningService
{
    public ComercialCobroPlan Plan(
        decimal totalVenta,
        IReadOnlyList<ComercialPagoCommand>? payments,
        IReadOnlyList<ComercialDocumentoAplicacionCommand>? documents)
    {
        if (totalVenta < 0m) throw new ComercialDomainException("VENTA_TOTAL_INVALIDO");
        ComercialPagoCommand[] pagos = (payments ?? Array.Empty<ComercialPagoCommand>()).ToArray();
        ComercialDocumentoAplicacionCommand[] docs = (documents ?? Array.Empty<ComercialDocumentoAplicacionCommand>()).ToArray();
        if (pagos.Any(p => p == null))
            throw new ComercialDomainException("PAGO_INVALIDO");
        if (pagos.Any(p => !Enum.IsDefined(p.Familia)))
            throw new ComercialDomainException("FORMA_PAGO_FAMILIA_INVALIDA");
        if (pagos.Any(p => p.IdFormaPago == Guid.Empty || string.IsNullOrWhiteSpace(p.Clave) || p.Monto <= 0m))
            throw new ComercialDomainException("PAGO_INVALIDO");
        if (pagos.GroupBy(p => p.IdFormaPago).Any(group => group.Count() > 1))
            throw new ComercialDomainException("PAGO_DUPLICADO");
        if (docs.GroupBy(d => d.Documento.Id).Any(group => group.Count() > 1))
            throw new ComercialDomainException("DOCUMENTO_DUPLICADO");

        decimal documentsValidated = 0m;
        decimal paymentsValidated = Money(pagos.Sum(p => p.Monto));
        foreach (ComercialDocumentoAplicacionCommand application in docs)
        {
            if (application?.Documento == null)
                throw new ComercialDomainException("DOCUMENTO_INVALIDO");
            if (Money(paymentsValidated + documentsValidated) >= totalVenta)
                throw new ComercialDomainException("VENTA_YA_CUBIERTA_DOCUMENTO_NO_PERMITIDO");
            ComercialDocumentoSnapshot doc = application.Documento;
            if (doc.Id == Guid.Empty || doc.Tipo is not (ComercialDocumentoTipo.NotaCredito or ComercialDocumentoTipo.Vale))
                throw new ComercialDomainException("DOCUMENTO_INVALIDO");
            if (doc.Estado != ComercialDocumentoEstado.Vigente)
                throw new ComercialDomainException("DOCUMENTO_NO_VIGENTE");
            if (doc.ImporteOriginal <= 0m || doc.ImporteDisponible != doc.ImporteOriginal || application.MontoSolicitado != doc.ImporteDisponible)
                throw new ComercialDomainException("DOCUMENTO_CONSUMO_TOTAL_REQUERIDO");
            documentsValidated = Money(documentsValidated + doc.ImporteDisponible);
        }

        decimal totalPagos = paymentsValidated;
        decimal totalDocumentos = documentsValidated;
        decimal totalTarjeta = Money(pagos.Where(p => p.Familia == ComercialFormaPagoFamilia.Tarjeta).Sum(p => p.Monto));
        decimal totalEfectivo = Money(pagos.Where(p => p.Familia == ComercialFormaPagoFamilia.Efectivo).Sum(p => p.Monto));
        if (totalTarjeta > totalVenta) throw new ComercialDomainException("TARJETA_EXCEDE_TOTAL");

        decimal covered = Money(totalPagos + totalDocumentos);
        if (covered < totalVenta) throw new ComercialDomainException("MONTO_PAGADO_INSUFICIENTE");
        decimal excess = Money(covered - totalVenta);
        decimal change = 0m;
        decimal voucher = 0m;
        if (excess > 0m)
        {
            if (totalEfectivo > 0m) change = excess;
            else if (totalDocumentos > 0m) voucher = excess;
            else throw new ComercialDomainException("SOBRANTE_SIN_EFECTIVO_NI_DOCUMENTO");
        }

        return new ComercialCobroPlan(pagos, docs, totalPagos, totalDocumentos, covered, change, voucher);
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
