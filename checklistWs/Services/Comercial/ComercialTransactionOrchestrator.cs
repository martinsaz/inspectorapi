using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace checklistWs.Services.Comercial
{
    public interface IComercialTransaction : IAsyncDisposable
    {
        Task CommitAsync(CancellationToken cancellationToken = default);
        Task RollbackAsync(CancellationToken cancellationToken = default);
    }

    public interface IComercialTransactionFactory
    {
        Task<IComercialTransaction> BeginSerializableAsync(CancellationToken cancellationToken = default);
        Task<IComercialTransaction> BeginSerializableAsync(TenantDatabaseDescriptor tenant, CancellationToken cancellationToken = default)
            => BeginSerializableAsync(cancellationToken);
    }

    public interface IComercialStore
    {
        Task<Guid?> FindOperationAsync(Guid idEmpresa, string operationType, string operationKey, IComercialTransaction transaction, CancellationToken cancellationToken = default);
        Task<Guid?> FindOperationAsync(Guid idEmpresa, string operationType, string operationKey, string payloadHash, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            => FindOperationAsync(idEmpresa, operationType, operationKey, transaction, cancellationToken);
        Task<Guid> InsertPedidoAsync(PedidoPlan plan, IComercialTransaction transaction, CancellationToken cancellationToken = default);
        Task<PedidoSnapshot?> GetPedidoAsync(Guid idEmpresa, Guid idPedido, IComercialTransaction transaction, CancellationToken cancellationToken = default);
        Task CancelPedidoAsync(Guid idEmpresa, Guid idPedido, IComercialTransaction transaction, CancellationToken cancellationToken = default);
        Task<Guid> InsertVentaAsync(VentaPlan plan, IComercialTransaction transaction, CancellationToken cancellationToken = default);
        Task<Guid> InsertVentaAsync(VentaPlan plan, ComercialCobroPlan cobro, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            => InsertVentaAsync(plan, transaction, cancellationToken);
        Task ApplyPedidoLinesAsync(Guid idEmpresa, Guid idPedido, IReadOnlyList<Guid> idPedidoDetalles, Guid idVenta, IComercialTransaction transaction, CancellationToken cancellationToken = default);
        Task<Guid> InsertDevolucionAsync(DevolucionPlan plan, IComercialTransaction transaction, CancellationToken cancellationToken = default);
        Task RecordOperationAsync(Guid idEmpresa, string operationType, string operationKey, Guid entityId, IComercialTransaction transaction, CancellationToken cancellationToken = default);
        Task RecordOperationAsync(Guid idEmpresa, string operationType, string operationKey, string payloadHash, Guid entityId, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            => RecordOperationAsync(idEmpresa, operationType, operationKey, entityId, transaction, cancellationToken);
    }

    public interface IComercialInventoryWriter
    {
        Task ApplyAsync(ComercialEfectoInventario effect, IComercialTransaction transaction, CancellationToken cancellationToken = default);
        Task ApplyAsync(ComercialEfectoInventario effect, Guid originId, Guid authenticatedUserId, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            => ApplyAsync(effect, transaction, cancellationToken);
    }

    public sealed class ComercialTransactionOrchestrator
    {
        public const string OperationPedidoCrear = "PEDIDO_CREAR";
        public const string OperationPedidoCancelar = "PEDIDO_CANCELAR";
        public const string OperationVentaCobrar = "VENTA_COBRAR";
        public const string OperationDevolucionCrear = "DEVOLUCION_CREAR";

        private readonly IComercialTransactionFactory _transactions;
        private readonly IComercialStore _store;
        private readonly IComercialInventoryWriter _inventory;
        private readonly ComercialRulesService _rules;
        private readonly ComercialPaymentCapabilityRegistry _paymentCapabilities;

        public ComercialTransactionOrchestrator(
            IComercialTransactionFactory transactions,
            IComercialStore store,
            IComercialInventoryWriter inventory,
            ComercialRulesService rules,
            ComercialPaymentCapabilityRegistry? paymentCapabilities = null)
        {
            _transactions = transactions;
            _store = store;
            _inventory = inventory;
            _rules = rules;
            _paymentCapabilities = paymentCapabilities ?? new ComercialPaymentCapabilityRegistry();
        }

        public Task<ComercialOperacionResult> CrearPedidoAsync(PedidoPlan plan, CancellationToken cancellationToken = default)
            => ExecuteAsync(plan.IdEmpresa, OperationPedidoCrear, plan.OperationKey, async transaction =>
            {
                Guid id = await _store.InsertPedidoAsync(plan, transaction, cancellationToken);
                await _store.RecordOperationAsync(plan.IdEmpresa, OperationPedidoCrear, plan.OperationKey, id, transaction, cancellationToken);
                return id;
            }, cancellationToken);

        public Task<ComercialOperacionResult> CrearPedidoAsync(TenantDatabaseDescriptor tenant, PedidoPlan plan, CancellationToken cancellationToken = default)
            => ExecuteAsync(tenant, plan.IdEmpresa, OperationPedidoCrear, plan.OperationKey, FingerprintPedido(plan), async (transaction, payloadHash) =>
            {
                Guid id = await _store.InsertPedidoAsync(plan, transaction, cancellationToken);
                await _store.RecordOperationAsync(plan.IdEmpresa, OperationPedidoCrear, plan.OperationKey, payloadHash, id, transaction, cancellationToken);
                return id;
            }, cancellationToken);

        public Task<ComercialOperacionResult> CobrarVentaAsync(VentaPlan plan, CancellationToken cancellationToken = default)
            => ExecuteAsync(plan.IdEmpresa, OperationVentaCobrar, plan.OperationKey, async transaction =>
            {
                Guid id = await _store.InsertVentaAsync(plan, transaction, cancellationToken);
                foreach (ComercialEfectoInventario effect in plan.EfectosInventario)
                {
                    await _inventory.ApplyAsync(effect, transaction, cancellationToken);
                }

                foreach (IGrouping<Guid, VentaPedidoAplicacion> orderGroup in plan.AplicacionesPedido.GroupBy(item => item.IdPedido))
                {
                    PedidoSnapshot order = await _store.GetPedidoAsync(plan.IdEmpresa, orderGroup.Key, transaction, cancellationToken)
                        ?? throw new ComercialDomainException("PEDIDO_NO_ENCONTRADO");
                    if (!_rules.PuedeTransicionarPedido(order.Estado, PedidoClienteEstado.Surtido))
                        throw new ComercialDomainException("PEDIDO_TRANSICION_INVALIDA");
                    await _store.ApplyPedidoLinesAsync(plan.IdEmpresa, orderGroup.Key, orderGroup.Select(item => item.IdPedidoDetalle).ToArray(), id, transaction, cancellationToken);
                }

                await _store.RecordOperationAsync(plan.IdEmpresa, OperationVentaCobrar, plan.OperationKey, id, transaction, cancellationToken);
                return id;
            }, cancellationToken);

        public Task<ComercialOperacionResult> CobrarVentaAsync(
            TenantDatabaseDescriptor tenant,
            VentaPlan plan,
            ComercialCobroPlan cobro,
            Guid authenticatedUserId,
            CancellationToken cancellationToken = default)
            => ExecuteAsync(tenant, plan.IdEmpresa, OperationVentaCobrar, plan.OperationKey, FingerprintVenta(plan, cobro), async (transaction, payloadHash) =>
            {
                Guid id = await _store.InsertVentaAsync(plan, cobro, transaction, cancellationToken);
                await _paymentCapabilities.ApplyAsync(plan.IdEmpresa,plan.IdSucursal,plan.IdCliente,authenticatedUserId,
                    id,cobro.Pagos,transaction,cancellationToken);
                foreach (ComercialEfectoInventario effect in plan.EfectosInventario)
                    await _inventory.ApplyAsync(effect, id, authenticatedUserId, transaction, cancellationToken);

                foreach (IGrouping<Guid, VentaPedidoAplicacion> orderGroup in plan.AplicacionesPedido.GroupBy(item => item.IdPedido))
                {
                    PedidoSnapshot order = await _store.GetPedidoAsync(plan.IdEmpresa, orderGroup.Key, transaction, cancellationToken)
                        ?? throw new ComercialDomainException("PEDIDO_NO_ENCONTRADO");
                    if (!_rules.PuedeTransicionarPedido(order.Estado, PedidoClienteEstado.Surtido))
                        throw new ComercialDomainException("PEDIDO_TRANSICION_INVALIDA");
                    await _store.ApplyPedidoLinesAsync(plan.IdEmpresa, orderGroup.Key, orderGroup.Select(item => item.IdPedidoDetalle).ToArray(), id, transaction, cancellationToken);
                }

                await _store.RecordOperationAsync(plan.IdEmpresa, OperationVentaCobrar, plan.OperationKey, payloadHash, id, transaction, cancellationToken);
                return id;
            }, cancellationToken);

        public Task<ComercialOperacionResult> CrearDevolucionAsync(DevolucionPlan plan, CancellationToken cancellationToken = default)
            => ExecuteAsync(plan.IdEmpresa, OperationDevolucionCrear, plan.OperationKey, async transaction =>
            {
                Guid id = await _store.InsertDevolucionAsync(plan, transaction, cancellationToken);
                foreach (ComercialEfectoInventario effect in plan.EfectosInventario)
                {
                    await _inventory.ApplyAsync(effect, transaction, cancellationToken);
                }

                await _store.RecordOperationAsync(plan.IdEmpresa, OperationDevolucionCrear, plan.OperationKey, id, transaction, cancellationToken);
                return id;
            }, cancellationToken);

        public Task<ComercialOperacionResult> CrearDevolucionAsync(TenantDatabaseDescriptor tenant, DevolucionPlan plan, Guid authenticatedUserId, CancellationToken cancellationToken = default)
            => ExecuteAsync(tenant, plan.IdEmpresa, OperationDevolucionCrear, plan.OperationKey, FingerprintDevolucion(plan), async (transaction, payloadHash) =>
            {
                Guid id = await _store.InsertDevolucionAsync(plan, transaction, cancellationToken);
                foreach (ComercialEfectoInventario effect in plan.EfectosInventario)
                    await _inventory.ApplyAsync(effect, id, authenticatedUserId, transaction, cancellationToken);
                await _store.RecordOperationAsync(plan.IdEmpresa, OperationDevolucionCrear, plan.OperationKey, payloadHash, id, transaction, cancellationToken);
                return id;
            }, cancellationToken);

        public Task<ComercialOperacionResult> CancelarPedidoAsync(
            Guid idEmpresa,
            Guid idPedido,
            string operationKey,
            CancellationToken cancellationToken = default)
        {
            if (idEmpresa == Guid.Empty || idPedido == Guid.Empty || string.IsNullOrWhiteSpace(operationKey) || operationKey.Trim().Length > 120)
                throw new ComercialDomainException("PEDIDO_CANCELACION_INVALIDA");

            return ExecuteAsync(idEmpresa, OperationPedidoCancelar, operationKey.Trim(), async transaction =>
            {
                PedidoSnapshot order = await _store.GetPedidoAsync(idEmpresa, idPedido, transaction, cancellationToken)
                    ?? throw new ComercialDomainException("PEDIDO_NO_ENCONTRADO");
                if (order.IdEmpresa != idEmpresa) throw new ComercialDomainException("PEDIDO_TENANT_MISMATCH");
                if (!_rules.PuedeTransicionarPedido(order.Estado, PedidoClienteEstado.Cancelado))
                    throw new ComercialDomainException("PEDIDO_TRANSICION_INVALIDA");
                await _store.CancelPedidoAsync(idEmpresa, idPedido, transaction, cancellationToken);
                await _store.RecordOperationAsync(idEmpresa, OperationPedidoCancelar, operationKey.Trim(), idPedido, transaction, cancellationToken);
                return idPedido;
            }, cancellationToken);
        }

        public Task<ComercialOperacionResult> CancelarPedidoAsync(
            TenantDatabaseDescriptor tenant,
            Guid idEmpresa,
            Guid idPedido,
            string operationKey,
            CancellationToken cancellationToken = default)
        {
            if (idEmpresa == Guid.Empty || idPedido == Guid.Empty || string.IsNullOrWhiteSpace(operationKey) || operationKey.Trim().Length > 120)
                throw new ComercialDomainException("PEDIDO_CANCELACION_INVALIDA");
            return ExecuteAsync(tenant, idEmpresa, OperationPedidoCancelar, operationKey.Trim(), Fingerprint(new { idEmpresa, idPedido }), async (transaction, payloadHash) =>
            {
                PedidoSnapshot order = await _store.GetPedidoAsync(idEmpresa, idPedido, transaction, cancellationToken)
                    ?? throw new ComercialDomainException("PEDIDO_NO_ENCONTRADO");
                if (!_rules.PuedeTransicionarPedido(order.Estado, PedidoClienteEstado.Cancelado))
                    throw new ComercialDomainException("PEDIDO_TRANSICION_INVALIDA");
                await _store.CancelPedidoAsync(idEmpresa, idPedido, transaction, cancellationToken);
                await _store.RecordOperationAsync(idEmpresa, OperationPedidoCancelar, operationKey.Trim(), payloadHash, idPedido, transaction, cancellationToken);
                return idPedido;
            }, cancellationToken);
        }

        private async Task<ComercialOperacionResult> ExecuteAsync(
            Guid idEmpresa,
            string operationType,
            string operationKey,
            Func<IComercialTransaction, Task<Guid>> action,
            CancellationToken cancellationToken)
        {
            await using IComercialTransaction transaction = await _transactions.BeginSerializableAsync(cancellationToken);
            try
            {
                Guid? existing = await _store.FindOperationAsync(idEmpresa, operationType, operationKey, transaction, cancellationToken);
                if (existing.HasValue)
                {
                    await transaction.CommitAsync(cancellationToken);
                    return new ComercialOperacionResult(existing.Value, true, "OPERACION_REPETIDA");
                }

                Guid id = await action(transaction);
                await transaction.CommitAsync(cancellationToken);
                return new ComercialOperacionResult(id, false, "OK");
            }
            catch
            {
                try
                {
                    await transaction.RollbackAsync(cancellationToken);
                }
                catch
                {
                    // El error original conserva prioridad; el adaptador real debe registrar el rollback fallido.
                }
                throw;
            }
        }

        private async Task<ComercialOperacionResult> ExecuteAsync(
            TenantDatabaseDescriptor tenant,
            Guid idEmpresa,
            string operationType,
            string operationKey,
            string payloadHash,
            Func<IComercialTransaction, string, Task<Guid>> action,
            CancellationToken cancellationToken)
        {
            if (tenant == null || tenant.IdEmpresa != idEmpresa || idEmpresa == Guid.Empty)
                throw new ComercialDomainException("COMERCIAL_TENANT_MISMATCH");
            await using IComercialTransaction transaction = await _transactions.BeginSerializableAsync(tenant, cancellationToken);
            try
            {
                Guid? existing = await _store.FindOperationAsync(idEmpresa, operationType, operationKey, payloadHash, transaction, cancellationToken);
                if (existing.HasValue)
                {
                    await transaction.CommitAsync(cancellationToken);
                    return new ComercialOperacionResult(existing.Value, true, "OPERACION_REPETIDA");
                }
                Guid id = await action(transaction, payloadHash);
                await transaction.CommitAsync(cancellationToken);
                return new ComercialOperacionResult(id, false, "OK");
            }
            catch
            {
                try { await transaction.RollbackAsync(cancellationToken); } catch { }
                throw;
            }
        }

        private static string Fingerprint(object payload)
            => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload))));

        private static string FingerprintPedido(PedidoPlan plan) => Fingerprint(new
        {
            plan.IdEmpresa, plan.IdCliente, plan.IdSucursal, plan.IdCotizacion,
            plan.Contexto.IdVendedor, plan.Contexto.IdCajero, plan.Contexto.CajaCodigo,
            Lineas = plan.Lineas.Select(FingerprintLine)
        });

        private static string FingerprintVenta(VentaPlan plan, ComercialCobroPlan cobro) => Fingerprint(new
        {
            plan.IdEmpresa, plan.IdSucursal, plan.IdCliente, plan.Origen,
            Vendedor = plan.Contexto?.IdVendedor, Cajero = plan.Contexto?.IdCajero, Caja = plan.Contexto?.CajaCodigo,
            Lineas = plan.Lineas.Select(FingerprintLine),
            Pedidos = plan.AplicacionesPedido.Select(x => new { x.IdPedido, x.IdPedidoDetalle, x.CantidadAplicada }),
            Pagos = cobro.Pagos.Select(x => new { x.IdFormaPago, x.Monto, x.Referencia }),
            Documentos = cobro.Documentos.Select(x => new { x.Documento.Id })
        });

        private static string FingerprintDevolucion(DevolucionPlan plan) => Fingerprint(new
        {
            plan.IdEmpresa, plan.IdVenta, plan.IdSucursalOperacion, plan.IdVendedor, plan.IdCajero, plan.CajaCodigo,
            Lineas = plan.Lineas.Select(x => new { x.IdVentaDetalle, x.Cantidad, x.IdMotivoDevolucion, x.Observaciones })
        });

        private static object FingerprintLine(ComercialLineaPlan line) => new
        {
            line.Precio.Identidad.TipoIdentidad, line.Precio.Identidad.IdProductoServicio,
            line.Precio.Identidad.IdVariante, line.Precio.Identidad.IdPresentacionVenta,
            line.Cantidad, line.DescuentoAdicionalPct
        };
    }
}
