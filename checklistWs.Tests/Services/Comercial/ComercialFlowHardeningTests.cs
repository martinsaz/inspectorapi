using checklistWs.Models.Comercial;
using checklistWs.Services.Comercial;
using checklistWs.Services.Tenant;
using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialFlowHardeningTests
{
    private static readonly Guid Tenant = Guid.Parse("10000000-0000-0000-0000-000000000001");
    private static readonly Guid Branch = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid Customer = Guid.Parse("30000000-0000-0000-0000-000000000003");
    private static readonly Guid Product = Guid.Parse("40000000-0000-0000-0000-000000000004");
    private static readonly Guid PriceList = Guid.Parse("50000000-0000-0000-0000-000000000005");

    [Fact]
    public void Sale_from_order_uses_official_snapshot_not_supplied_price_or_discount()
    {
        ComercialLineaPlan official = PlannedLine(price: 125m, quantity: 2m, discount: 10m, correlation: Guid.NewGuid());
        Guid detailId = Guid.NewGuid();
        PedidoSnapshot order = Order(new PedidoLineaSnapshot(detailId, PedidoClienteEstado.Colocado, official));
        ComercialLineaCommand spoofed = Line(price: 1m, quantity: 2m, discount: 100m, correlation: Guid.NewGuid());

        VentaPlan sale = Sales().Plan(new VentaPlanCommand
        {
            IdEmpresa = Tenant,
            IdSucursal = Branch,
            IdCliente = Customer,
            Contexto = Context(),
            Origen = ComercialOrigenVenta.Pedido,
            Pedidos = new[] { new PedidoReferenciaCommand(order, new[] { detailId }) },
            OperationKey = "SALE-OFFICIAL-ORDER-SNAPSHOT",
            Lineas = new[] { spoofed }
        });

        ComercialLineaPlan persisted = Assert.Single(sale.Lineas);
        Assert.Equal(official.Precio.CorrelationId, persisted.Precio.CorrelationId);
        Assert.Equal(official.Precio.PrecioFinal, persisted.Precio.PrecioFinal);
        Assert.Equal(official.DescuentoAdicionalPct, persisted.DescuentoAdicionalPct);
        Assert.Equal(official.Total, sale.Total);
    }

    [Fact]
    public void Sale_from_multiple_orders_preserves_each_complete_official_line_even_with_same_identity()
    {
        ComercialLineaPlan firstLine = PlannedLine(100m, 1m, 0m, Guid.NewGuid());
        ComercialLineaPlan secondLine = PlannedLine(80m, 1m, 0m, Guid.NewGuid());
        PedidoSnapshot first = Order(new PedidoLineaSnapshot(Guid.NewGuid(), PedidoClienteEstado.Colocado, firstLine));
        PedidoSnapshot second = Order(new PedidoLineaSnapshot(Guid.NewGuid(), PedidoClienteEstado.Preparado, secondLine));

        VentaPlan sale = Sales().Plan(new VentaPlanCommand
        {
            IdEmpresa = Tenant,
            IdSucursal = Branch,
            IdCliente = Customer,
            Contexto = Context(),
            Origen = ComercialOrigenVenta.Pedido,
            Pedidos = new[]
            {
                new PedidoReferenciaCommand(first, new[] { first.Lineas[0].Id }),
                new PedidoReferenciaCommand(second, new[] { second.Lineas[0].Id })
            },
            OperationKey = "SALE-TWO-OFFICIAL-ORDERS",
            Lineas = Array.Empty<ComercialLineaCommand>()
        });

        Assert.Equal(2, sale.Lineas.Count);
        Assert.Equal(2, sale.AplicacionesPedido.Count);
        Assert.Equal(180m, sale.Total);
        Assert.Equal(new[] { firstLine.Precio.CorrelationId, secondLine.Precio.CorrelationId },
            sale.Lineas.Select(line => line.Precio.CorrelationId));
    }

    [Fact]
    public void Sale_from_order_rejects_spoofed_identity_or_quantity()
    {
        ComercialLineaPlan official = PlannedLine(100m, 2m, 0m, Guid.NewGuid());
        PedidoSnapshot order = Order(new PedidoLineaSnapshot(Guid.NewGuid(), PedidoClienteEstado.Colocado, official));
        ComercialDomainException error = Assert.Throws<ComercialDomainException>(() => Sales().Plan(new VentaPlanCommand
        {
            IdEmpresa = Tenant,
            IdSucursal = Branch,
            IdCliente = Customer,
            Contexto = Context(),
            Origen = ComercialOrigenVenta.Pedido,
            Pedidos = new[] { new PedidoReferenciaCommand(order, new[] { order.Lineas[0].Id }) },
            OperationKey = "SALE-SPOOFED-ORDER-LINE",
            Lineas = new[] { Line(100m, 1m, 0m, Guid.NewGuid()) }
        }));

        Assert.Equal("PEDIDO_REFERENCIAS_NO_COINCIDEN_CON_VENTA", error.Code);
    }

    [Theory]
    [InlineData(ComercialFormaPagoFamilia.CuponGiftCard)]
    [InlineData(ComercialFormaPagoFamilia.Credito)]
    [InlineData(ComercialFormaPagoFamilia.Monedero)]
    [InlineData(ComercialFormaPagoFamilia.Fiscal)]
    [InlineData(ComercialFormaPagoFamilia.Billetiza)]
    public async Task Every_advanced_payment_family_fails_closed_without_real_adapter(ComercialFormaPagoFamilia family)
    {
        ComercialDomainException error = await Assert.ThrowsAsync<ComercialDomainException>(() =>
            new ComercialPaymentCapabilityRegistry().ValidateAsync(
                Tenant, Branch, Customer, Guid.NewGuid(),
                new[] { new ComercialPagoCommand(Guid.NewGuid(), "ADV", family, 10m) }));

        Assert.Equal(family switch
        {
            ComercialFormaPagoFamilia.CuponGiftCard => "CAPACIDAD_CUPON_GIFTCARD_NO_CONFIGURADA",
            ComercialFormaPagoFamilia.Credito => "CAPACIDAD_CREDITO_NO_CONFIGURADA",
            ComercialFormaPagoFamilia.Monedero => "CAPACIDAD_MONEDERO_NO_CONFIGURADA",
            ComercialFormaPagoFamilia.Fiscal => "CAPACIDAD_FISCAL_NO_CONFIGURADA",
            ComercialFormaPagoFamilia.Billetiza => "CAPACIDAD_BILLETIZA_NO_CONFIGURADA",
            _ => throw new InvalidOperationException()
        }, error.Code);
    }

    [Fact]
    public async Task Unknown_payment_family_fails_closed_in_planning_and_capability_validation()
    {
        ComercialPagoCommand unknown = new(Guid.NewGuid(), "UNKNOWN", (ComercialFormaPagoFamilia)255, 10m);
        ComercialDomainException planning = Assert.Throws<ComercialDomainException>(() =>
            new ComercialPaymentPlanningService().Plan(10m, new[] { unknown }, null));
        ComercialDomainException capability = await Assert.ThrowsAsync<ComercialDomainException>(() =>
            new ComercialPaymentCapabilityRegistry().ValidateAsync(Tenant, Branch, null, Guid.NewGuid(), new[] { unknown }));

        Assert.Equal("FORMA_PAGO_FAMILIA_INVALIDA", planning.Code);
        Assert.Equal("FORMA_PAGO_FAMILIA_INVALIDA", capability.Code);
    }

    [Fact]
    public void Document_cannot_be_added_after_other_payments_already_cover_sale()
    {
        ComercialDocumentoSnapshot note = new(
            Guid.NewGuid(), ComercialDocumentoTipo.NotaCredito, ComercialDocumentoEstado.Vigente,
            "NC-1", 50m, 50m);
        ComercialDomainException error = Assert.Throws<ComercialDomainException>(() =>
            new ComercialPaymentPlanningService().Plan(
                100m,
                new[] { new ComercialPagoCommand(Guid.NewGuid(), "EFE", ComercialFormaPagoFamilia.Efectivo, 100m) },
                new[] { new ComercialDocumentoAplicacionCommand(note, 50m) }));

        Assert.Equal("VENTA_YA_CUBIERTA_DOCUMENTO_NO_PERMITIDO", error.Code);
    }

    [Fact]
    public void Zero_price_sale_remains_valid_and_requires_no_fake_payment()
    {
        VentaPlan sale = Sales().Plan(new VentaPlanCommand
        {
            IdEmpresa = Tenant,
            IdSucursal = Branch,
            Contexto = Context(),
            Origen = ComercialOrigenVenta.Libre,
            OperationKey = "SALE-ZERO-PRICE",
            Lineas = new[] { Line(0m, 1m, 0m, Guid.NewGuid()) }
        });
        ComercialCobroPlan charge = new ComercialPaymentPlanningService().Plan(sale.Total, null, null);

        Assert.Equal(0m, sale.Total);
        Assert.Equal(0m, charge.TotalCubierto);
        Assert.Empty(charge.Pagos);
    }

    [Fact]
    public void Operation_key_is_bounded_by_persisted_contract()
    {
        ComercialDomainException error = Assert.Throws<ComercialDomainException>(() =>
            new PedidoPlanningService(Lines()).Plan(new PedidoPlanCommand
            {
                IdEmpresa = Tenant,
                IdCliente = Customer,
                IdSucursal = Branch,
                Contexto = Context(),
                OperationKey = new string('X', 121),
                Lineas = new[] { Line(10m, 1m, 0m, Guid.NewGuid()) }
            }));

        Assert.Equal("OPERATION_KEY_INVALIDA", error.Code);
    }

    [Fact]
    public async Task Order_cancellation_operation_key_is_bounded_before_opening_transaction()
    {
        ComercialTransactionOrchestrator orchestrator = new(null!, null!, null!, new ComercialRulesService());
        ComercialDomainException error = await Assert.ThrowsAsync<ComercialDomainException>(() =>
            orchestrator.CancelarPedidoAsync(Tenant, Guid.NewGuid(), new string('X', 121)));

        Assert.Equal("PEDIDO_CANCELACION_INVALIDA", error.Code);
    }

    [Fact]
    public void Return_normalizes_null_observations_without_changing_whole_line_rule()
    {
        ComercialLineaPlan sold = PlannedLine(25m, 2m, 0m, Guid.NewGuid());
        Guid detailId = Guid.NewGuid();
        VentaSnapshot ticket = new(Guid.NewGuid(), Tenant, Branch, false, new DateTime(2026, 10, 1),
            new[] { new VentaLineaSnapshot(detailId, sold, 0m) });

        DevolucionPlan result = new DevolucionPlanningService(new ComercialRulesService()).Plan(new DevolucionPlanCommand
        {
            IdEmpresa = Tenant,
            Venta = ticket,
            IdSucursalOperacion = Branch,
            IdVendedor = Guid.NewGuid(),
            IdCajero = Guid.NewGuid(),
            IdCaja = Guid.NewGuid(),
            CajaCodigo = "01",
            FechaOperacion = new DateTime(2026, 10, 2),
            DiasParaDevolver = 10,
            OperationKey = "RETURN-NULL-NOTE",
            Lineas = new[] { new DevolucionLineaCommand(detailId, 2m, Guid.NewGuid(), "DEF", "Defecto", null!) }
        });

        Assert.Equal(string.Empty, Assert.Single(result.Lineas).Observaciones);
    }

    [Fact]
    public void Actor_and_context_resolution_require_active_tenant_scoped_users_and_detect_ambiguity()
    {
        string source = File.ReadAllText(Path.Combine(SolutionRoot(), "checklistWs", "Services", "Comercial", "ComercialAuthoritativeResolver.cs"));
        Assert.Contains("SELECT TOP(2) id FROM dbo.Usuarios", source);
        Assert.Contains("borrado=0 AND (Estado=1 OR Estatus=1)", source);
        Assert.Contains("CAJERO_IDENTIDAD_AMBIGUA", source);
        Assert.Contains("WHERE idEmpresa=@E AND id=@Id AND borrado=0 AND (Estado=1 OR Estatus=1)", source);
    }

    private static VentaPlanningService Sales() => new(Lines());
    private static ComercialLinePlanner Lines() => new(new ComercialRulesService());

    private static PedidoSnapshot Order(params PedidoLineaSnapshot[] lines)
        => new(Guid.NewGuid(), Tenant, Customer, Branch, PedidoClienteEstado.Colocado, lines);

    private static ComercialLineaPlan PlannedLine(decimal price, decimal quantity, decimal discount, Guid correlation)
        => Lines().Plan(Tenant, Line(price, quantity, discount, correlation));

    private static ComercialLineaCommand Line(decimal price, decimal quantity, decimal discount, Guid correlation)
    {
        ComercialIdentidad identity = new(ComercialTipoIdentidad.Producto, Product, ListaPreciosConstants.TipoProducto, CausaInventario: true);
        ComercialPrecioSnapshot snapshot = new(
            Tenant, PriceList, 1, 1, identity, price, price, 0m, price, 0, price,
            ListaPreciosResolutionCodes.PrecioLista, ListaPreciosConstants.ReglaVersionLp08,
            new DateTime(2026, 10, 18, 12, 0, 0, DateTimeKind.Utc), correlation);
        return new ComercialLineaCommand(snapshot, quantity, discount);
    }

    private static ComercialOperacionContexto Context() => new(
        Guid.Parse("60000000-0000-0000-0000-000000000006"), "Vendedor QA",
        Guid.Parse("70000000-0000-0000-0000-000000000007"), "Cajero QA", "01");

    private static string SolutionRoot()
    {
        DirectoryInfo? current = new(AppContext.BaseDirectory);
        while (current != null && !File.Exists(Path.Combine(current.FullName, "checklistWs.sln"))) current = current.Parent;
        return current?.FullName ?? throw new InvalidOperationException("SOLUTION_ROOT_NOT_FOUND");
    }
}
