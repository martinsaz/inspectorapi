using checklistWs.Services.Tenant;

namespace checklistWs.Models.Comercial
{
    public enum ComercialOrigenVenta : byte
    {
        Libre = 1,
        Pedido = 2
    }

    public enum ComercialEfectoInventarioTipo : byte
    {
        SalidaVenta = 1,
        EntradaDevolucion = 2
    }

    public sealed record ComercialIdentidad(
        ComercialTipoIdentidad TipoIdentidad,
        Guid IdProductoServicio,
        byte TipoProductoServicio,
        Guid? IdVariante = null,
        Guid? IdPresentacionVenta = null,
        decimal? EquivalenciaBase = null,
        bool CausaInventario = false);

    public sealed record ComercialPrecioSnapshot(
        Guid IdEmpresa,
        Guid IdListaPrecio,
        int ListaSolicitada,
        int ListaEfectiva,
        ComercialIdentidad Identidad,
        decimal PrecioBase,
        decimal? PrecioLista,
        decimal? DescuentoListaPct,
        decimal SubtotalAntesRedondeo,
        byte RedondeoModo,
        decimal PrecioFinal,
        string OrigenPrecio,
        string ReglaVersion,
        DateTime FechaResolucionUtc,
        Guid CorrelationId);

    public sealed record ComercialLineaCommand(
        ComercialPrecioSnapshot Precio,
        decimal Cantidad,
        decimal DescuentoAdicionalPct = 0m);

    public sealed record ComercialCotizacionConversionHeader(
        Guid IdEmpresa,
        byte Estado,
        Guid IdCliente,
        Guid? IdSucursal);

    public sealed record ComercialCotizacionConversionSnapshot(
        byte Estado,
        IReadOnlyList<ComercialLineaCommand> Lineas);

    public sealed record ComercialLineaPlan(
        ComercialPrecioSnapshot Precio,
        decimal Cantidad,
        decimal? CantidadBaseInventario,
        decimal DescuentoAdicionalPct,
        decimal ImporteBruto,
        decimal DescuentoImporte,
        decimal Total);

    public sealed record ComercialEfectoInventario(
        ComercialEfectoInventarioTipo Tipo,
        Guid IdEmpresa,
        Guid IdSucursal,
        Guid IdProductoServicio,
        Guid? IdVariante,
        decimal CantidadBase,
        string OperationKey);

    public sealed record ComercialOperacionContexto(
        Guid IdVendedor,
        string VendedorNombreSnapshot,
        Guid IdCajero,
        string CajeroNombreSnapshot,
        string CajaCodigo)
    {
        public Guid IdCaja { get; init; }
    }

    public sealed class PedidoPlanCommand
    {
        public Guid IdEmpresa { get; init; }
        public Guid IdCliente { get; init; }
        public Guid IdSucursal { get; init; }
        public ComercialOperacionContexto Contexto { get; init; } = null!;
        public Guid? IdCotizacion { get; init; }
        public byte EstadoCotizacion { get; init; }
        public string OperationKey { get; init; } = string.Empty;
        public IReadOnlyList<ComercialLineaCommand> Lineas { get; init; } = Array.Empty<ComercialLineaCommand>();
    }

    public sealed record PedidoPlan(
        Guid IdEmpresa,
        Guid IdCliente,
        Guid IdSucursal,
        Guid? IdCotizacion,
        string OperationKey,
        IReadOnlyList<ComercialLineaPlan> Lineas,
        decimal Subtotal,
        decimal DescuentoTotal,
        decimal Total,
        ComercialOperacionContexto Contexto);

    public sealed record PedidoSnapshot(
        Guid Id,
        Guid IdEmpresa,
        Guid IdCliente,
        Guid IdSucursal,
        PedidoClienteEstado Estado,
        IReadOnlyList<PedidoLineaSnapshot> Lineas);

    public sealed record PedidoLineaSnapshot(Guid Id, PedidoClienteEstado Estado, ComercialLineaPlan Linea);

    public sealed record PedidoReferenciaCommand(PedidoSnapshot Pedido, IReadOnlyList<Guid> IdsPedidoDetalle);

    public sealed record VentaPedidoAplicacion(Guid IdPedido, Guid IdPedidoDetalle, decimal CantidadAplicada);

