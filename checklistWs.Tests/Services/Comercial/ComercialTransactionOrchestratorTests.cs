using checklistWs.Models.Comercial;
using checklistWs.Services.Comercial;
using checklistWs.Services.Tenant;
using Xunit;

namespace checklistWs.Tests.Services.Comercial
{
    public sealed class ComercialTransactionOrchestratorTests
    {
        private static readonly Guid Tenant = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        private static readonly Guid Branch = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        private static readonly Guid Customer = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
        private static readonly Guid Product = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");

        [Fact]
        public async Task RepeatedSale_ReturnsOriginalAndDoesNotRepeatEffects()
        {
            SimulatedDatabase database = new();
            SimulatedInfrastructure infrastructure = new(database);
            ComercialTransactionOrchestrator orchestrator = Create(infrastructure);
            VentaPlan plan = SalePlan("SALE-IDEMPOTENT");

            ComercialOperacionResult first = await orchestrator.CobrarVentaAsync(plan);
            ComercialOperacionResult second = await orchestrator.CobrarVentaAsync(plan);

            Assert.False(first.Repetida);
            Assert.True(second.Repetida);
            Assert.Equal(first.Id, second.Id);
            Assert.Single(database.Sales);
            Assert.Single(database.InventoryEffects);
        }

        [Fact]
        public async Task PartialFailure_RollsBackHeaderAndInventoryInSimulation()
        {
            SimulatedDatabase database = new();
            SimulatedInfrastructure infrastructure = new(database) { FailInventoryAt = 1 };
            ComercialTransactionOrchestrator orchestrator = Create(infrastructure);

            await Assert.ThrowsAsync<InvalidOperationException>(() => orchestrator.CobrarVentaAsync(SalePlan("SALE-ROLLBACK")));

            Assert.Empty(database.Sales);
            Assert.Empty(database.InventoryEffects);
            Assert.Empty(database.Operations);
            Assert.Equal(1, infrastructure.Rollbacks);
            Assert.Equal(0, infrastructure.Commits);
        }

        [Fact]
        public async Task TransactionalPaymentFailure_RollsBackSaleBeforeCommit()
        {
            SimulatedDatabase database = new();
            SimulatedInfrastructure infrastructure = new(database);
            FailingPaymentAdapter adapter = new();
            ComercialTransactionOrchestrator orchestrator = new(infrastructure,infrastructure,infrastructure,
                new ComercialRulesService(),new ComercialPaymentCapabilityRegistry(new[]{adapter}));
            VentaPlan plan = SalePlan("SALE-PAYMENT-ROLLBACK");
            ComercialPagoCommand payment = new(Guid.NewGuid(),"MON",ComercialFormaPagoFamilia.Monedero,100m,"CLIENTE");
            ComercialCobroPlan charge = new ComercialPaymentPlanningService().Plan(100m,new[]{payment},null);
            TenantDatabaseDescriptor tenant = new(){IdEmpresa=Tenant,EmpresaKey="QA",ConnectionString="NOT_USED"};

            InvalidOperationException error = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                orchestrator.CobrarVentaAsync(tenant,plan,charge,Context().IdCajero));

            Assert.Equal("SIMULATED_PAYMENT_FAILURE",error.Message);
            Assert.True(adapter.Applied);
            Assert.Empty(database.Sales);
            Assert.Empty(database.InventoryEffects);
            Assert.Equal(1,infrastructure.Rollbacks);
            Assert.Equal(0,infrastructure.Commits);
        }

        [Fact]
        public async Task OrderCancellation_IsAtomicAndIdempotentByOperationKey()
        {
            SimulatedDatabase database = new();
            SimulatedInfrastructure infrastructure = new(database);
            ComercialTransactionOrchestrator orchestrator = Create(infrastructure);
            PedidoPlan orderPlan = OrderPlan("ORDER-CREATE");
            ComercialOperacionResult created = await orchestrator.CrearPedidoAsync(orderPlan);

            ComercialOperacionResult cancelled = await orchestrator.CancelarPedidoAsync(Tenant, created.Id, "ORDER-CANCEL");
            ComercialOperacionResult repeated = await orchestrator.CancelarPedidoAsync(Tenant, created.Id, "ORDER-CANCEL");

            Assert.False(cancelled.Repetida);
            Assert.True(repeated.Repetida);
            Assert.Equal(PedidoClienteEstado.Cancelado, database.Orders[created.Id].Estado);
            Assert.Equal(2, database.Operations.Count);
        }

