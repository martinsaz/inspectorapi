namespace checklistWs.Services.Tenant
{
    public enum CurvasModoCaptura : byte
    {
        Manual = 1,
        PedidoInicial = 2,
        RellenarCurva = 3,
        NoPedir = 4
    }

    public sealed class CurvaCrearRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Codigo { get; set; }
        public Guid? UsuarioId { get; set; }
    }

    public sealed class CurvaDetalleRequest
    {
        public Guid IdCurva { get; set; }
        public Guid IdProductoServicio { get; set; }
        public Guid? IdVariante { get; set; }
        public decimal CantidadBaseObjetivo { get; set; }
        public Guid? UsuarioId { get; set; }
    }

    public sealed class CurvaSiembraRequest
    {
        public Guid IdSucursal { get; set; }
        public Guid IdProductoServicio { get; set; }
        public Guid? IdVariante { get; set; }
        public Guid IdCurva { get; set; }
        public Guid? UsuarioId { get; set; }
    }

    public sealed class CurvasSiembraSucursalDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
    }

    public sealed class CurvasSiembraCurvaDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Renglones { get; set; }
        public decimal CantidadObjetivo { get; set; }
    }

    public sealed class CurvasSiembraVigenteDto
    {
        public Guid IdSiembra { get; set; }
        public Guid IdSucursal { get; set; }
        public string Sucursal { get; set; } = string.Empty;
        public Guid IdCurva { get; set; }
        public string Curva { get; set; } = string.Empty;
        public Guid IdProductoServicio { get; set; }
        public string Producto { get; set; } = string.Empty;
        public Guid? IdVariante { get; set; }
        public string Variante { get; set; } = string.Empty;
        public string UnidadBase { get; set; } = string.Empty;
        public decimal CantidadBaseObjetivo { get; set; }
        public DateTime FechaVigenciaInicio { get; set; }
    }

    public sealed class CurvasSembrarCurvaRequest
    {
        public Guid IdSucursal { get; set; }
        public IReadOnlyList<Guid> IdsSucursales { get; set; } = Array.Empty<Guid>();
        public Guid IdCurva { get; set; }
        public string Modo { get; set; } = "GLOBAL";
        public Guid? IdProductoServicio { get; set; }
    }

    public sealed class CurvasSembrarCurvaResponse
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public int SiembrasAplicadas { get; set; }
        public int SucursalesAplicadas { get; set; }
        public IReadOnlyList<CurvasSiembraVigenteDto> Vigentes { get; set; } = Array.Empty<CurvasSiembraVigenteDto>();
    }

    public sealed class CurvasCerrarSiembraRequest
    {
        public Guid IdSiembra { get; set; }
    }

    public sealed class CurvasCerrarSiembraResponse
    {
        public bool Exito { get; set; }
        public bool Cerrada { get; set; }
        public string Mensaje { get; set; } = string.Empty;
    }

    public sealed class CurvaOperacionRequest
    {
        public string OperationKey { get; set; } = string.Empty;
        public Guid IdProveedor { get; set; }
        public int SucursalCount { get; set; }
        public string? ContextoJson { get; set; }
        public Guid? UsuarioId { get; set; }
    }

    public sealed class CurvaOperacionOrdenCompraRequest
    {
        public Guid IdOperacionCurva { get; set; }
        public Guid IdOrdenCompra { get; set; }
        public Guid IdSucursal { get; set; }
    }

    public sealed class CurvaSnapshotRequest
    {
        public Guid IdOperacionCurva { get; set; }
        public Guid? IdOrdenCompra { get; set; }
        public Guid? IdOrdenCompraDetalle { get; set; }
        public Guid? IdCurva { get; set; }
        public Guid? IdSiembra { get; set; }
        public Guid IdSucursal { get; set; }
        public Guid IdProductoServicio { get; set; }
        public Guid? IdVariante { get; set; }
        public CurvasModoCaptura Modo { get; set; }
        public decimal CurvaObjetivoBase { get; set; }
        public decimal ExistenciaSnapshotBase { get; set; }
        public decimal TransitoSnapshotBase { get; set; }
        public decimal HuecoSnapshotBase { get; set; }
        public decimal CopeteSnapshotBase { get; set; }
        public decimal CantidadPropuestaBase { get; set; }
        public decimal CantidadFinalBase { get; set; }
        public bool OverrideManual { get; set; }
        public bool NoPedir { get; set; }
        public Guid? IdPresentacionCompra { get; set; }
        public bool PermiteCantidadBaseSnapshot { get; set; }
        public string? ContextoJson { get; set; }
        public Guid? UsuarioId { get; set; }
    }

    public sealed class CurvaOperacionResult
    {
        public Guid Id { get; set; }
        public bool AlreadyApplied { get; set; }
    }

    public enum CurvasSugerenciaEstado : byte
    {
        SinCurva = 0,
        Hueco = 1,
        Copete = 2,
        Completa = 3,
        Manual = 4,
        NoPedir = 5
    }

    public sealed class CurvasSugerenciaPreviewRequest
    {
        public Guid IdEmpresa { get; set; }
        public string EmpresaKey { get; set; } = string.Empty;
        public IReadOnlyList<CurvasSugerenciaItemRequest> Items { get; set; } = Array.Empty<CurvasSugerenciaItemRequest>();
    }

    public sealed class CurvasSugerenciaItemRequest
    {
        public Guid IdSucursal { get; set; }
        public Guid IdProductoServicio { get; set; }
        public Guid? IdVariante { get; set; }
        public Guid? IdPresentacionCompra { get; set; }
        public Guid? IdCurvaTemporal { get; set; }
        public CurvasModoCaptura Modo { get; set; } = CurvasModoCaptura.RellenarCurva;
        public decimal? CantidadManualBase { get; set; }
        public string? ContextoJson { get; set; }
    }

    public sealed class CurvasSugerenciaPreviewResponse
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public IReadOnlyList<CurvasSugerenciaResult> Items { get; set; } = Array.Empty<CurvasSugerenciaResult>();
    }

    public sealed class CurvasSugerenciaResult
    {
        public Guid IdSucursal { get; set; }
        public Guid IdProductoServicio { get; set; }
        public Guid? IdVariante { get; set; }
        public Guid? IdCurva { get; set; }
        public string CurvaNombre { get; set; } = string.Empty;
        public Guid? IdSiembra { get; set; }
        public CurvasModoCaptura Modo { get; set; }
        public CurvasSugerenciaEstado Estado { get; set; }
        public decimal CurvaObjetivoBase { get; set; }
        public decimal ExistenciaBase { get; set; }
        public decimal TransitoBase { get; set; }
        public decimal CoberturaBase { get; set; }
        public decimal HuecoBase { get; set; }
        public decimal CopeteBase { get; set; }
        public decimal CantidadPropuestaBase { get; set; }
        public decimal CantidadFinalBase { get; set; }
        public Guid? IdPresentacionCompra { get; set; }
        public bool PermiteCantidadBase { get; set; }
        public decimal? FactorConversionBase { get; set; }
        public decimal CantidadCompraSugerida { get; set; }
        public decimal CantidadBaseConvertida { get; set; }
        public decimal ExcedenteRedondeoBase { get; set; }
        public bool OverrideManual { get; set; }
        public bool NoPedir { get; set; }
        public bool PreviewReadOnly { get; set; } = true;
        public CurvaSnapshotPreviewPayload SnapshotPayload { get; set; } = new();
    }

    public sealed class CurvasAplicableDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public int VariantesConfiguradas { get; set; }
    }

    public sealed class CurvasAnalisisRequest
    {
        public Guid IdEmpresa { get; set; }
        public string EmpresaKey { get; set; } = string.Empty;
        public Guid? IdSucursal { get; set; }
        public IReadOnlyList<Guid> IdsSucursales { get; set; } = Array.Empty<Guid>();
        public Guid? IdMarca { get; set; }
        public Guid? IdCategoria { get; set; }
        public string? Producto { get; set; }
        public string Estado { get; set; } = "TODOS";
        public bool Consolidado { get; set; }
        public int Pagina { get; set; } = 1;
        public int TamanoPagina { get; set; } = 25;
    }

    public sealed class CurvasAnalisisResponse
    {
        public int Pagina { get; set; }
        public int TamanoPagina { get; set; }
        public int TotalRegistros { get; set; }
        public long DuracionMilisegundos { get; set; }
        public bool PreviewReadOnly { get; set; } = true;
        public IReadOnlyList<CurvasAnalisisItemDto> Items { get; set; } = Array.Empty<CurvasAnalisisItemDto>();
    }

    public sealed class CurvasAnalisisItemDto
    {
        public Guid IdSucursal { get; set; }
        public string Sucursal { get; set; } = string.Empty;
        public Guid IdProductoServicio { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Producto { get; set; } = string.Empty;
        public Guid? IdVariante { get; set; }
        public string Variante { get; set; } = string.Empty;
        public Guid IdCategoria { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public Guid? IdMarca { get; set; }
        public string Marca { get; set; } = string.Empty;
        public Guid? IdCurva { get; set; }
        public string Curva { get; set; } = string.Empty;
        public decimal Objetivo { get; set; }
        public decimal Existencia { get; set; }
        public decimal Transito { get; set; }
        public decimal Cobertura { get; set; }
        public decimal Hueco { get; set; }
        public decimal Copete { get; set; }
        public string Estado { get; set; } = string.Empty;
    }

    public sealed class CurvaSnapshotPreviewPayload
    {
        public Guid? IdOperacionCurva { get; set; }
        public Guid? IdOrdenCompra { get; set; }
        public Guid? IdOrdenCompraDetalle { get; set; }
        public Guid? IdCurva { get; set; }
        public Guid? IdSiembra { get; set; }
        public Guid IdSucursal { get; set; }
        public Guid IdProductoServicio { get; set; }
        public Guid? IdVariante { get; set; }
        public CurvasModoCaptura Modo { get; set; }
        public decimal CurvaObjetivoBase { get; set; }
        public decimal ExistenciaSnapshotBase { get; set; }
        public decimal TransitoSnapshotBase { get; set; }
        public decimal HuecoSnapshotBase { get; set; }
        public decimal CopeteSnapshotBase { get; set; }
        public decimal CantidadPropuestaBase { get; set; }
        public decimal CantidadFinalBase { get; set; }
        public bool OverrideManual { get; set; }
        public bool NoPedir { get; set; }
        public Guid? IdPresentacionCompra { get; set; }
        public bool PermiteCantidadBaseSnapshot { get; set; }
        public string? ContextoJson { get; set; }
    }

    public sealed class CurvasCatalogoListRequest
    {
        public string? Busqueda { get; set; }
        public string Estatus { get; set; } = "activos";
    }

    public class CurvasCatalogoItemDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public byte Estado { get; set; }
        public bool Activo { get; set; }
        public bool Eliminada { get; set; }
        public int Renglones { get; set; }
        public decimal PiezasObjetivo { get; set; }
        public int ProductosAsignados { get; set; }
        public int VariantesConfiguradas { get; set; }
        public int ProductosBaseConfigurados { get; set; }
        public int SucursalesSembradas { get; set; }
        public string ProductoResumen { get; set; } = string.Empty;
        public DateTime FechaActualizacion { get; set; }
    }

    public sealed class CurvasCatalogoResumenDto
    {
        public int CurvasActivas { get; set; }
        public int CurvasInactivas { get; set; }
        public decimal CantidadObjetivo { get; set; }
        public int IdentidadesConfiguradas { get; set; }
        public int ProductosAsignados { get; set; }
        public int SucursalesSembradas { get; set; }
    }

    public sealed class CurvasCatalogoDetalleDto : CurvasCatalogoItemDto
    {
        public IReadOnlyList<CurvasCatalogoDetalleRenglonDto> Detalles { get; set; } = Array.Empty<CurvasCatalogoDetalleRenglonDto>();
        public IReadOnlyList<CurvasCatalogoSucursalDto> Sucursales { get; set; } = Array.Empty<CurvasCatalogoSucursalDto>();
        public IReadOnlyList<CurvasCatalogoAsignacionDto> Asignaciones { get; set; } = Array.Empty<CurvasCatalogoAsignacionDto>();
    }

    public sealed class CurvasCatalogoDetalleRenglonDto
    {
        public Guid Id { get; set; }
        public Guid IdProductoServicio { get; set; }
        public Guid? IdVariante { get; set; }
        public string Producto { get; set; } = string.Empty;
        public string CodigoProducto { get; set; } = string.Empty;
        public string Variante { get; set; } = string.Empty;
        public string UnidadBase { get; set; } = string.Empty;
        public decimal CantidadBaseObjetivo { get; set; }
        public bool FuenteActiva { get; set; }
    }

    public sealed class CurvasCatalogoSucursalDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Identidades { get; set; }
    }

    public sealed class CurvasCatalogoAsignacionDto
    {
        public Guid IdSiembra { get; set; }
        public Guid IdSucursal { get; set; }
        public string Sucursal { get; set; } = string.Empty;
        public Guid IdProductoServicio { get; set; }
        public string Producto { get; set; } = string.Empty;
        public string CodigoProducto { get; set; } = string.Empty;
        public Guid? IdVariante { get; set; }
        public string Variante { get; set; } = string.Empty;
        public string UnidadBase { get; set; } = string.Empty;
        public decimal CantidadBaseObjetivo { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaVigenciaInicio { get; set; }
    }

    public sealed class CurvasCatalogoGuardarRequest
    {
        public Guid? Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Codigo { get; set; }
        public bool Activo { get; set; } = true;
        public Guid? UsuarioId { get; set; }
        public IReadOnlyList<CurvasCatalogoGuardarDetalleRequest> Detalles { get; set; } = Array.Empty<CurvasCatalogoGuardarDetalleRequest>();
    }

    public sealed class CurvasCatalogoGuardarDetalleRequest
    {
        public Guid IdProductoServicio { get; set; }
        public Guid? IdVariante { get; set; }
        public decimal CantidadBaseObjetivo { get; set; }
    }

    public sealed class CurvasProductoElegibleDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
        public string UnidadBase { get; set; } = string.Empty;
        public int Variantes { get; set; }
    }

    public sealed class CurvasVarianteElegibleDto
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Codigo { get; set; } = string.Empty;
    }

    public sealed class CurvasCatalogoOperacionResponse
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; } = string.Empty;
        public Guid? Id { get; set; }
    }
}
