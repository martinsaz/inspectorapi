using checklistWs.Models.Comercial;
using checklistWs.Services.Comercial;
using checklistWs.Services.Tenant;
using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialRuntimePreparationTests
{
    [Fact]
    public void RuntimeGuard_FailsClosedInDependencyOrder()
    {
        ComercialRuntimeGuard guard = new(new ComercialRuntimeReadiness(false, false, false, "", ""));
        Assert.Equal("COMERCIAL_SCOPE_NOT_REGISTERED", guard.Evaluate(ComercialRuntimeCapability.ReadCatalogs).Code);

        guard = new(new ComercialRuntimeReadiness(true, false, false, "", ""));
        Assert.Equal("COMERCIAL_GATE_NOT_REGISTERED", guard.Evaluate(ComercialRuntimeCapability.ReadCatalogs).Code);

        guard = new(new ComercialRuntimeReadiness(true, true, false, "", ""));
        Assert.Equal("COMERCIAL_SCHEMA_NOT_CERTIFIED", guard.Evaluate(ComercialRuntimeCapability.ReadCatalogs).Code);

        guard = new(new ComercialRuntimeReadiness(true, true, true, "", ""));
        Assert.Equal("COMERCIAL_ACCESS_PERMISSION_NOT_CONFIGURED", guard.Evaluate(ComercialRuntimeCapability.ReadSales).Code);

        guard = new(new ComercialRuntimeReadiness(true, true, true, "READ", ""));
        Assert.True(guard.Evaluate(ComercialRuntimeCapability.ReadSales).IsAllowed);
        Assert.Equal("COMERCIAL_WRITE_PERMISSION_NOT_CONFIGURED", guard.Evaluate(ComercialRuntimeCapability.ChargeSale).Code);
    }

    [Fact]
    public async Task DisabledRepository_NeverReturnsEmptyDataAsSuccess()
    {
        DisabledComercialQueryRepository repository = new();
        ComercialDomainException error = await Assert.ThrowsAsync<ComercialDomainException>(() =>
            repository.GetPaymentMethodsAsync(Guid.NewGuid(), Guid.NewGuid()));
        Assert.Equal("COMERCIAL_RUNTIME_NOT_ENABLED", error.Code);
    }

    [Theory]
    [InlineData(ComercialEfectoInventarioTipo.SalidaVenta, InventarioTipoMovimiento.Salida, "Venta")]
    [InlineData(ComercialEfectoInventarioTipo.EntradaDevolucion, InventarioTipoMovimiento.Entrada, "Devolucion")]
    public void InventoryAdapter_MapsOnlyCertifiedV1Movements(
        ComercialEfectoInventarioTipo source,
        InventarioTipoMovimiento expected,
        string origin)
    {
        Guid tenant = Guid.NewGuid();
        Guid branch = Guid.NewGuid();
        Guid product = Guid.NewGuid();
        Guid variant = Guid.NewGuid();
        Guid operation = Guid.NewGuid();
        Guid line = Guid.NewGuid();
        Guid user = Guid.NewGuid();
        DateTime occurred = new(2026, 10, 18, 12, 0, 0, DateTimeKind.Utc);

        InventarioMovimientoRequest request = new ComercialInventoryV1Adapter().Map(
            new ComercialEfectoInventario(source, tenant, branch, product, variant, 2.5m, "COM:INV:1"),
            operation, line, user, occurred);

        Assert.Equal(expected, request.TipoMovimiento);
        Assert.NotEqual(InventarioTipoMovimiento.Reserva, request.TipoMovimiento);
        Assert.Equal(origin, request.OrigenTipo);
        Assert.Equal(tenant, request.IdEmpresa);
        Assert.Equal(branch, request.IdSucursal);
        Assert.Equal(product, request.IdProductoServicio);
        Assert.Equal(variant, request.IdVariante);
        Assert.Equal(2.5m, request.CantidadBase);
        Assert.Equal(operation, request.OrigenId);
        Assert.Equal(line, request.OrigenPartidaId);
        Assert.Equal(user, request.IdUsuario);
        Assert.Equal(occurred, request.FechaMovimiento);
    }

    [Fact]
    public async Task AdvancedPaymentWithoutAdapter_FailsClosed_BasicPaymentDoesNotRequireOne()
    {
        ComercialPaymentCapabilityRegistry registry = new();
        Guid tenant = Guid.NewGuid();
        Guid branch = Guid.NewGuid();
        Guid user = Guid.NewGuid();

        await registry.ValidateAsync(tenant, branch, null, user, new[]
        {
            new ComercialPagoCommand(Guid.NewGuid(), "EFE", ComercialFormaPagoFamilia.Efectivo, 10m)
        });

        ComercialDomainException error = await Assert.ThrowsAsync<ComercialDomainException>(() =>
            registry.ValidateAsync(tenant, branch, null, user, new[]
            {
                new ComercialPagoCommand(Guid.NewGuid(), "CRE", ComercialFormaPagoFamilia.Credito, 10m)
            }));
        Assert.Equal("CAPACIDAD_CREDITO_NO_CONFIGURADA", error.Code);
    }

    [Fact]
    public async Task AdvancedPayment_UsesExactConfiguredAdapter()
    {
        RecordingPaymentAdapter adapter = new(ComercialFormaPagoFamilia.Monedero);
        ComercialPaymentCapabilityRegistry registry = new(new[] { adapter });
        Guid tenant = Guid.NewGuid();
        Guid branch = Guid.NewGuid();
        Guid customer = Guid.NewGuid();
        Guid user = Guid.NewGuid();
        ComercialPagoCommand payment = new(Guid.NewGuid(), "MON", ComercialFormaPagoFamilia.Monedero, 25m);

        await registry.ValidateAsync(tenant, branch, customer, user, new[] { payment });

        Assert.NotNull(adapter.Context);
        Assert.Equal(tenant, adapter.Context!.IdEmpresa);
        Assert.Equal(branch, adapter.Context.IdSucursal);
        Assert.Equal(customer, adapter.Context.IdCliente);
        Assert.Equal(user, adapter.Context.IdUsuario);
        Assert.Equal(payment, adapter.Context.Pago);

        Guid sale = Guid.NewGuid();
        FakeTransaction transaction = new();
        await registry.ApplyAsync(tenant,branch,customer,user,sale,new[]{payment},transaction);
        Assert.NotNull(adapter.ApplicationContext);
        Assert.Equal(sale,adapter.ApplicationContext!.IdVenta);
        Assert.Same(transaction,adapter.ApplicationContext.Transaction);
    }

    [Fact]
    public void PaymentAvailability_IsFamilySpecificAndReflectsInjectedAdapters()
    {
        ComercialPaymentCapabilityRegistry registry = new(new[]
        {
            new RecordingPaymentAdapter(ComercialFormaPagoFamilia.Monedero)
        });

        Assert.True(registry.GetAvailability(ComercialFormaPagoFamilia.Efectivo).Disponible);
        Assert.True(registry.GetAvailability(ComercialFormaPagoFamilia.Monedero).Disponible);
        ComercialPaymentCapabilityAvailability credit = registry.GetAvailability(ComercialFormaPagoFamilia.Credito);
        Assert.False(credit.Disponible);
        Assert.Equal("CAPACIDAD_CREDITO_NO_CONFIGURADA", credit.CodigoNoDisponible);
        Assert.Equal("CAPACIDAD_BILLETIZA_NO_CONFIGURADA",
            registry.GetAvailability(ComercialFormaPagoFamilia.Billetiza).CodigoNoDisponible);
    }

    [Fact]
    public void PaymentOption_PreservesAuthoritativeReferenceRequirement()
    {
        ComercialFormaPagoOption option = new(Guid.NewGuid(), "TDC", "Tarjeta", ComercialFormaPagoFamilia.Tarjeta,
            true, RequiereReferencia: true);

        Assert.True(option.RequiereReferencia);
        Assert.True(option.Disponible);
    }

    [Fact]
    public void RuntimeController_UsesInjectedPaymentRegistryAndPublishesAvailability()
    {
        string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../checklistWs"));
        string controller = File.ReadAllText(Path.Combine(root, "Controllers/Ventas/ComercialController.cs"));
        string program = File.ReadAllText(Path.Combine(root, "Program.cs"));

        Assert.Contains("ComercialPaymentCapabilityRegistry paymentCapabilities", controller);
        Assert.Contains("_paymentCapabilities.ValidateAsync", controller);
        Assert.DoesNotContain("new ComercialPaymentCapabilityRegistry().ValidateAsync", controller);
        Assert.Contains("Select(WithAvailability)", controller);
        Assert.Contains("AddScoped<checklistWs.Services.Comercial.ComercialPaymentCapabilityRegistry>()", program);
    }

    [Fact]
    public async Task EndpointApplicationPort_BlocksBeforeAnyUnconfiguredDependencyRuns()
    {
        ComercialEndpointApplicationService service = new(
            new ComercialRuntimeGuard(new ComercialRuntimeReadiness(false, false, false, "", "")),
            null!, null!, null!, null!, null!, null!);

        ComercialDomainException error = await Assert.ThrowsAsync<ComercialDomainException>(() =>
            service.CreateOrderAsync(new PedidoPlanCommand()));
        Assert.Equal("COMERCIAL_SCOPE_NOT_REGISTERED", error.Code);
    }

    [Fact]
    public void Endpoint_IsExposedOnlyBehindSignedContextPermissionAndPhysicalGate()
    {
        string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../checklistWs"));
        string program = File.ReadAllText(Path.Combine(root, "Program.cs"));
        string controllers = string.Join('\n', Directory.GetFiles(Path.Combine(root, "Controllers"), "*.cs", SearchOption.AllDirectories)
            .Select(File.ReadAllText));

        Assert.Contains("IComercialCompatibilityGate", program);
        Assert.Contains("api/Comercial", controllers, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("ProductosServiciosIdentityValidation.TryValidate", controllers);
        Assert.Contains("_authorization.AuthorizeAsync", controllers);
        Assert.Contains("_gate.EvaluateAsync", controllers);
    }

    private sealed class RecordingPaymentAdapter : IComercialTransactionalPaymentCapabilityAdapter
    {
        public RecordingPaymentAdapter(ComercialFormaPagoFamilia family) => Family = family;
        public ComercialFormaPagoFamilia Family { get; }
        public ComercialPaymentCapabilityContext? Context { get; private set; }
        public ComercialPaymentApplicationContext? ApplicationContext { get; private set; }

        public Task ValidateAsync(ComercialPaymentCapabilityContext context, CancellationToken cancellationToken = default)
        {
            Context = context;
            return Task.CompletedTask;
        }

        public Task ApplyAsync(ComercialPaymentApplicationContext context, CancellationToken cancellationToken = default)
        {
            ApplicationContext = context;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeTransaction : IComercialTransaction
    {
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
        public Task CommitAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task RollbackAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
