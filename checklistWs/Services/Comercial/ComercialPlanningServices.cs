using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial
{
    public sealed class ComercialLinePlanner
    {
        private readonly ComercialRulesService _rules;

        public ComercialLinePlanner(ComercialRulesService rules)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        }

        public ComercialLineaPlan Plan(Guid idEmpresa, ComercialLineaCommand command)
        {
            if (command.Precio.IdEmpresa != idEmpresa)
            {
                throw new ComercialDomainException("COMERCIAL_TENANT_MISMATCH");
            }

            ComercialIdentidad identity = command.Precio.Identidad;
            ComercialIdentidadResult identityResult = _rules.ResolverIdentidad(new ComercialIdentidadRequest
            {
                TipoIdentidad = identity.TipoIdentidad,
                IdProductoServicio = identity.IdProductoServicio,
                IdVariante = identity.IdVariante,
                IdPresentacionVenta = identity.IdPresentacionVenta,
                TipoProductoServicio = identity.TipoProductoServicio,
                CausaInventario = identity.CausaInventario,
                Cantidad = command.Cantidad,
                EquivalenciaBasePresentacion = identity.EquivalenciaBase
            });
            if (!identityResult.EsValida)
            {
                throw new ComercialDomainException(identityResult.Codigo);
            }

            ComercialImporteResult amount = _rules.CalcularImporte(new ComercialImporteRequest
            {
                Cantidad = command.Cantidad,
                PrecioUnitarioSnapshot = command.Precio.PrecioFinal,
                DescuentoPctSnapshot = command.DescuentoAdicionalPct
            });

            return new ComercialLineaPlan(
                command.Precio,
                command.Cantidad,
                identityResult.CantidadBaseInventario,
                command.DescuentoAdicionalPct,
                amount.ImporteBruto,
                amount.DescuentoImporte,
                amount.Total);
        }
    }

    public sealed class PedidoPlanningService
    {
        private const byte CotizacionAutorizada = 3;
        private readonly ComercialLinePlanner _lines;

        public PedidoPlanningService(ComercialLinePlanner lines) => _lines = lines;

        public PedidoPlan Plan(PedidoPlanCommand command)
        {
            ValidateHeader(command.IdEmpresa, command.IdSucursal, command.OperationKey);
            ValidateContext(command.Contexto);
            if (command.IdCliente == Guid.Empty) throw new ComercialDomainException("PEDIDO_CLIENTE_REQUERIDO");
            if (command.IdCotizacion.HasValue && command.EstadoCotizacion != CotizacionAutorizada)
                throw new ComercialDomainException("COTIZACION_NO_AUTORIZADA");

            IReadOnlyList<ComercialLineaPlan> lines = PlanLines(command.IdEmpresa, command.Lineas);
            return new PedidoPlan(
                command.IdEmpresa,
                command.IdCliente,
                command.IdSucursal,
                command.IdCotizacion,
                command.OperationKey.Trim(),
                lines,
                Money(lines.Sum(x => x.ImporteBruto)),
                Money(lines.Sum(x => x.DescuentoImporte)),
                Money(lines.Sum(x => x.Total)),
                command.Contexto);
        }

        private IReadOnlyList<ComercialLineaPlan> PlanLines(Guid tenant, IReadOnlyList<ComercialLineaCommand> commands)
        {
            if (commands == null || commands.Count == 0) throw new ComercialDomainException("PEDIDO_SIN_PARTIDAS");
            List<ComercialLineaPlan> result = commands.Select(line => _lines.Plan(tenant, line)).ToList();
            EnsureNoDuplicateIdentities(result, "PEDIDO_IDENTIDAD_DUPLICADA");
            return result;
        }

        internal static void ValidateHeader(Guid tenant, Guid branch, string operationKey)
        {
            if (tenant == Guid.Empty) throw new ComercialDomainException("EMPRESA_REQUERIDA");
            if (branch == Guid.Empty) throw new ComercialDomainException("SUCURSAL_REQUERIDA");
            if (string.IsNullOrWhiteSpace(operationKey)) throw new ComercialDomainException("OPERATION_KEY_REQUERIDA");
            if (operationKey.Trim().Length > 120) throw new ComercialDomainException("OPERATION_KEY_INVALIDA");
        }

        internal static void ValidateContext(ComercialOperacionContexto context)
        {
            if (context == null || context.IdVendedor == Guid.Empty || string.IsNullOrWhiteSpace(context.VendedorNombreSnapshot))
                throw new ComercialDomainException("VENDEDOR_REQUERIDO");
            if (context.IdCajero == Guid.Empty || string.IsNullOrWhiteSpace(context.CajeroNombreSnapshot))
                throw new ComercialDomainException("CAJERO_REQUERIDO");
            if (string.IsNullOrWhiteSpace(context.CajaCodigo)) throw new ComercialDomainException("CAJA_REQUERIDA");
        }

        internal static void EnsureNoDuplicateIdentities(IEnumerable<ComercialLineaPlan> lines, string code)
        {
            bool duplicate = lines.GroupBy(x => new
            {
                x.Precio.Identidad.TipoIdentidad,
                x.Precio.Identidad.IdProductoServicio,
                x.Precio.Identidad.IdVariante,
                x.Precio.Identidad.IdPresentacionVenta
            }).Any(group => group.Count() > 1);
            if (duplicate) throw new ComercialDomainException(code);
        }

        internal static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }

    public sealed class VentaPlanningService
    {
        private readonly ComercialLinePlanner _lines;

        public VentaPlanningService(ComercialLinePlanner lines) => _lines = lines;

        public VentaPlan Plan(VentaPlanCommand command)
        {
            PedidoPlanningService.ValidateHeader(command.IdEmpresa, command.IdSucursal, command.OperationKey);
            PedidoPlanningService.ValidateContext(command.Contexto);
            IReadOnlyList<PedidoReferenciaCommand> orderReferences = command.Pedidos ?? Array.Empty<PedidoReferenciaCommand>();
            List<ComercialLineaPlan> lines;
            IReadOnlyList<VentaPedidoAplicacion> orderApplications;
            switch (command.Origen)
            {
                case ComercialOrigenVenta.Libre when orderReferences.Count == 0:
                    lines = PlanFreeSaleLines(command);
                    orderApplications = Array.Empty<VentaPedidoAplicacion>();
                    break;
                case ComercialOrigenVenta.Pedido when orderReferences.Count > 0:
                    (lines, orderApplications) = PlanOrderSaleLines(command, orderReferences);
                    break;
                default:
                    throw new ComercialDomainException("VENTA_ORIGEN_INVALIDO");
            }

            List<ComercialEfectoInventario> effects = lines
                .Select((line, index) => InventoryEffect(line, command.IdEmpresa, command.IdSucursal, command.OperationKey, index))
                .Where(effect => effect != null)
                .Cast<ComercialEfectoInventario>()
                .ToList();

            return new VentaPlan(
                command.IdEmpresa,
                command.IdSucursal,
                command.IdCliente,
                command.Origen,
                orderApplications,
                command.OperationKey.Trim(),
                lines,
                effects,
                PedidoPlanningService.Money(lines.Sum(x => x.ImporteBruto)),
                PedidoPlanningService.Money(lines.Sum(x => x.DescuentoImporte)),
                PedidoPlanningService.Money(lines.Sum(x => x.Total)),
                command.Contexto);
        }

        private List<ComercialLineaPlan> PlanFreeSaleLines(VentaPlanCommand command)
        {
            List<ComercialLineaPlan> lines = (command.Lineas ?? Array.Empty<ComercialLineaCommand>())
                .Select(line => _lines.Plan(command.IdEmpresa, line))
                .ToList();
            if (lines.Count == 0) throw new ComercialDomainException("VENTA_SIN_PARTIDAS");
            PedidoPlanningService.EnsureNoDuplicateIdentities(lines, "VENTA_IDENTIDAD_DUPLICADA");
            return lines;
        }

        private (List<ComercialLineaPlan> Lines, IReadOnlyList<VentaPedidoAplicacion> Applications) PlanOrderSaleLines(
            VentaPlanCommand command,
            IReadOnlyList<PedidoReferenciaCommand> orderReferences)
        {
            List<(Guid Pedido, PedidoLineaSnapshot Partida)> selected = new();
            foreach (PedidoReferenciaCommand reference in orderReferences)
            {
                PedidoSnapshot order = reference?.Pedido ?? throw new ComercialDomainException("PEDIDO_REFERENCIAS_INVALIDAS");
                if (order.IdEmpresa != command.IdEmpresa) throw new ComercialDomainException("PEDIDO_TENANT_MISMATCH");
                if (order.IdSucursal != command.IdSucursal) throw new ComercialDomainException("PEDIDO_SUCURSAL_MISMATCH");
                if (order.Estado is not (PedidoClienteEstado.Colocado or PedidoClienteEstado.Preparado)) throw new ComercialDomainException("PEDIDO_NO_SURTIBLE");
                if (command.IdCliente != order.IdCliente) throw new ComercialDomainException("PEDIDO_CLIENTE_MISMATCH");
                IReadOnlyList<Guid> detailIds = reference.IdsPedidoDetalle ?? Array.Empty<Guid>();
                if (detailIds.Count == 0 || detailIds.Count != detailIds.Distinct().Count())
                    throw new ComercialDomainException("PEDIDO_REFERENCIAS_INVALIDAS");
                foreach (Guid detailId in detailIds)
                {
                    PedidoLineaSnapshot detail = order.Lineas.SingleOrDefault(item => item.Id == detailId)
                        ?? throw new ComercialDomainException("PEDIDO_PARTIDA_NO_ENCONTRADA");
                    if (detail.Estado is PedidoClienteEstado.Surtido or PedidoClienteEstado.Cancelado)
                        throw new ComercialDomainException("PEDIDO_PARTIDA_NO_SURTIBLE");
                    selected.Add((order.Id, detail));
                }
            }
            if (selected.Select(item => item.Partida.Id).Distinct().Count() != selected.Count)
                throw new ComercialDomainException("PEDIDO_PARTIDA_DUPLICADA");

            // El Pedido es la fuente autoritativa de cantidades y snapshots. Las partidas
            // reenviadas por el cliente sólo pueden describir las identidades/cantidades
            // seleccionadas; nunca reemplazan precio, descuento o snapshot histórico.
            List<ComercialLineaPlan> officialLines = selected.Select(item => item.Partida.Linea).ToList();
            List<ComercialLineaPlan> suppliedLines = (command.Lineas ?? Array.Empty<ComercialLineaCommand>())
                .Select(line => _lines.Plan(command.IdEmpresa, line))
                .ToList();
            if (suppliedLines.Count > 0)
            {
                var expected = officialLines.GroupBy(IdentityKey).ToDictionary(
                group => group.Key,
                group => group.Sum(item => item.Cantidad));
                var actual = suppliedLines.GroupBy(IdentityKey).ToDictionary(group => group.Key, group => group.Sum(item => item.Cantidad));
                if (expected.Count != actual.Count || expected.Any(item => !actual.TryGetValue(item.Key, out decimal quantity) || quantity != item.Value))
                    throw new ComercialDomainException("PEDIDO_REFERENCIAS_NO_COINCIDEN_CON_VENTA");
            }

            return (officialLines, selected.Select(item => new VentaPedidoAplicacion(item.Pedido, item.Partida.Id, item.Partida.Linea.Cantidad)).ToArray());
        }

        private static string IdentityKey(ComercialLineaPlan line) => string.Join('|',
            (byte)line.Precio.Identidad.TipoIdentidad,
            line.Precio.Identidad.IdProductoServicio,
            line.Precio.Identidad.IdVariante,
            line.Precio.Identidad.IdPresentacionVenta);

        private static ComercialEfectoInventario? InventoryEffect(
            ComercialLineaPlan line,
            Guid tenant,
            Guid branch,
            string operationKey,
            int index)
        {
            if (!line.CantidadBaseInventario.HasValue) return null;
            return new ComercialEfectoInventario(
                ComercialEfectoInventarioTipo.SalidaVenta,
                tenant,
                branch,
                line.Precio.Identidad.IdProductoServicio,
                line.Precio.Identidad.IdVariante,
                line.CantidadBaseInventario.Value,
                $"{operationKey.Trim()}:INV:{index + 1}");
        }
    }

    public sealed class DevolucionPlanningService
    {
        private readonly ComercialRulesService _rules;

        public DevolucionPlanningService(ComercialRulesService rules) => _rules = rules;

        public DevolucionPlan Plan(DevolucionPlanCommand command)
        {
            if (command.Venta == null) throw new ComercialDomainException("VENTA_REQUERIDA");
            PedidoPlanningService.ValidateHeader(command.IdEmpresa, command.IdSucursalOperacion, command.OperationKey);
            if (command.Venta.IdEmpresa != command.IdEmpresa) throw new ComercialDomainException("VENTA_TENANT_MISMATCH");
            if (command.IdVendedor == Guid.Empty) throw new ComercialDomainException("VENDEDOR_REQUERIDO");
            if (command.IdCajero == Guid.Empty) throw new ComercialDomainException("CAJERO_REQUERIDO");
            if (command.IdCaja == Guid.Empty) throw new ComercialDomainException("CAJA_REQUERIDA");
            if (string.IsNullOrWhiteSpace(command.CajaCodigo)) throw new ComercialDomainException("CAJA_REQUERIDA");
            if (command.FechaOperacion.Date < command.Venta.FechaVenta.Date) throw new ComercialDomainException("FECHA_DEVOLUCION_INVALIDA");
            if (command.Lineas == null || command.Lineas.Count == 0) throw new ComercialDomainException("DEVOLUCION_SIN_PARTIDAS");
            if (command.Lineas.Select(x => x.IdVentaDetalle).Distinct().Count() != command.Lineas.Count)
                throw new ComercialDomainException("DEVOLUCION_PARTIDA_DUPLICADA");

            List<DevolucionLineaPlan> lines = new();
            List<ComercialEfectoInventario> effects = new();
            foreach ((DevolucionLineaCommand requested, int index) in command.Lineas.Select((line, index) => (line, index)))
            {
                VentaLineaSnapshot sold = command.Venta.Lineas.SingleOrDefault(x => x.Id == requested.IdVentaDetalle)
                    ?? throw new ComercialDomainException("VENTA_PARTIDA_NO_ENCONTRADA");
                if (requested.IdMotivoDevolucion == Guid.Empty || string.IsNullOrWhiteSpace(requested.MotivoCodigoSnapshot) || string.IsNullOrWhiteSpace(requested.MotivoNombreSnapshot))
                    throw new ComercialDomainException("MOTIVO_DEVOLUCION_REQUERIDO");
                bool service = sold.Linea.Precio.Identidad.TipoProductoServicio == ListaPreciosConstants.TipoServicio;
                DevolucionElegibilidadResult eligibility = _rules.EvaluarDevolucion(new DevolucionElegibilidadRequest
                {
                    VentaCancelada = command.Venta.Cancelada,
                    FechaVenta = command.Venta.FechaVenta,
                    FechaOperacion = command.FechaOperacion,
                    DiasParaDevolver = command.DiasParaDevolver,
                    CantidadVendida = sold.Linea.Cantidad,
                    CantidadDevuelta = sold.CantidadDevuelta,
                    CantidadSolicitada = requested.Cantidad,
                    EsServicio = service,
                    SinDevolucion = sold.SinDevolucion
                });
                if (!eligibility.EsElegible) throw new ComercialDomainException(eligibility.Codigo);

                decimal amount = sold.Linea.Total;
                decimal? baseQuantity = sold.Linea.CantidadBaseInventario;
                lines.Add(new DevolucionLineaPlan(
                    sold.Id, requested.Cantidad, baseQuantity, amount,
                    requested.IdMotivoDevolucion, requested.MotivoCodigoSnapshot.Trim(),
                    requested.MotivoNombreSnapshot.Trim(), requested.Observaciones?.Trim() ?? string.Empty));
                if (baseQuantity.HasValue)
                {
                    effects.Add(new ComercialEfectoInventario(
                        ComercialEfectoInventarioTipo.EntradaDevolucion,
                        command.IdEmpresa,
                        command.IdSucursalOperacion,
                        sold.Linea.Precio.Identidad.IdProductoServicio,
                        sold.Linea.Precio.Identidad.IdVariante,
                        baseQuantity.Value,
                        $"{command.OperationKey.Trim()}:INV:{index + 1}"));
                }
            }

            return new DevolucionPlan(
                command.IdEmpresa,
                command.Venta.Id,
                command.Venta.IdSucursal,
                command.IdSucursalOperacion,
                command.IdVendedor,
                command.IdCajero,
                command.CajaCodigo.Trim(),
                command.OperationKey.Trim(),
                lines,
                effects,
                PedidoPlanningService.Money(lines.Sum(x => x.Importe)),
                ComercialDocumentoTipo.NotaCredito,
                command.IdCaja);
        }
    }
}
