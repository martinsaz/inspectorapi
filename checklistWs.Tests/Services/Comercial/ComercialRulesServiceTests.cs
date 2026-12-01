using checklistWs.Models.Comercial;
using checklistWs.Services.Comercial;
using Xunit;

namespace checklistWs.Tests.Services.Comercial
{
    public sealed class ComercialRulesServiceTests
    {
        private readonly ComercialRulesService _service = new();

        [Theory]
        [InlineData(ComercialTipoIdentidad.Producto, 1, false, false)]
        [InlineData(ComercialTipoIdentidad.Servicio, 2, false, false)]
        [InlineData(ComercialTipoIdentidad.Variante, 1, true, false)]
        [InlineData(ComercialTipoIdentidad.PresentacionVenta, 1, false, true)]
        public void ResolverIdentidad_AcceptsOnlyCertifiedLp08Shapes(ComercialTipoIdentidad type, byte productType, bool variant, bool presentation)
        {
            ComercialIdentidadResult result = _service.ResolverIdentidad(new ComercialIdentidadRequest
            {
                TipoIdentidad = type,
                TipoProductoServicio = productType,
                IdProductoServicio = Guid.NewGuid(),
                IdVariante = variant ? Guid.NewGuid() : null,
                IdPresentacionVenta = presentation ? Guid.NewGuid() : null,
                Cantidad = 2,
                EquivalenciaBasePresentacion = presentation ? 6 : null,
                CausaInventario = productType == 1
            });

            Assert.True(result.EsValida);
            Assert.Equal(presentation ? 12m : productType == 1 ? 2m : null, result.CantidadBaseInventario);
        }

        [Fact]
        public void ResolverIdentidad_RejectsVariantPresentationCombination()
        {
            ComercialIdentidadResult result = _service.ResolverIdentidad(new ComercialIdentidadRequest
            {
                TipoIdentidad = ComercialTipoIdentidad.Variante,
                TipoProductoServicio = 1,
                IdProductoServicio = Guid.NewGuid(),
                IdVariante = Guid.NewGuid(),
                IdPresentacionVenta = Guid.NewGuid(),
                Cantidad = 1,
                CausaInventario = true
            });

            Assert.False(result.EsValida);
            Assert.Equal("IDENTIDAD_FORMA_INVALIDA", result.Codigo);
        }

        [Fact]
        public void Servicio_NeverProducesInventoryQuantity()
        {
            ComercialIdentidadResult result = _service.ResolverIdentidad(new ComercialIdentidadRequest
            {
                TipoIdentidad = ComercialTipoIdentidad.Servicio,
                TipoProductoServicio = 2,
                IdProductoServicio = Guid.NewGuid(),
                Cantidad = 3,
                CausaInventario = true
            });

            Assert.True(result.EsValida);
            Assert.False(result.GeneraMovimientoInventario);
            Assert.Null(result.CantidadBaseInventario);
        }

        [Fact]
        public void CalcularImporte_PreservesZeroPriceAndRoundsAwayFromZero()
        {
            Assert.Equal(0m, _service.CalcularImporte(new ComercialImporteRequest
            {
                Cantidad = 2,
                PrecioUnitarioSnapshot = 0,
                DescuentoPctSnapshot = 10
            }).Total);

            ComercialImporteResult result = _service.CalcularImporte(new ComercialImporteRequest
            {
                Cantidad = 3,
                PrecioUnitarioSnapshot = 10.005m,
                DescuentoPctSnapshot = 5
            });
            Assert.Equal(30.02m, result.ImporteBruto);
            Assert.Equal(1.50m, result.DescuentoImporte);
            Assert.Equal(28.52m, result.Total);
        }

        [Fact]
        public void Pedido_DoesNotInventPartialStateTransitions()
        {
            Assert.True(_service.PuedeTransicionarPedido(PedidoClienteEstado.Pendiente, PedidoClienteEstado.Surtido));
            Assert.True(_service.PuedeTransicionarPedido(PedidoClienteEstado.Pendiente, PedidoClienteEstado.Cancelado));
            Assert.False(_service.PuedeTransicionarPedido(PedidoClienteEstado.Surtido, PedidoClienteEstado.Pendiente));
        }

        [Fact]
        public void Devolucion_EnforcesWindowAndCompleteLegacyLine()
        {
            DevolucionElegibilidadResult ok = _service.EvaluarDevolucion(new DevolucionElegibilidadRequest
            {
                FechaVenta = new DateTime(2026, 10, 1),
                FechaOperacion = new DateTime(2026, 10, 10),
                DiasParaDevolver = 15,
                CantidadVendida = 3,
                CantidadDevuelta = 0,
                CantidadSolicitada = 3
            });
            Assert.True(ok.EsElegible);

            DevolucionElegibilidadResult expired = _service.EvaluarDevolucion(new DevolucionElegibilidadRequest
            {
                FechaVenta = new DateTime(2026, 10, 1),
                FechaOperacion = new DateTime(2026, 10, 17),
                DiasParaDevolver = 15,
                CantidadVendida = 3,
                CantidadSolicitada = 1
            });
            Assert.Equal("DEVOLUCION_EXPIRADA", expired.Codigo);

            DevolucionElegibilidadResult partial = _service.EvaluarDevolucion(new DevolucionElegibilidadRequest
            {
                FechaVenta = new DateTime(2026, 10, 1), FechaOperacion = new DateTime(2026, 10, 2),
                DiasParaDevolver = 15, CantidadVendida = 3, CantidadSolicitada = 1
            });
            Assert.Equal("DEVOLUCION_RENGLON_COMPLETO_REQUERIDA", partial.Codigo);
        }

        [Fact]
        public void ServicioReturn_RemainsFailClosedUntilPolicyExists()
        {
            DevolucionElegibilidadResult result = _service.EvaluarDevolucion(new DevolucionElegibilidadRequest
            {
                FechaVenta = DateTime.Today,
                FechaOperacion = DateTime.Today,
                DiasParaDevolver = 15,
                CantidadVendida = 1,
                CantidadSolicitada = 1,
                EsServicio = true
            });

            Assert.False(result.EsElegible);
            Assert.True(result.RequierePoliticaServicio);
            Assert.Equal("POLITICA_DEVOLUCION_SERVICIO_REQUERIDA", result.Codigo);
        }
    }
}
