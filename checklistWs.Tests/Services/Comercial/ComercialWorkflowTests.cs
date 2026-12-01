using checklistWs.Models.Comercial;
using checklistWs.Services.Comercial;
using checklistWs.Services.Tenant;
using Xunit;

namespace checklistWs.Tests.Services.Comercial
{
    public sealed class ComercialWorkflowTests
    {
        private static readonly Guid Tenant = Guid.Parse("11111111-1111-1111-1111-111111111111");
        private static readonly Guid OtherTenant = Guid.Parse("22222222-2222-2222-2222-222222222222");
        private static readonly Guid Branch = Guid.Parse("33333333-3333-3333-3333-333333333333");
        private static readonly Guid Customer = Guid.Parse("44444444-4444-4444-4444-444444444444");
        private static readonly Guid Product = Guid.Parse("55555555-5555-5555-5555-555555555555");
        private static readonly Guid PriceList = Guid.Parse("66666666-6666-6666-6666-666666666666");

        [Fact]
        public async Task Lp08Adapter_PreservesCertifiedSnapshotWithoutRepricing()
        {
            Guid correlation = Guid.NewGuid();
            CapturingLp08Source source = new(new ListaPreciosResolutionResult
            {
                Resuelto = true,
                TenantId = Tenant,
                IdListaPrecio = PriceList,
                ListaSolicitada = 2,
                ListaEfectiva = 2,
                TipoIdentidad = ListaPreciosConstants.IdentidadProducto,
                IdProductoServicio = Product,
                PrecioBase = 120m,
                PrecioLista = 100m,
                DescuentoPct = 10m,
                SubtotalAntesRedondeo = 90m,
                RedondeoModo = ListaPreciosConstants.RedondeoSolo9,
                PrecioFinal = 89m,
                PrecioEfectivo = 89m,
                OrigenPrecio = ListaPreciosResolutionCodes.PrecioLista,
                ReglaVersion = ListaPreciosConstants.ReglaVersionLp08,
                FechaResolucionUtc = new DateTime(2026, 10, 18, 10, 0, 0, DateTimeKind.Utc),
                CorrelationId = correlation
            });
            ComercialIdentidad identity = ProductIdentity();

            ComercialPrecioSnapshot snapshot = await new ComercialLp08Adapter(source).ResolverAsync(Tenant, 2, identity);

            Assert.Equal(89m, snapshot.PrecioFinal);
            Assert.Equal(90m, snapshot.SubtotalAntesRedondeo);
            Assert.Equal(ListaPreciosConstants.RedondeoSolo9, snapshot.RedondeoModo);
            Assert.Equal(ListaPreciosConstants.ReglaVersionLp08, snapshot.ReglaVersion);
            Assert.Equal(correlation, snapshot.CorrelationId);
            Assert.Equal((byte)identity.TipoIdentidad, source.LastRequest!.TipoIdentidad);
            Assert.Equal(Product, source.LastRequest.IdProductoServicio);
        }

        [Fact]
        public async Task Lp08Adapter_RejectsForeignTenantSnapshot()
        {
            CapturingLp08Source source = new(ResolvedResult(OtherTenant));
            ComercialDomainException error = await Assert.ThrowsAsync<ComercialDomainException>(() =>
                new ComercialLp08Adapter(source).ResolverAsync(Tenant, 1, ProductIdentity()));
            Assert.Equal("LP08_TENANT_MISMATCH", error.Code);
        }

        [Fact]
        public async Task Lp08Adapter_EnsuresMissingListAndResolvesAgainLikeCotizaciones()
        {
            ListaPreciosResolutionResult before = ResolvedResult(Tenant);
            before.IdListaPrecio = null;
            EnsuringLp08Source source = new(before);
            ComercialPrecioSnapshot result = await new ComercialLp08Adapter(source).ResolverAsync(Tenant, 1, ProductIdentity());

            Assert.Equal(1, source.EnsureCalls);
            Assert.Equal(2, source.ResolveCalls);
            Assert.Equal(PriceList, result.IdListaPrecio);
        }