        [Fact]
        public async Task SaleFromOrder_MarksOrderSuppliedInSameSimulatedTransaction()
        {
            SimulatedDatabase database = new();
            SimulatedInfrastructure infrastructure = new(database);
            ComercialTransactionOrchestrator orchestrator = Create(infrastructure);
            PedidoPlan orderPlan = OrderPlan("ORDER-FOR-SALE");
            ComercialOperacionResult created = await orchestrator.CrearPedidoAsync(orderPlan);
            PedidoSnapshot order = database.Orders[created.Id];
            VentaPlan sale = new VentaPlanningService(LinePlanner()).Plan(new VentaPlanCommand
            {
                IdEmpresa = Tenant,
                IdSucursal = Branch,
                IdCliente = Customer,
                Contexto = Context(),
                Origen = ComercialOrigenVenta.Pedido,
                Pedidos = new[] { new PedidoReferenciaCommand(order, order.Lineas.Select(line => line.Id).ToArray()) },
                OperationKey = "SALE-ORDER",
                Lineas = new[] { LineCommand() }
            });

            await orchestrator.CobrarVentaAsync(sale);

            Assert.Equal(PedidoClienteEstado.Surtido, database.Orders[created.Id].Estado);
            Assert.Single(database.Sales);
            Assert.Single(database.InventoryEffects);
        }

        [Fact]
        public async Task FailedOrderClose_RollsBackSaleAndInventoryInSimulation()
        {
            SimulatedDatabase database = new();
            SimulatedInfrastructure infrastructure = new(database);
            ComercialTransactionOrchestrator orchestrator = Create(infrastructure);
            ComercialOperacionResult created = await orchestrator.CrearPedidoAsync(OrderPlan("ORDER-CANCEL-BEFORE-SALE"));
            await orchestrator.CancelarPedidoAsync(Tenant, created.Id, "ORDER-CANCEL-FIRST");
            PedidoSnapshot cancelled = database.Orders[created.Id];

            VentaPlan invalidPlan = new(
                Tenant, Branch, Customer, ComercialOrigenVenta.Pedido,
                cancelled.Lineas.Select(line => new VentaPedidoAplicacion(cancelled.Id, line.Id, line.Linea.Cantidad)).ToArray(),
                "SALE-CANCELLED-ORDER",
                cancelled.Lineas.Select(line => line.Linea).ToArray(),
                new[] { new ComercialEfectoInventario(ComercialEfectoInventarioTipo.SalidaVenta, Tenant, Branch, Product, null, 1m, "SALE-CANCELLED-ORDER:INV:1") },
                100m, 0m, 100m);

            ComercialDomainException error = await Assert.ThrowsAsync<ComercialDomainException>(() => orchestrator.CobrarVentaAsync(invalidPlan));

            Assert.Equal("PEDIDO_TRANSICION_INVALIDA", error.Code);
            Assert.Empty(database.Sales);
            Assert.Empty(database.InventoryEffects);
        }

        [Fact]
        public async Task RepeatedReturn_DoesNotDuplicateHeaderOrInventoryEntry()
        {
            SimulatedDatabase database = new();
            SimulatedInfrastructure infrastructure = new(database);
            ComercialTransactionOrchestrator orchestrator = Create(infrastructure);
            DevolucionPlan plan = ReturnPlan("RETURN-IDEMPOTENT");

            ComercialOperacionResult first = await orchestrator.CrearDevolucionAsync(plan);
            ComercialOperacionResult repeated = await orchestrator.CrearDevolucionAsync(plan);

            Assert.False(first.Repetida);
            Assert.True(repeated.Repetida);
            Assert.Equal(first.Id, repeated.Id);
            Assert.Single(database.Returns);
            Assert.Single(database.InventoryEffects);
        }

        [Fact]
        public async Task ReturnInventoryFailure_RollsBackReturnInSimulation()
        {
            SimulatedDatabase database = new();
            SimulatedInfrastructure infrastructure = new(database) { FailInventoryAt = 1 };
            ComercialTransactionOrchestrator orchestrator = Create(infrastructure);

            await Assert.ThrowsAsync<InvalidOperationException>(() => orchestrator.CrearDevolucionAsync(ReturnPlan("RETURN-ROLLBACK")));

            Assert.Empty(database.Returns);
            Assert.Empty(database.InventoryEffects);
            Assert.Empty(database.Operations);
        }

        private static ComercialTransactionOrchestrator Create(SimulatedInfrastructure infrastructure)
            => new(infrastructure, infrastructure, infrastructure, new ComercialRulesService());

