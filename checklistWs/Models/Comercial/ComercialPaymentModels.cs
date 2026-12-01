namespace checklistWs.Models.Comercial;

public enum ComercialFormaPagoFamilia : byte
{
    Efectivo = 1,
    Cheque = 2,
    Tarjeta = 3,
    CuponGiftCard = 4,
    Credito = 5,
    Monedero = 6,
    DepositoGiro = 7,
    ValeDespensa = 8,
    Fiscal = 9,
    Billetiza = 10,
    Otra = 11
}

public enum ComercialDocumentoEstado : byte
{
    Vigente = 1,
    Consumido = 2,
    Cancelado = 3
}

public sealed record ComercialPagoCommand(Guid IdFormaPago, string Clave, ComercialFormaPagoFamilia Familia, decimal Monto, string Referencia = "",string? ClaveFiscal=null,string? MetodoFiscal=null);

public sealed record ComercialDocumentoSnapshot(
    Guid Id,
    ComercialDocumentoTipo Tipo,
    ComercialDocumentoEstado Estado,
    string Folio,
    decimal ImporteOriginal,
    decimal ImporteDisponible);

public sealed record ComercialDocumentoAplicacionCommand(ComercialDocumentoSnapshot Documento, decimal MontoSolicitado);

public sealed record ComercialCobroPlan(
    IReadOnlyList<ComercialPagoCommand> Pagos,
    IReadOnlyList<ComercialDocumentoAplicacionCommand> Documentos,
    decimal TotalPagos,
    decimal TotalDocumentos,
    decimal TotalCubierto,
    decimal Cambio,
    decimal ValeSobrante);
