namespace checklistWs.Models.Comercial;

public sealed class ComercialLineaApiRequest
{
    public byte TipoIdentidad { get; init; }
    public Guid IdProductoServicio { get; init; }
    public Guid? IdVariante { get; init; }
    public Guid? IdPresentacionVenta { get; init; }
    public decimal Cantidad { get; init; }
    public decimal DescuentoAdicionalPct { get; init; }
    public int ListaPrecioNivel { get; init; } = 1;
}

public sealed class ComercialPedidoApiRequest
{
    public Guid IdCliente { get; init; }
    public Guid IdSucursal { get; init; }
    public Guid IdVendedor { get; init; }
    public Guid? IdCotizacion { get; init; }
    public Guid IdCaja { get; init; }
    public string OperationKey { get; init; } = string.Empty;
    public IReadOnlyList<ComercialLineaApiRequest> Lineas { get; init; } = Array.Empty<ComercialLineaApiRequest>();
}

public sealed class ComercialPagoApiRequest { public Guid IdFormaPago { get; init; } public decimal Monto { get; init; } public string Referencia { get; init; } = string.Empty; }
public sealed class ComercialDocumentoApiRequest { public Guid IdDocumento { get; init; } }
public sealed class ComercialPedidoReferenciaApiRequest { public Guid IdPedido { get; init; } public IReadOnlyList<Guid> IdsPedidoDetalle { get; init; } = Array.Empty<Guid>(); }

public sealed class ComercialVentaApiRequest
{
    public Guid IdSucursal { get; init; }
    public Guid? IdCliente { get; init; }
    public Guid IdVendedor { get; init; }
    public Guid IdCaja { get; init; }
    public byte Origen { get; init; } = 1;
    public string OperationKey { get; init; } = string.Empty;
    public IReadOnlyList<ComercialLineaApiRequest> Lineas { get; init; } = Array.Empty<ComercialLineaApiRequest>();
    public IReadOnlyList<ComercialPedidoReferenciaApiRequest> Pedidos { get; init; } = Array.Empty<ComercialPedidoReferenciaApiRequest>();
    public IReadOnlyList<ComercialPagoApiRequest> Pagos { get; init; } = Array.Empty<ComercialPagoApiRequest>();
    public IReadOnlyList<ComercialDocumentoApiRequest> Documentos { get; init; } = Array.Empty<ComercialDocumentoApiRequest>();
}

public sealed class ComercialDevolucionLineaApiRequest { public Guid IdVentaDetalle { get; init; } public Guid IdMotivoDevolucion { get; init; } public string Observaciones { get; init; } = string.Empty; }
public sealed class ComercialDevolucionApiRequest
{
    public Guid IdVenta { get; init; }
    public Guid IdSucursalOperacion { get; init; }
    public Guid IdVendedor { get; init; }
    public Guid IdCaja { get; init; }
    public string OperationKey { get; init; } = string.Empty;
    public IReadOnlyList<ComercialDevolucionLineaApiRequest> Lineas { get; init; } = Array.Empty<ComercialDevolucionLineaApiRequest>();
}

public sealed class ComercialCancelacionApiRequest { public string OperationKey { get; init; } = string.Empty; }
public sealed class ComercialCapacidadVendedorApiRequest { public Guid IdSucursal { get; init; } public Guid IdUsuario { get; init; } public bool Activo { get; init; } }
public sealed class ComercialAsistenciaApiRequest { public Guid IdSucursal { get; init; } public Guid IdUsuario { get; init; } public byte TipoMovimiento { get; init; } public string OperationKey { get; init; } = string.Empty; }
public sealed class ComercialPoliticaDevolucionApiRequest { public Guid IdSucursal { get; init; } public int? DiasParaDevolver { get; init; } }
public sealed class ComercialCajaAdminApiRequest
{
    public Guid? Id { get; init; }
    public Guid IdSucursal { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public bool Activo { get; init; } = true;
}
public sealed class ComercialMotivoDevolucionAdminApiRequest
{
    public Guid? Id { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public bool TipoDefecto { get; init; }
    public bool Activo { get; init; } = true;
}
public sealed class ComercialFormaPagoAdminApiRequest
{
    public Guid? Id { get; init; }
    public string Clave { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public byte Familia { get; init; }
    public bool RequiereReferencia { get; init; }
    public bool PermiteCambio { get; init; }
    public bool Activo { get; init; } = true;
    public Guid IdSucursal { get; init; }
    public bool DisponibleSucursal { get; init; }
    public string? ClaveFiscal { get; init; }
    public string? MetodoFiscal { get; init; }
}

public sealed record ComercialCatalogOption(Guid Id,string Codigo,string Nombre);
public sealed record ComercialIdentityCatalogOption(byte TipoIdentidad,Guid IdProductoServicio,Guid? IdVariante,Guid? IdPresentacionVenta,string Codigo,string Nombre,bool PermiteDecimales,decimal Precio,int ListaPrecioNivel,Guid IdListaPrecio);