        private static PedidoPlan OrderPlan(string operationKey)
            => new PedidoPlanningService(LinePlanner()).Plan(new PedidoPlanCommand
            {
                IdEmpresa = Tenant, IdCliente = Customer, IdSucursal = Branch, Contexto = Context(), OperationKey = operationKey,
                Lineas = new[] { LineCommand() }
            });

        private static VentaPlan SalePlan(string operationKey)
            => new VentaPlanningService(LinePlanner()).Plan(new VentaPlanCommand
            {
                IdEmpresa = Tenant, IdSucursal = Branch, Contexto = Context(), Origen = ComercialOrigenVenta.Libre,
                OperationKey = operationKey, Lineas = new[] { LineCommand() }
            });

        private static DevolucionPlan ReturnPlan(string operationKey)
            => new(
                Tenant,
                Guid.NewGuid(),
                Branch,
                Branch,
                Guid.NewGuid(),
                Guid.NewGuid(),
                "01",
                operationKey,
                new[] { new DevolucionLineaPlan(Guid.NewGuid(), 1m, 1m, 100m, Guid.NewGuid(), "DEF", "Defecto", "") },
                new[] { new ComercialEfectoInventario(ComercialEfectoInventarioTipo.EntradaDevolucion, Tenant, Branch, Product, null, 1m, $"{operationKey}:INV:1") },
                100m);