    public sealed class VentaPlanCommand
    {
        public Guid IdEmpresa { get; init; }
        public Guid IdSucursal { get; init; }
        public Guid? IdCliente { get; init; }
        public ComercialOperacionContexto Contexto { get; init; } = null!;
        public ComercialOrigenVenta Origen { get; init; }
        public IReadOnlyList<PedidoReferenciaCommand> Pedidos { get; init; } = Array.Empty<PedidoReferenciaCommand>();
        public string OperationKey { get; init; } = string.Empty;
        public IReadOnlyList<ComercialLineaCommand> Lineas { get; init; } = Array.Empty<ComercialLineaCommand>();
    }

    public sealed record VentaPlan(
        Guid IdEmpresa,
        Guid IdSucursal,
        Guid? IdCliente,
        ComercialOrigenVenta Origen,
        IReadOnlyList<VentaPedidoAplicacion> AplicacionesPedido,
        string OperationKey,
        IReadOnlyList<ComercialLineaPlan> Lineas,
        IReadOnlyList<ComercialEfectoInventario> EfectosInventario,
        decimal Subtotal,
        decimal DescuentoTotal,
        decimal Total,
        ComercialOperacionContexto? Contexto = null);

    public sealed record VentaLineaSnapshot(
        Guid Id,
        ComercialLineaPlan Linea,
        decimal CantidadDevuelta,
        bool SinDevolucion = false);

    public sealed record VentaSnapshot(
        Guid Id,
        Guid IdEmpresa,
        Guid IdSucursal,
        bool Cancelada,
        DateTime FechaVenta,
        IReadOnlyList<VentaLineaSnapshot> Lineas);

    public sealed record DevolucionLineaCommand(
        Guid IdVentaDetalle,
        decimal Cantidad,
        Guid IdMotivoDevolucion,
        string MotivoCodigoSnapshot,
        string MotivoNombreSnapshot,
        string Observaciones = "");

    public sealed class DevolucionPlanCommand
    {
        public Guid IdEmpresa { get; init; }
        public VentaSnapshot Venta { get; init; } = null!;
        public Guid IdSucursalOperacion { get; init; }
        public Guid IdVendedor { get; init; }
        public Guid IdCajero { get; init; }
        public Guid IdCaja { get; init; }
        public string CajaCodigo { get; init; } = string.Empty;
        public DateTime FechaOperacion { get; init; }
        public int DiasParaDevolver { get; init; }
        public string OperationKey { get; init; } = string.Empty;
        public IReadOnlyList<DevolucionLineaCommand> Lineas { get; init; } = Array.Empty<DevolucionLineaCommand>();
    }

    public sealed record DevolucionLineaPlan(
        Guid IdVentaDetalle,
        decimal Cantidad,
        decimal? CantidadBaseInventario,
        decimal Importe,
        Guid IdMotivoDevolucion,
        string MotivoCodigoSnapshot,
        string MotivoNombreSnapshot,
        string Observaciones);

    public sealed record DevolucionPlan(
        Guid IdEmpresa,
        Guid IdVenta,
        Guid IdSucursalVenta,
        Guid IdSucursalOperacion,
        Guid IdVendedor,
        Guid IdCajero,
        string CajaCodigo,
        string OperationKey,
        IReadOnlyList<DevolucionLineaPlan> Lineas,
        IReadOnlyList<ComercialEfectoInventario> EfectosInventario,
        decimal Total,
        ComercialDocumentoTipo DocumentoEmitido = ComercialDocumentoTipo.NotaCredito,
        Guid IdCaja = default);

    public enum ComercialDocumentoTipo : byte
    {
        NotaCredito = 1,
        Vale = 2
    }

    public sealed record ComercialOperacionResult(Guid Id, bool Repetida, string Codigo);

    public sealed class ComercialDomainException : InvalidOperationException
    {
        public ComercialDomainException(string code) : base(code) => Code = code;
        public string Code { get; }
    }

    public static class ComercialLp08Mapping
    {
        public static ComercialTipoIdentidad Identity(byte value) => value switch
        {
            ListaPreciosConstants.IdentidadProducto => ComercialTipoIdentidad.Producto,
            ListaPreciosConstants.IdentidadServicio => ComercialTipoIdentidad.Servicio,
            ListaPreciosConstants.IdentidadVariante => ComercialTipoIdentidad.Variante,
            ListaPreciosConstants.IdentidadPresentacionVenta => ComercialTipoIdentidad.PresentacionVenta,
            _ => throw new ComercialDomainException(ListaPreciosResolutionCodes.IdentidadInvalida)
        };
    }
}
