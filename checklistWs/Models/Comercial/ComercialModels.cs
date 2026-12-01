namespace checklistWs.Models.Comercial
{
    public enum ComercialTipoIdentidad : byte
    {
        Producto = 1,
        Servicio = 2,
        Variante = 3,
        PresentacionVenta = 4
    }

    public enum PedidoClienteEstado : byte
    {
        Colocado = 1,
        Pendiente = Colocado,
        Preparado = 2,
        Surtido = 3,
        Cancelado = 4
    }

    public sealed class ComercialIdentidadRequest
    {
        public ComercialTipoIdentidad TipoIdentidad { get; init; }
        public Guid IdProductoServicio { get; init; }
        public Guid? IdVariante { get; init; }
        public Guid? IdPresentacionVenta { get; init; }
        public byte TipoProductoServicio { get; init; }
        public bool CausaInventario { get; init; }
        public decimal Cantidad { get; init; }
        public decimal? EquivalenciaBasePresentacion { get; init; }
    }

    public sealed class ComercialIdentidadResult
    {
        public bool EsValida { get; init; }
        public string Codigo { get; init; } = string.Empty;
        public decimal CantidadComercial { get; init; }
        public decimal? CantidadBaseInventario { get; init; }
        public bool GeneraMovimientoInventario { get; init; }
    }

    public sealed class ComercialImporteRequest
    {
        public decimal Cantidad { get; init; }
        public decimal PrecioUnitarioSnapshot { get; init; }
        public decimal DescuentoPctSnapshot { get; init; }
    }

    public sealed class ComercialImporteResult
    {
        public decimal ImporteBruto { get; init; }
        public decimal DescuentoImporte { get; init; }
        public decimal Total { get; init; }
    }

    public sealed class DevolucionElegibilidadRequest
    {
        public bool VentaCancelada { get; init; }
        public DateTime FechaVenta { get; init; }
        public DateTime FechaOperacion { get; init; }
        public int DiasParaDevolver { get; init; }
        public decimal CantidadVendida { get; init; }
        public decimal CantidadDevuelta { get; init; }
        public decimal CantidadSolicitada { get; init; }
        public bool EsServicio { get; init; }
        public bool SinDevolucion { get; init; }
    }

    public sealed class DevolucionElegibilidadResult
    {
        public bool EsElegible { get; init; }
        public bool RequierePoliticaServicio { get; init; }
        public string Codigo { get; init; } = string.Empty;
        public decimal CantidadDisponible { get; init; }
    }
}
