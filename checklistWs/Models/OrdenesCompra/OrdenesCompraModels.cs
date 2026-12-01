namespace checklistWs.Models.OrdenesCompra
{
    public class OrdenCompraGuardarRequest
    {
        public Guid? Id { get; set; }
        public Guid IdEmpresa { get; set; }
        public Guid IdRazonSocial { get; set; }
        public List<Guid> IdSucursales { get; set; } = new List<Guid>();
        public Guid IdProveedor { get; set; }
        public string FolioReferencia { get; set; } = string.Empty;
        public DateTime FechaOrden { get; set; }
        public DateTime? FechaLlegada { get; set; }
        public DateTime? FechaMinima { get; set; }
        public DateTime? FechaMaxima { get; set; }
        public string Observaciones { get; set; } = string.Empty;
        public List<OrdenCompraPartidaGuardarRequest> Partidas { get; set; } = new List<OrdenCompraPartidaGuardarRequest>();
    }

    public class OrdenCompraPartidaGuardarRequest
    {
        public Guid IdSucursal { get; set; }
        public Guid IdProductoServicio { get; set; }
        public Guid? IdVariante { get; set; }
        public Guid? IdPresentacionCompra { get; set; }
        public decimal Cantidad { get; set; }
        public decimal? CantidadCompra { get; set; }
        public decimal? FactorConversionSnapshot { get; set; }
        public decimal CostoUnitario { get; set; }
    }

    public class OrdenCompraGenerarRequest
    {
        public Guid IdEmpresa { get; set; }
        public Guid IdOrdenCompra { get; set; }
    }

    public class OrdenCompraPrepararCierreRequest : OrdenCompraGuardarRequest
    {
        public string IdempotencyKey { get; set; } = string.Empty;
    }

    public class OrdenCompraEjecutarCierreRequest
    {
        public Guid IdEmpresa { get; set; }
        public Guid Token { get; set; }
        public string IdempotencyKey { get; set; } = string.Empty;
        public string Decision { get; set; } = string.Empty;
    }

    public class OrdenCompraPrepararCierreResponse
    {
        public bool Exito { get; set; }
        public bool Completada { get; set; }
        public Guid Token { get; set; }
        public DateTime FechaExpiracion { get; set; }
        public bool TieneConflictos { get; set; }
        public bool PuedeConsolidar { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public OrdenCompraCierreResultadoDto? Resultado { get; set; }
        public List<OrdenCompraConflictoDto> Conflictos { get; set; } = new();
        public List<OrdenCompraCierreVistaPreviaDto> VistaPrevia { get; set; } = new();
    }

    public class OrdenCompraCierreVistaPreviaDto
    {
        public string Accion { get; set; } = string.Empty;
        public string Sucursal { get; set; } = string.Empty;
        public string Concepto { get; set; } = string.Empty;
        public string Variante { get; set; } = string.Empty;
        public string PresentacionCompra { get; set; } = string.Empty;
        public decimal CantidadAnterior { get; set; }
        public decimal CantidadNueva { get; set; }
    }

    public class OrdenCompraConflictoDto
    {
        public Guid IdOrdenCompra { get; set; }
        public string Folio { get; set; } = string.Empty;
        public byte Estado { get; set; }
        public bool Consolidable { get; set; }
        public string Sucursal { get; set; } = string.Empty;
        public string Concepto { get; set; } = string.Empty;
        public string Variante { get; set; } = string.Empty;
        public string PresentacionCompra { get; set; } = string.Empty;
        public decimal CantidadAnterior { get; set; }
        public decimal CantidadPropuesta { get; set; }
    }

    public class OrdenCompraCierreResultadoDto
    {
        public Guid IdOrdenCompra { get; set; }
        public string Folio { get; set; } = string.Empty;
        public byte Estado { get; set; }
        public string EstadoNombre { get; set; } = string.Empty;
        public int Renglones { get; set; }
        public decimal Piezas { get; set; }
        public decimal Total { get; set; }
        public bool Consolidada { get; set; }
        public int OrdenesReemplazadas { get; set; }
    }

    public class OrdenCompraPendientesRequest
    {
        public Guid IdEmpresa { get; set; }
        public Guid IdOrdenCompra { get; set; }
    }

    public class OrdenCompraCancelarRequest
    {
        public Guid IdEmpresa { get; set; }
        public Guid IdOrdenCompra { get; set; }
        public string MotivoCancelacion { get; set; } = string.Empty;
    }

    public class OrdenCompraOperacionResponse
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public Guid? IdOrdenCompra { get; set; }
        public string Folio { get; set; } = string.Empty;
        public string FolioReferencia { get; set; } = string.Empty;
        public byte Estado { get; set; }
        public string EstadoNombre { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
    }

    public class OrdenCompraPendientesResponse
    {
        public bool TienePendientes { get; set; }
        public int TotalOrdenesCoincidentes { get; set; }
        public int TotalPartidasCoincidentes { get; set; }
        public List<OrdenCompraPendienteItemDto> Ordenes { get; set; } = new List<OrdenCompraPendienteItemDto>();
    }

    public class OrdenCompraPendienteItemDto
    {
        public Guid IdOrdenCompra { get; set; }
        public string Folio { get; set; } = string.Empty;
        public byte Estado { get; set; }
        public string EstadoNombre { get; set; } = string.Empty;
        public DateTime FechaOrden { get; set; }
        public int PartidasCoincidentes { get; set; }
        public decimal TotalCoincidente { get; set; }
        public List<string> Productos { get; set; } = new List<string>();
    }

    public class OrdenCompraListadoDto
    {
        public Guid Id { get; set; }
        public string Folio { get; set; } = string.Empty;
        public string FolioReferencia { get; set; } = string.Empty;
        public DateTime FechaOrden { get; set; }
        public DateTime? FechaLlegada { get; set; }
        public DateTime? FechaMinima { get; set; }
        public DateTime? FechaMaxima { get; set; }
        public Guid IdRazonSocial { get; set; }
        public string RazonSocial { get; set; } = string.Empty;
        public Guid? IdSucursal { get; set; }
        public string Sucursal { get; set; } = string.Empty;
        public Guid IdProveedor { get; set; }
        public string Proveedor { get; set; } = string.Empty;
        public byte Estado { get; set; }
        public string EstadoNombre { get; set; } = string.Empty;
        public decimal CantidadOrdenada { get; set; }
        public decimal CantidadRecibida { get; set; }
        public decimal CantidadPendiente { get; set; }
        public decimal CantidadPendienteHistorica { get; set; }
        public decimal CantidadPendienteOperativa { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaCreacion { get; set; }
        public bool PuedeEditar { get; set; }
        public bool PuedeGenerar { get; set; }
        public bool PuedeCancelar { get; set; }
    }

    public class OrdenCompraDetalleDto
    {
        public Guid Id { get; set; }
        public Guid IdEmpresa { get; set; }
        public Guid IdentityKey { get; set; }
        public string Folio { get; set; } = string.Empty;
        public string FolioReferencia { get; set; } = string.Empty;
        public Guid IdRazonSocial { get; set; }
        public string RazonSocial { get; set; } = string.Empty;
        public Guid? IdSucursal { get; set; }
        public string Sucursal { get; set; } = string.Empty;
        public List<OrdenCompraSucursalDto> Sucursales { get; set; } = new List<OrdenCompraSucursalDto>();
        public Guid IdProveedor { get; set; }
        public string Proveedor { get; set; } = string.Empty;
        public DateTime FechaOrden { get; set; }
        public DateTime? FechaLlegada { get; set; }
        public DateTime? FechaMinima { get; set; }
        public DateTime? FechaMaxima { get; set; }
        public byte Estado { get; set; }
        public string EstadoNombre { get; set; } = string.Empty;
        public string Observaciones { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        public string MotivoCancelacion { get; set; } = string.Empty;
        public DateTime? FechaCancelacion { get; set; }
        public Guid? IdUsuarioCreacion { get; set; }
        public string UsuarioCreacionNombre { get; set; } = string.Empty;
        public string UsuarioCreacionPuesto { get; set; } = string.Empty;
        public Guid? IdUsuarioActualizacion { get; set; }
        public Guid? IdUsuarioCancelacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public decimal CantidadPendienteHistorica { get; set; }
        public decimal CantidadPendienteOperativa { get; set; }
        public List<OrdenCompraPartidaDetalleDto> Partidas { get; set; } = new List<OrdenCompraPartidaDetalleDto>();
    }

    public class OrdenCompraPartidaDetalleDto
    {
        public Guid Id { get; set; }
        public int NumeroPartida { get; set; }
        public Guid IdSucursal { get; set; }
        public string Sucursal { get; set; } = string.Empty;
        public Guid IdProductoServicio { get; set; }
        public byte TipoProductoServicio { get; set; }
        public string TipoProductoServicioNombre { get; set; } = string.Empty;
        public Guid? IdVariante { get; set; }
        public Guid? IdPresentacionCompra { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string VarianteSnapshot { get; set; } = string.Empty;
        public string PresentacionCompraSnapshot { get; set; } = string.Empty;
        public Guid IdUnidadMedida { get; set; }
        public string UnidadMedida { get; set; } = string.Empty;
        public string UnidadAbreviatura { get; set; } = string.Empty;
        public string UnidadCompraSnapshot { get; set; } = string.Empty;
        public string UnidadCompraAbreviaturaSnapshot { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public decimal CantidadCompra { get; set; }
        public decimal FactorConversionSnapshot { get; set; }
        public decimal CantidadBaseOrdenada { get; set; }
        public decimal CantidadBaseRecibidaAcumulada { get; set; }
        public decimal CantidadBasePendiente { get; set; }
        public byte EstadoPartida { get; set; }
        public string EstadoPartidaNombre { get; set; } = string.Empty;
        public decimal CostoUnitario { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
    }

    public class OrdenCompraSucursalDto
    {
        public Guid Id { get; set; }
        public Guid IdRazonSocial { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
    }

    public class OrdenCompraResumenDto
    {
        public int Total { get; set; }
        public int Borradores { get; set; }
        public int Generadas { get; set; }
        public int Canceladas { get; set; }
    }

    public class OrdenCompraComboDto
    {
        public Guid Id { get; set; }
        public Guid? IdRazonSocial { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }

    public class OrdenCompraEstadoOpcionDto
    {
        public byte Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public class OrdenCompraCombosDto
    {
        public List<OrdenCompraComboDto> RazonesSociales { get; set; } = new List<OrdenCompraComboDto>();
        public List<OrdenCompraComboDto> Sucursales { get; set; } = new List<OrdenCompraComboDto>();
        public List<OrdenCompraComboDto> Proveedores { get; set; } = new List<OrdenCompraComboDto>();
        public List<OrdenCompraEstadoOpcionDto> Estados { get; set; } = new List<OrdenCompraEstadoOpcionDto>();
    }

    public class OrdenCompraBusquedaProductoServicioDto
    {
        public Guid Id { get; set; }
        public byte Tipo { get; set; }
        public string TipoNombre { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public Guid IdUnidadMedida { get; set; }
        public string Unidad { get; set; } = string.Empty;
        public string Abreviatura { get; set; } = string.Empty;
        public decimal? CostoActual { get; set; }
        public bool CausaInventario { get; set; }
        public bool RequiereVariante { get; set; }
        public List<OrdenCompraBusquedaVarianteDto> Variantes { get; set; } = new List<OrdenCompraBusquedaVarianteDto>();
        public List<OrdenCompraBusquedaPresentacionCompraDto> PresentacionesCompra { get; set; } = new List<OrdenCompraBusquedaPresentacionCompraDto>();
    }

    public class OrdenCompraBusquedaVarianteDto
    {
        public Guid Id { get; set; }
        public Guid IdProductoServicio { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string ClaveCombinacion { get; set; } = string.Empty;
        public decimal? CostoActual { get; set; }
    }

    public class OrdenCompraBusquedaPresentacionCompraDto
    {
        public Guid Id { get; set; }
        public Guid IdProductoServicio { get; set; }
        public Guid? IdVariante { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public Guid IdUnidadCompra { get; set; }
        public string UnidadCompra { get; set; } = string.Empty;
        public string UnidadCompraAbreviatura { get; set; } = string.Empty;
        public decimal FactorConversionBase { get; set; }
        public bool PermiteCantidadBase { get; set; }
    }

    public class OrdenCompraExportacionDto
    {
        public string Folio { get; set; } = string.Empty;
        public DateTime FechaOrden { get; set; }
        public DateTime? FechaLlegada { get; set; }
        public string RazonSocial { get; set; } = string.Empty;
        public string Sucursal { get; set; } = string.Empty;
        public string Proveedor { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public decimal CantidadOrdenada { get; set; }
        public decimal CantidadRecibida { get; set; }
        public decimal CantidadPendiente { get; set; }
        public decimal CantidadPendienteHistorica { get; set; }
        public decimal CantidadPendienteOperativa { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaCreacion { get; set; }
    }

    public class OrdenCompraDocumentoExportDto
    {
        public Guid IdOrdenCompra { get; set; }
        public string Folio { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaOrden { get; set; }
        public DateTime? FechaLlegada { get; set; }
        public string RazonSocial { get; set; } = string.Empty;
        public string Sucursal { get; set; } = string.Empty;
        public string Proveedor { get; set; } = string.Empty;
        public string Observaciones { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        public List<OrdenCompraDocumentoPartidaDto> Partidas { get; set; } = new List<OrdenCompraDocumentoPartidaDto>();
    }

    public class OrdenCompraDocumentoPartidaDto
    {
        public int NumeroPartida { get; set; }
        public string Sucursal { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Variante { get; set; } = string.Empty;
        public string PresentacionCompra { get; set; } = string.Empty;
        public string Unidad { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public decimal CantidadOrdenada { get; set; }
        public decimal CantidadRecibida { get; set; }
        public decimal CantidadPendiente { get; set; }
        public string EstadoPartida { get; set; } = string.Empty;
        public decimal CostoUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
