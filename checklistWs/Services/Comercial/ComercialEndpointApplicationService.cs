using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

/// <summary>
/// Puerto de aplicación preparado para futuros controllers. No se registra en DI
/// ni expone rutas mientras no existan scope, gate, schema y permisos oficiales.
/// </summary>
public sealed class ComercialEndpointApplicationService
{
    private readonly IComercialRuntimeGuard _guard;
    private readonly PedidoPlanningService _orders;
    private readonly VentaPlanningService _sales;
    private readonly DevolucionPlanningService _returns;
    private readonly ComercialPaymentPlanningService _payments;
    private readonly ComercialPaymentCapabilityRegistry _paymentCapabilities;
    private readonly ComercialTransactionOrchestrator _orchestrator;

    public ComercialEndpointApplicationService(
        IComercialRuntimeGuard guard,
        PedidoPlanningService orders,
        VentaPlanningService sales,
        DevolucionPlanningService returns,
        ComercialPaymentPlanningService payments,
        ComercialPaymentCapabilityRegistry paymentCapabilities,
        ComercialTransactionOrchestrator orchestrator)
    {
        _guard = guard;
        _orders = orders;
        _sales = sales;
        _returns = returns;
        _payments = payments;
        _paymentCapabilities = paymentCapabilities;
        _orchestrator = orchestrator;
    }

    public Task<ComercialOperacionResult> CreateOrderAsync(PedidoPlanCommand command, CancellationToken cancellationToken = default)
    {
        _guard.Demand(ComercialRuntimeCapability.CreateOrder);
        return _orchestrator.CrearPedidoAsync(_orders.Plan(command), cancellationToken);
    }

    public Task<ComercialOperacionResult> CreateOrderAsync(TenantDatabaseDescriptor tenant, PedidoPlanCommand command, CancellationToken cancellationToken = default)
    {
        _guard.Demand(ComercialRuntimeCapability.CreateOrder);
        return _orchestrator.CrearPedidoAsync(tenant, _orders.Plan(command), cancellationToken);
    }

    public async Task<ComercialOperacionResult> ChargeSaleAsync(
        VentaPlanCommand command,
        IReadOnlyList<ComercialPagoCommand>? payments,
        IReadOnlyList<ComercialDocumentoAplicacionCommand>? documents,
        Guid authenticatedUserId,
        CancellationToken cancellationToken = default)
    {
        _guard.Demand(ComercialRuntimeCapability.ChargeSale);
        VentaPlan plan = _sales.Plan(command);
        _payments.Plan(plan.Total, payments, documents);
        await _paymentCapabilities.ValidateAsync(
            command.IdEmpresa, command.IdSucursal, command.IdCliente, authenticatedUserId,
            payments ?? Array.Empty<ComercialPagoCommand>(), cancellationToken);
        return await _orchestrator.CobrarVentaAsync(plan, cancellationToken);
    }

    public async Task<ComercialOperacionResult> ChargeSaleAsync(
        TenantDatabaseDescriptor tenant,
        VentaPlanCommand command,
        IReadOnlyList<ComercialPagoCommand>? payments,
        IReadOnlyList<ComercialDocumentoAplicacionCommand>? documents,
        Guid authenticatedUserId,
        CancellationToken cancellationToken = default)
    {
        _guard.Demand(ComercialRuntimeCapability.ChargeSale);
        VentaPlan plan = _sales.Plan(command);
        ComercialCobroPlan cobro = _payments.Plan(plan.Total, payments, documents);
        await _paymentCapabilities.ValidateAsync(command.IdEmpresa, command.IdSucursal, command.IdCliente, authenticatedUserId,
            payments ?? Array.Empty<ComercialPagoCommand>(), cancellationToken);
        return await _orchestrator.CobrarVentaAsync(tenant, plan, cobro, authenticatedUserId, cancellationToken);
    }

    public Task<ComercialOperacionResult> CreateReturnAsync(DevolucionPlanCommand command, CancellationToken cancellationToken = default)
    {
        _guard.Demand(ComercialRuntimeCapability.CreateReturn);
        return _orchestrator.CrearDevolucionAsync(_returns.Plan(command), cancellationToken);
    }

    public Task<ComercialOperacionResult> CreateReturnAsync(TenantDatabaseDescriptor tenant, DevolucionPlanCommand command, Guid authenticatedUserId, CancellationToken cancellationToken = default)
    {
        _guard.Demand(ComercialRuntimeCapability.CreateReturn);
        return _orchestrator.CrearDevolucionAsync(tenant, _returns.Plan(command), authenticatedUserId, cancellationToken);
    }

    public Task<ComercialOperacionResult> CancelOrderAsync(Guid idEmpresa, Guid idPedido, string operationKey, CancellationToken cancellationToken = default)
    {
        _guard.Demand(ComercialRuntimeCapability.CancelOrder);
        return _orchestrator.CancelarPedidoAsync(idEmpresa, idPedido, operationKey, cancellationToken);
    }

    public Task<ComercialOperacionResult> CancelOrderAsync(TenantDatabaseDescriptor tenant, Guid idEmpresa, Guid idPedido, string operationKey, CancellationToken cancellationToken = default)
    {
        _guard.Demand(ComercialRuntimeCapability.CancelOrder);
        return _orchestrator.CancelarPedidoAsync(tenant, idEmpresa, idPedido, operationKey, cancellationToken);
    }
}