        [Fact]
        public void CommercialAmount_MatchesCotizacionesSnapshotArithmetic()
        {
            ComercialLineaPlan line = LinePlanner().Plan(Tenant, new ComercialLineaCommand(PriceSnapshot(price: 10.005m), 3m, 5m));

            // Mismo contrato de Cotizaciones: round(qty * PrecioFinal), round(bruto * descuento), round(resta).
            decimal expectedGross = Math.Round(3m * 10.005m, 2, MidpointRounding.AwayFromZero);
            decimal expectedDiscount = Math.Round(expectedGross * 5m / 100m, 2, MidpointRounding.AwayFromZero);
            Assert.Equal(expectedGross, line.ImporteBruto);
            Assert.Equal(expectedDiscount, line.DescuentoImporte);
            Assert.Equal(Math.Round(expectedGross - expectedDiscount, 2, MidpointRounding.AwayFromZero), line.Total);
        }

        [Fact]
        public void Pedido_FromAuthorizedQuote_HasNoInventoryEffects()
        {
            PedidoPlan order = new PedidoPlanningService(LinePlanner()).Plan(new PedidoPlanCommand
            {
                IdEmpresa = Tenant,
                IdCliente = Customer,
                IdSucursal = Branch,
                Contexto = Context(),
                IdCotizacion = Guid.NewGuid(),
                EstadoCotizacion = 3,
                OperationKey = "ORDER-1",
                Lineas = new[] { new ComercialLineaCommand(PriceSnapshot(), 2m) }
            });

            Assert.Single(order.Lineas);
            Assert.Equal(2m, order.Lineas[0].CantidadBaseInventario);
            Assert.DoesNotContain("Reserva", order.OperationKey, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void Pedido_RejectsNonAuthorizedQuoteAndForeignTenantSnapshot()
        {
            PedidoPlanningService service = new(LinePlanner());
            ComercialDomainException quoteError = Assert.Throws<ComercialDomainException>(() => service.Plan(new PedidoPlanCommand
            {
                IdEmpresa = Tenant, IdCliente = Customer, IdSucursal = Branch, Contexto = Context(), IdCotizacion = Guid.NewGuid(),
                EstadoCotizacion = 1, OperationKey = "ORDER-2", Lineas = new[] { new ComercialLineaCommand(PriceSnapshot(), 1m) }
            }));
            Assert.Equal("COTIZACION_NO_AUTORIZADA", quoteError.Code);

            ComercialDomainException tenantError = Assert.Throws<ComercialDomainException>(() => service.Plan(new PedidoPlanCommand
            {
                IdEmpresa = Tenant, IdCliente = Customer, IdSucursal = Branch, Contexto = Context(),
                OperationKey = "ORDER-3", Lineas = new[] { new ComercialLineaCommand(PriceSnapshot(tenant: OtherTenant), 1m) }
            }));
            Assert.Equal("COMERCIAL_TENANT_MISMATCH", tenantError.Code);
        }

        [Fact]
        public void VentaLibre_AllowsOptionalCustomerAndPlansProductExit()
        {
            VentaPlan sale = new VentaPlanningService(LinePlanner()).Plan(new VentaPlanCommand
            {
                IdEmpresa = Tenant,
                IdSucursal = Branch,
                IdCliente = null,
                Contexto = Context(),
                Origen = ComercialOrigenVenta.Libre,
                OperationKey = "SALE-FREE-1",
                Lineas = new[] { new ComercialLineaCommand(PriceSnapshot(), 2m) }
            });

            Assert.Empty(sale.AplicacionesPedido);
            ComercialEfectoInventario effect = Assert.Single(sale.EfectosInventario);
            Assert.Equal(ComercialEfectoInventarioTipo.SalidaVenta, effect.Tipo);
            Assert.Equal(2m, effect.CantidadBase);
        }

        [Fact]
        public void VentaFromPedido_AcceptsSelectedWholeLinesAcrossReferences()
        {
            ComercialLineaCommand line = new(PriceSnapshot(), 2m);
            ComercialLineaPlan orderLine = LinePlanner().Plan(Tenant, line);
            Guid detailId = Guid.NewGuid();
            PedidoSnapshot order = new(Guid.NewGuid(), Tenant, Customer, Branch, PedidoClienteEstado.Pendiente,
                new[] { new PedidoLineaSnapshot(detailId, PedidoClienteEstado.Colocado, orderLine) });
            VentaPlanningService service = new(LinePlanner());

            VentaPlan full = service.Plan(new VentaPlanCommand
            {
                IdEmpresa = Tenant, IdSucursal = Branch, IdCliente = Customer, Contexto = Context(), Origen = ComercialOrigenVenta.Pedido,
                Pedidos = new[] { new PedidoReferenciaCommand(order, new[] { detailId }) }, OperationKey = "SALE-ORDER-1", Lineas = new[] { line }
            });
            Assert.Equal(order.Id, Assert.Single(full.AplicacionesPedido).IdPedido);

            ComercialDomainException partial = Assert.Throws<ComercialDomainException>(() => service.Plan(new VentaPlanCommand
            {
                IdEmpresa = Tenant, IdSucursal = Branch, IdCliente = Customer, Contexto = Context(), Origen = ComercialOrigenVenta.Pedido,
                Pedidos = new[] { new PedidoReferenciaCommand(order, new[] { detailId }) }, OperationKey = "SALE-ORDER-2", Lineas = new[] { new ComercialLineaCommand(line.Precio, 1m) }
            }));
            Assert.Equal("PEDIDO_REFERENCIAS_NO_COINCIDEN_CON_VENTA", partial.Code);
        }

        [Fact]
        public void VentaFromPedido_AggregatesWholeLinesFromMultipleOrders()
        {
            ComercialLineaCommand unit = new(PriceSnapshot(), 1m);
            ComercialLineaPlan orderLine = LinePlanner().Plan(Tenant, unit);
            PedidoSnapshot first = new(Guid.NewGuid(), Tenant, Customer, Branch, PedidoClienteEstado.Colocado,
                new[] { new PedidoLineaSnapshot(Guid.NewGuid(), PedidoClienteEstado.Colocado, orderLine) });
            PedidoSnapshot second = new(Guid.NewGuid(), Tenant, Customer, Branch, PedidoClienteEstado.Preparado,
                new[] { new PedidoLineaSnapshot(Guid.NewGuid(), PedidoClienteEstado.Preparado, orderLine) });

            VentaPlan sale = new VentaPlanningService(LinePlanner()).Plan(new VentaPlanCommand
            {
                IdEmpresa = Tenant, IdSucursal = Branch, IdCliente = Customer, Contexto = Context(),
                Origen = ComercialOrigenVenta.Pedido, OperationKey = "SALE-MULTI-ORDER",
                Pedidos = new[]
                {
                    new PedidoReferenciaCommand(first, new[] { first.Lineas[0].Id }),
                    new PedidoReferenciaCommand(second, new[] { second.Lineas[0].Id })
                },
                Lineas = new[] { new ComercialLineaCommand(unit.Precio, 2m) }
            });

            Assert.Equal(2, sale.AplicacionesPedido.Count);
            Assert.Equal(new[] { first.Id, second.Id }, sale.AplicacionesPedido.Select(item => item.IdPedido));
        }

        [Fact]
        public void VariantPlansInventoryExitForProductAndPreservesVariant()
        {
            Guid variantId = Guid.NewGuid();
            ComercialIdentidad variant = new(
                ComercialTipoIdentidad.Variante,
                Product,
                1,
                IdVariante: variantId,
                CausaInventario: true);

            VentaPlan sale = new VentaPlanningService(LinePlanner()).Plan(new VentaPlanCommand
            {
                IdEmpresa = Tenant,
                IdSucursal = Branch,
                Contexto = Context(),
                Origen = ComercialOrigenVenta.Libre,
                OperationKey = "SALE-VARIANT",
                Lineas = new[] { new ComercialLineaCommand(PriceSnapshot(identity: variant), 3m) }
            });

            ComercialEfectoInventario effect = Assert.Single(sale.EfectosInventario);
            Assert.Equal(Product, effect.IdProductoServicio);
            Assert.Equal(variantId, effect.IdVariante);
            Assert.Equal(3m, effect.CantidadBase);
        }

        [Fact]
        public void PresentationUsesBaseEquivalenceAndServiceNeverMovesInventory()
        {
            ComercialIdentidad presentation = new(ComercialTipoIdentidad.PresentacionVenta, Product, 1, IdPresentacionVenta: Guid.NewGuid(), EquivalenciaBase: 6m, CausaInventario: true);
            ComercialIdentidad serviceIdentity = new(ComercialTipoIdentidad.Servicio, Guid.NewGuid(), 2, CausaInventario: false);
            VentaPlan sale = new VentaPlanningService(LinePlanner()).Plan(new VentaPlanCommand
            {
                IdEmpresa = Tenant, IdSucursal = Branch, Contexto = Context(), Origen = ComercialOrigenVenta.Libre, OperationKey = "SALE-MIXED",
                Lineas = new[]
                {
                    new ComercialLineaCommand(PriceSnapshot(identity: presentation), 2m),
                    new ComercialLineaCommand(PriceSnapshot(identity: serviceIdentity), 1m)
                }
            });

            ComercialEfectoInventario effect = Assert.Single(sale.EfectosInventario);
            Assert.Equal(Product, effect.IdProductoServicio);
            Assert.Null(effect.IdVariante);
            Assert.Equal(12m, effect.CantidadBase);
            Assert.Null(sale.Lineas[1].CantidadBaseInventario);
        }

        [Fact]
        public void ProductReturnByTicket_RequiresWholeLineAndUsesOperatingBranch()
        {
            ComercialLineaPlan soldLine = LinePlanner().Plan(Tenant, new ComercialLineaCommand(PriceSnapshot(price: 50m), 2m));
            Guid detailId = Guid.NewGuid();
            VentaSnapshot ticket = new(Guid.NewGuid(), Tenant, Branch, false, new DateTime(2026, 10, 1),
                new[] { new VentaLineaSnapshot(detailId, soldLine, 0m) });

            DevolucionPlan plan = new DevolucionPlanningService(new ComercialRulesService()).Plan(new DevolucionPlanCommand
            {
                IdEmpresa = Tenant, IdSucursalOperacion = OtherTenant, IdVendedor = Guid.NewGuid(), IdCajero = Guid.NewGuid(), IdCaja = Guid.NewGuid(), CajaCodigo = "01",
                Venta = ticket,
                FechaOperacion = new DateTime(2026, 10, 10),
                DiasParaDevolver = 15,
                OperationKey = "RETURN-1",
                Lineas = new[] { new DevolucionLineaCommand(detailId, 2m, Guid.NewGuid(), "DEF", "Defecto") }
            });

            Assert.Equal(100m, plan.Total);
            Assert.Equal(2m, Assert.Single(plan.EfectosInventario).CantidadBase);
            Assert.Equal(OtherTenant, plan.IdSucursalOperacion);
            Assert.Equal(ComercialDocumentoTipo.NotaCredito, plan.DocumentoEmitido);
            Assert.Equal(ComercialEfectoInventarioTipo.EntradaDevolucion, plan.EfectosInventario[0].Tipo);
        }

        [Fact]
        public void ServiceReturn_IsNotEnabledUntilPolicyIsProven()
        {
            ComercialIdentidad serviceIdentity = new(ComercialTipoIdentidad.Servicio, Guid.NewGuid(), 2);
            ComercialLineaPlan soldLine = LinePlanner().Plan(Tenant, new ComercialLineaCommand(PriceSnapshot(identity: serviceIdentity), 1m));
            Guid detailId = Guid.NewGuid();
            VentaSnapshot ticket = new(Guid.NewGuid(), Tenant, Branch, false, DateTime.Today,
                new[] { new VentaLineaSnapshot(detailId, soldLine, 0m) });

            ComercialDomainException error = Assert.Throws<ComercialDomainException>(() =>
                new DevolucionPlanningService(new ComercialRulesService()).Plan(new DevolucionPlanCommand
                {
                    IdEmpresa = Tenant, Venta = ticket, IdSucursalOperacion = Branch, IdVendedor = Guid.NewGuid(), IdCajero = Guid.NewGuid(), IdCaja = Guid.NewGuid(), CajaCodigo = "01",
                    FechaOperacion = DateTime.Today, DiasParaDevolver = 15,
                    OperationKey = "RETURN-SERVICE", Lineas = new[] { new DevolucionLineaCommand(detailId, 1m, Guid.NewGuid(), "OTR", "Otro") }
                }));
            Assert.Equal("POLITICA_DEVOLUCION_SERVICIO_REQUERIDA", error.Code);
        }

        private static ComercialLinePlanner LinePlanner() => new(new ComercialRulesService());

        private static ComercialOperacionContexto Context() => new(
            Guid.Parse("88888888-8888-8888-8888-888888888888"), "Vendedor QA",
            Guid.Parse("99999999-9999-9999-9999-999999999999"), "Cajero QA", "01");

        private static ComercialIdentidad ProductIdentity() => new(ComercialTipoIdentidad.Producto, Product, 1, CausaInventario: true);

        private static ComercialPrecioSnapshot PriceSnapshot(decimal price = 100m, Guid? tenant = null, ComercialIdentidad? identity = null)
            => new(tenant ?? Tenant, PriceList, 1, 1, identity ?? ProductIdentity(), price, price, 0m, price, 0, price,
                ListaPreciosResolutionCodes.PrecioLista, ListaPreciosConstants.ReglaVersionLp08,
                new DateTime(2026, 10, 18, 10, 0, 0, DateTimeKind.Utc), Guid.Parse("77777777-7777-7777-7777-777777777777"));

        private static ListaPreciosResolutionResult ResolvedResult(Guid tenant) => new()
        {
            Resuelto = true, TenantId = tenant, IdListaPrecio = PriceList, ListaSolicitada = 1, ListaEfectiva = 1,
            TipoIdentidad = 1, IdProductoServicio = Product, PrecioBase = 100m, SubtotalAntesRedondeo = 100m,
            PrecioFinal = 100m, PrecioEfectivo = 100m, ReglaVersion = ListaPreciosConstants.ReglaVersionLp08,
            CorrelationId = Guid.NewGuid(), FechaResolucionUtc = DateTime.UtcNow
        };

        private sealed class CapturingLp08Source : IComercialLp08Source
        {
            private readonly ListaPreciosResolutionResult _result;
            public CapturingLp08Source(ListaPreciosResolutionResult result) => _result = result;
            public ListaPreciosResolverRequest? LastRequest { get; private set; }
            public Task<Guid> EnsureListaAsync(Guid idEmpresa, int nivel, CancellationToken cancellationToken = default)
                => Task.FromResult(PriceList);
            public Task<ListaPreciosResolutionResult> ResolverPrecioAsync(Guid idEmpresa, ListaPreciosResolverRequest request, CancellationToken cancellationToken = default)
            {
                LastRequest = request;
                return Task.FromResult(_result);
            }
        }

        private sealed class EnsuringLp08Source : IComercialLp08Source
        {
            private readonly ListaPreciosResolutionResult _before;
            public EnsuringLp08Source(ListaPreciosResolutionResult before) => _before = before;
            public int EnsureCalls { get; private set; }
            public int ResolveCalls { get; private set; }
            public Task<Guid> EnsureListaAsync(Guid idEmpresa, int nivel, CancellationToken cancellationToken = default)
            {
                EnsureCalls++;
                return Task.FromResult(PriceList);
            }
            public Task<ListaPreciosResolutionResult> ResolverPrecioAsync(Guid idEmpresa, ListaPreciosResolverRequest request, CancellationToken cancellationToken = default)
            {
                ResolveCalls++;
                if (ResolveCalls > 1) _before.IdListaPrecio = PriceList;
                return Task.FromResult(_before);
            }
        }
    }
}
