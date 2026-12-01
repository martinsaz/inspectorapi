using checklistWs.Models.Comercial;

namespace checklistWs.Services.Comercial;

public sealed record ComercialFormaPagoOption(
    Guid Id,
    string Clave,
    string Nombre,
    ComercialFormaPagoFamilia Familia,
    bool Activa,
    bool RequiereReferencia = false,
    bool Disponible = true,
    string? CodigoNoDisponible = null);

public sealed record ComercialMotivoDevolucionOption(
    Guid Id,
    string Codigo,
    string Nombre,
    bool Activo);

public sealed record ComercialPagedResult<T>(IReadOnlyList<T> Items,int Page,int PageSize,int Total);
public sealed record ComercialPedidoListItem(Guid Id,string Folio,string Cliente,string Sucursal,PedidoClienteEstado Estado,decimal Total,DateTime Fecha);
public sealed record ComercialVentaListItem(Guid Id,string Folio,string Cliente,string Sucursal,decimal Total,DateTime FechaVenta,bool Cancelada);
public sealed record ComercialCotizacionPedidoOption(Guid Id,string Folio,Guid IdCliente,string Cliente,Guid IdSucursal,string Sucursal,decimal Total);

public interface IComercialQueryRepository
{
    Task<IReadOnlyList<ComercialFormaPagoOption>> GetPaymentMethodsAsync(
        Guid idEmpresa,
        Guid idSucursal,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ComercialMotivoDevolucionOption>> GetReturnReasonsAsync(
        Guid idEmpresa,
        CancellationToken cancellationToken = default);

    Task<PedidoSnapshot?> GetOrderAsync(
        Guid idEmpresa,
        Guid idPedido,
        CancellationToken cancellationToken = default);

    Task<VentaSnapshot?> GetSaleAsync(
        Guid idEmpresa,
        Guid idVenta,
        CancellationToken cancellationToken = default);

    Task<ComercialPagedResult<ComercialPedidoListItem>> GetOrdersAsync(Guid idEmpresa,string search,int page,int pageSize,CancellationToken cancellationToken=default);
    Task<ComercialPagedResult<ComercialVentaListItem>> FindSalesAsync(Guid idEmpresa,string search,int page,int pageSize,CancellationToken cancellationToken=default);
}

/// <summary>
/// Implementación segura mientras no existe scope/gate/schema/runtime comercial.
/// Evita que una composición incompleta devuelva catálogos vacíos como si fueran
/// una respuesta válida o intente acceder a tablas inexistentes.
/// </summary>
public sealed class DisabledComercialQueryRepository : IComercialQueryRepository
{
    public Task<IReadOnlyList<ComercialFormaPagoOption>> GetPaymentMethodsAsync(Guid idEmpresa, Guid idSucursal, CancellationToken cancellationToken = default)
        => Unavailable<IReadOnlyList<ComercialFormaPagoOption>>();

    public Task<IReadOnlyList<ComercialMotivoDevolucionOption>> GetReturnReasonsAsync(Guid idEmpresa, CancellationToken cancellationToken = default)
        => Unavailable<IReadOnlyList<ComercialMotivoDevolucionOption>>();

    public Task<PedidoSnapshot?> GetOrderAsync(Guid idEmpresa, Guid idPedido, CancellationToken cancellationToken = default)
        => Unavailable<PedidoSnapshot?>();

    public Task<VentaSnapshot?> GetSaleAsync(Guid idEmpresa, Guid idVenta, CancellationToken cancellationToken = default)
        => Unavailable<VentaSnapshot?>();

    public Task<ComercialPagedResult<ComercialPedidoListItem>> GetOrdersAsync(Guid idEmpresa,string search,int page,int pageSize,CancellationToken cancellationToken=default)
        => Unavailable<ComercialPagedResult<ComercialPedidoListItem>>();

    public Task<ComercialPagedResult<ComercialVentaListItem>> FindSalesAsync(Guid idEmpresa,string search,int page,int pageSize,CancellationToken cancellationToken=default)
        => Unavailable<ComercialPagedResult<ComercialVentaListItem>>();

    private static Task<T> Unavailable<T>()
        => Task.FromException<T>(new ComercialDomainException("COMERCIAL_RUNTIME_NOT_ENABLED"));
}