        private static ComercialLineaCommand LineCommand()
        {
            ComercialIdentidad identity = new(ComercialTipoIdentidad.Producto, Product, 1, CausaInventario: true);
            ComercialPrecioSnapshot price = new(
                Tenant, Guid.NewGuid(), 1, 1, identity, 100m, 100m, 0m, 100m, 0, 100m,
                ListaPreciosResolutionCodes.PrecioLista, ListaPreciosConstants.ReglaVersionLp08,
                new DateTime(2026, 10, 18, 10, 0, 0, DateTimeKind.Utc),
                Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"));
            return new ComercialLineaCommand(price, 1m);
        }

        private static ComercialLinePlanner LinePlanner() => new(new ComercialRulesService());

        private static ComercialOperacionContexto Context() => new(
            Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Vendedor QA",
            Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Cajero QA", "01");

        private sealed class SimulatedDatabase
        {
            public Dictionary<Guid, PedidoSnapshot> Orders { get; set; } = new();
            public Dictionary<Guid, VentaPlan> Sales { get; set; } = new();
            public Dictionary<Guid, DevolucionPlan> Returns { get; set; } = new();
            public Dictionary<(Guid Tenant, string Type, string Key), Guid> Operations { get; set; } = new();
            public List<ComercialEfectoInventario> InventoryEffects { get; set; } = new();

            public SimulatedDatabase Clone() => new()
            {
                Orders = Orders.ToDictionary(x => x.Key, x => x.Value),
                Sales = Sales.ToDictionary(x => x.Key, x => x.Value),
                Returns = Returns.ToDictionary(x => x.Key, x => x.Value),
                Operations = Operations.ToDictionary(x => x.Key, x => x.Value),
                InventoryEffects = InventoryEffects.ToList()
            };

            public void ReplaceWith(SimulatedDatabase source)
            {
                Orders = source.Orders.ToDictionary(x => x.Key, x => x.Value);
                Sales = source.Sales.ToDictionary(x => x.Key, x => x.Value);
                Returns = source.Returns.ToDictionary(x => x.Key, x => x.Value);
                Operations = source.Operations.ToDictionary(x => x.Key, x => x.Value);
                InventoryEffects = source.InventoryEffects.ToList();
            }
        }

        private sealed class SimulatedTransaction : IComercialTransaction
        {
            private readonly SimulatedDatabase _durable;
            private bool _finished;
            public SimulatedTransaction(SimulatedDatabase durable) { _durable = durable; State = durable.Clone(); }
            public SimulatedDatabase State { get; }
            public Action? OnCommit { get; init; }
            public Action? OnRollback { get; init; }
            public Task CommitAsync(CancellationToken cancellationToken = default)
            {
                if (!_finished) { _durable.ReplaceWith(State); _finished = true; OnCommit?.Invoke(); }
                return Task.CompletedTask;
            }
            public Task RollbackAsync(CancellationToken cancellationToken = default)
            {
                if (!_finished) { _finished = true; OnRollback?.Invoke(); }
                return Task.CompletedTask;
            }
            public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        }

        private sealed class SimulatedInfrastructure : IComercialTransactionFactory, IComercialStore, IComercialInventoryWriter
        {
            private readonly SimulatedDatabase _database;
            public SimulatedInfrastructure(SimulatedDatabase database) => _database = database;
            public int FailInventoryAt { get; init; }
            public int Commits { get; private set; }
            public int Rollbacks { get; private set; }

            public Task<IComercialTransaction> BeginSerializableAsync(CancellationToken cancellationToken = default)
                => Task.FromResult<IComercialTransaction>(new SimulatedTransaction(_database)
                {
                    OnCommit = () => Commits++,
                    OnRollback = () => Rollbacks++
                });

            public Task<Guid?> FindOperationAsync(Guid idEmpresa, string operationType, string operationKey, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            {
                State(transaction).Operations.TryGetValue((idEmpresa, operationType, operationKey), out Guid id);
                return Task.FromResult<Guid?>(id == Guid.Empty ? null : id);
            }

            public Task<Guid> InsertPedidoAsync(PedidoPlan plan, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            {
                Guid id = Guid.NewGuid();
                State(transaction).Orders[id] = new PedidoSnapshot(
                    id, plan.IdEmpresa, plan.IdCliente, plan.IdSucursal, PedidoClienteEstado.Colocado,
                    plan.Lineas.Select(line => new PedidoLineaSnapshot(Guid.NewGuid(), PedidoClienteEstado.Colocado, line)).ToArray());
                return Task.FromResult(id);
            }

            public Task<PedidoSnapshot?> GetPedidoAsync(Guid idEmpresa, Guid idPedido, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            {
                State(transaction).Orders.TryGetValue(idPedido, out PedidoSnapshot? order);
                return Task.FromResult(order?.IdEmpresa == idEmpresa ? order : null);
            }

            public Task CancelPedidoAsync(Guid idEmpresa, Guid idPedido, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            {
                PedidoSnapshot order = State(transaction).Orders[idPedido];
                State(transaction).Orders[idPedido] = order with { Estado = PedidoClienteEstado.Cancelado };
                return Task.CompletedTask;
            }

            public Task<Guid> InsertVentaAsync(VentaPlan plan, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            {
                Guid id = Guid.NewGuid();
                State(transaction).Sales[id] = plan;
                return Task.FromResult(id);
            }

            public Task ApplyPedidoLinesAsync(Guid idEmpresa, Guid idPedido, IReadOnlyList<Guid> idPedidoDetalles, Guid idVenta, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            {
                PedidoSnapshot order = State(transaction).Orders[idPedido];
                PedidoLineaSnapshot[] lines = order.Lineas.Select(line => idPedidoDetalles.Contains(line.Id)
                    ? line with { Estado = PedidoClienteEstado.Surtido }
                    : line).ToArray();
                PedidoClienteEstado state = lines.All(line => line.Estado == PedidoClienteEstado.Surtido)
                    ? PedidoClienteEstado.Surtido
                    : order.Estado;
                State(transaction).Orders[idPedido] = order with { Estado = state, Lineas = lines };
                return Task.CompletedTask;
            }

            public Task<Guid> InsertDevolucionAsync(DevolucionPlan plan, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            {
                Guid id = Guid.NewGuid();
                State(transaction).Returns[id] = plan;
                return Task.FromResult(id);
            }

            public Task RecordOperationAsync(Guid idEmpresa, string operationType, string operationKey, Guid entityId, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            {
                State(transaction).Operations[(idEmpresa, operationType, operationKey)] = entityId;
                return Task.CompletedTask;
            }

            public Task ApplyAsync(ComercialEfectoInventario effect, IComercialTransaction transaction, CancellationToken cancellationToken = default)
            {
                SimulatedDatabase state = State(transaction);
                if (FailInventoryAt > 0 && state.InventoryEffects.Count + 1 == FailInventoryAt)
                    throw new InvalidOperationException("SIMULATED_INVENTORY_FAILURE");
                state.InventoryEffects.Add(effect);
                return Task.CompletedTask;
            }

            private static SimulatedDatabase State(IComercialTransaction transaction) => ((SimulatedTransaction)transaction).State;
        }

        private sealed class FailingPaymentAdapter : IComercialTransactionalPaymentCapabilityAdapter
        {
            public ComercialFormaPagoFamilia Family => ComercialFormaPagoFamilia.Monedero;
            public bool Applied { get; private set; }
            public Task ValidateAsync(ComercialPaymentCapabilityContext context,CancellationToken cancellationToken=default)
                => Task.CompletedTask;
            public Task ApplyAsync(ComercialPaymentApplicationContext context,CancellationToken cancellationToken=default)
            {
                Applied=true;
                throw new InvalidOperationException("SIMULATED_PAYMENT_FAILURE");
            }
        }
    }
}
