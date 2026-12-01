using checklistWs.Models.Comercial;

namespace checklistWs.Services.Comercial
{
    public sealed class ComercialRulesService
    {
        private const byte TipoProducto = 1;
        private const byte TipoServicio = 2;

        public ComercialIdentidadResult ResolverIdentidad(ComercialIdentidadRequest request)
        {
            if (request.IdProductoServicio == Guid.Empty || request.Cantidad <= 0)
            {
                return InvalidIdentity("IDENTIDAD_CANTIDAD_INVALIDA");
            }

            bool formaValida = request.TipoIdentidad switch
            {
                ComercialTipoIdentidad.Producto => request.TipoProductoServicio == TipoProducto && !request.IdVariante.HasValue && !request.IdPresentacionVenta.HasValue,
                ComercialTipoIdentidad.Servicio => request.TipoProductoServicio == TipoServicio && !request.IdVariante.HasValue && !request.IdPresentacionVenta.HasValue,
                ComercialTipoIdentidad.Variante => request.TipoProductoServicio == TipoProducto && request.IdVariante.HasValue && !request.IdPresentacionVenta.HasValue,
                ComercialTipoIdentidad.PresentacionVenta => request.TipoProductoServicio == TipoProducto && !request.IdVariante.HasValue && request.IdPresentacionVenta.HasValue,
                _ => false
            };
            if (!formaValida)
            {
                return InvalidIdentity("IDENTIDAD_FORMA_INVALIDA");
            }

            decimal cantidadBase = request.Cantidad;
            if (request.TipoIdentidad == ComercialTipoIdentidad.PresentacionVenta)
            {
                if (!request.EquivalenciaBasePresentacion.HasValue || request.EquivalenciaBasePresentacion.Value <= 0)
                {
                    return InvalidIdentity("PRESENTACION_EQUIVALENCIA_INVALIDA");
                }

                cantidadBase = checked(request.Cantidad * request.EquivalenciaBasePresentacion.Value);
            }

            bool mueveInventario = request.TipoProductoServicio == TipoProducto && request.CausaInventario;
            return new ComercialIdentidadResult
            {
                EsValida = true,
                Codigo = "OK",
                CantidadComercial = request.Cantidad,
                CantidadBaseInventario = mueveInventario ? cantidadBase : null,
                GeneraMovimientoInventario = mueveInventario
            };
        }

        public ComercialImporteResult CalcularImporte(ComercialImporteRequest request)
        {
            if (request.Cantidad <= 0 || request.PrecioUnitarioSnapshot < 0 || request.DescuentoPctSnapshot is < 0 or > 100)
            {
                throw new ArgumentException("IMPORTE_COMERCIAL_INVALIDO");
            }

            decimal bruto = RoundMoney(request.Cantidad * request.PrecioUnitarioSnapshot);
            decimal descuento = RoundMoney(bruto * request.DescuentoPctSnapshot / 100m);
            return new ComercialImporteResult
            {
                ImporteBruto = bruto,
                DescuentoImporte = descuento,
                Total = RoundMoney(bruto - descuento)
            };
        }

        public bool PuedeTransicionarPedido(PedidoClienteEstado actual, PedidoClienteEstado destino)
        {
            return actual is PedidoClienteEstado.Colocado or PedidoClienteEstado.Preparado &&
                destino is PedidoClienteEstado.Surtido or PedidoClienteEstado.Cancelado;
        }

        public DevolucionElegibilidadResult EvaluarDevolucion(DevolucionElegibilidadRequest request)
        {
            decimal disponible = request.CantidadDevuelta == 0m ? request.CantidadVendida : 0m;
            if (request.VentaCancelada) return InvalidReturn("VENTA_CANCELADA", disponible);
            if (request.DiasParaDevolver < 0) return InvalidReturn("POLITICA_DEVOLUCION_INVALIDA", disponible);
            if (request.FechaOperacion.Date > request.FechaVenta.Date.AddDays(request.DiasParaDevolver)) return InvalidReturn("DEVOLUCION_EXPIRADA", disponible);
            if (request.SinDevolucion) return InvalidReturn("RENGLON_SIN_DEVOLUCION", disponible);
            // Legacy devuelve el renglón completo de detnotas y lo marca devuelto una sola vez.
            if (request.CantidadDevuelta != 0m) return InvalidReturn("RENGLON_YA_DEVUELTO", disponible);
            if (request.CantidadSolicitada <= 0 || request.CantidadSolicitada != request.CantidadVendida)
                return InvalidReturn("DEVOLUCION_RENGLON_COMPLETO_REQUERIDA", disponible);
            if (request.EsServicio)
            {
                return new DevolucionElegibilidadResult
                {
                    EsElegible = false,
                    RequierePoliticaServicio = true,
                    Codigo = "POLITICA_DEVOLUCION_SERVICIO_REQUERIDA",
                    CantidadDisponible = disponible
                };
            }

            return new DevolucionElegibilidadResult { EsElegible = true, Codigo = "OK", CantidadDisponible = disponible };
        }

        private static ComercialIdentidadResult InvalidIdentity(string code) => new() { Codigo = code };
        private static DevolucionElegibilidadResult InvalidReturn(string code, decimal available) => new() { Codigo = code, CantidadDisponible = available };
        private static decimal RoundMoney(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }
}
