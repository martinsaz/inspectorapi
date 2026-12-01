namespace checklistWs.Services.Tenant;

/// <summary>
/// Contrato oficial Comercial V1 registrado en el ciclo de schema CheckApp.
/// </summary>
public static class ComercialSchemaContractFactory
{
    public const string Scope = "Comercial";
    public const int Version = 1;
    public const string BaselineId = "COM-B20261018";

    public static SchemaContract GetV1Contract() => new(
        Scope,
        Version,
        "Comercial",
        new[]
        {
            FormasPago(), MotivosDevolucion(), SucursalesConfiguracion(), Pedidos(), PedidoDetalle(), PedidoHistorial(),
            Ventas(), VentaDetalle(), VentaPagos(), VentaPedidoAplicaciones(),
            Documentos(), DocumentoMovimientos(), Devoluciones(), DevolucionDetalle(), Operaciones()
        },
        new[]
        {
            "Raramuri.blzr/Components/Pages/Ventas/VentasNueva.razor",
            "Raramuri.blzr/Components/Pages/Ventas/VentasCotizaciones.razor",
            "Raramuri.blzr/Components/Pages/Ventas/VentasDevoluciones.razor",
            "Raramuri.blzr/Components/Pages/Clientes/ClientesPedidosReporte.razor",
            "sazapi/Endpoints/Program.Endpoints.Ventas.cs",
            "sazapi/Endpoints/Program.Endpoints.Cotizaciones.cs",
            "CheckApp LP-08 ListaPrecios",
            "CheckApp Inventario V1"
        },
        new DateTime(2026, 10, 18, 0, 0, 0, DateTimeKind.Utc));

    private static SchemaTableContract FormasPago() => Table("ComercialFormasPago", new[]
    {
        Id(), Tenant(), Identity(), Text("Clave", 30), Text("Nombre", 160), Tiny("Familia"),
        Text("ClaveFiscal", 10, true), Text("MetodoFiscal", 10, true), Bool("RequiereReferencia", "((0))"),
        Bool("PermiteCambio", "((0))"), Bool("Activo", "((1))"), MaxText("ConfiguracionJson", true),
        Created(), Updated()
    }, uniques: new[]
    {
        U("UX_ComercialFormasPago_Empresa_Id", "idEmpresa", "id"),
        U("UX_ComercialFormasPago_Empresa_IdentityKey", "idEmpresa", "identityKey"),
        UF("UX_ComercialFormasPago_Empresa_Clave_Activa", "Activo = 1", "idEmpresa", "Clave")
    }, checks: new[]
    {
        C("CK_ComercialFormasPago_Familia", "CHECK (Familia BETWEEN 1 AND 11)")
    }, indexes: new[]
    {
        IX("IX_ComercialFormasPago_Empresa_Activo_Nombre", "idEmpresa", "Activo", "Nombre")
    });

    private static SchemaTableContract MotivosDevolucion() => Table("ComercialMotivosDevolucion", new[]
    {
        Id(), Tenant(), Identity(), Text("Codigo", 40), Text("Nombre", 160), Bool("TipoDefecto", "((0))"),
        Bool("Activo", "((1))"), Created(), Updated()
    }, uniques: new[]
    {
        U("UX_ComercialMotivos_Empresa_Id", "idEmpresa", "id"),
        U("UX_ComercialMotivos_Empresa_IdentityKey", "idEmpresa", "identityKey"),
        UF("UX_ComercialMotivos_Empresa_Codigo_Activo", "Activo = 1", "idEmpresa", "Codigo")
    }, indexes: new[] { IX("IX_ComercialMotivos_Empresa_Activo_Nombre", "idEmpresa", "Activo", "Nombre") });

    private static SchemaTableContract SucursalesConfiguracion() => Table("ComercialSucursalesConfiguracion", new[]
    {
        Id(), Tenant(), Identity(), GuidCol("idSucursal"), Col("DiasParaDevolver", "INT", true), Created(), Updated()
    }, foreignKeys: new[]
    {
        FK("FK_ComercialSucursalConfig_Sucursal_EmpresaId",new[]{"idEmpresa","idSucursal"},"Sucursales")
    }, uniques: new[]
    {
        U("UX_ComercialSucursalConfig_Empresa_Id","idEmpresa","id"),
        U("UX_ComercialSucursalConfig_Empresa_IdentityKey","idEmpresa","identityKey"),
        U("UX_ComercialSucursalConfig_Empresa_Sucursal","idEmpresa","idSucursal")
    }, checks: new[]
    {
        C("CK_ComercialSucursalConfig_DiasDevolucion","CHECK (DiasParaDevolver IS NULL OR DiasParaDevolver >= 0)")
    });

    private static SchemaTableContract Pedidos() => Table("PedidosClientes", new[]
    {
        Id(), Tenant(), Identity(), Text("Folio", 30), Tiny("Estado"), GuidCol("idCliente"), GuidCol("idSucursal"),
        GuidCol("idCotizacionOrigen", true), GuidCol("idVendedor"), Text("VendedorNombreSnapshot", 160),
        GuidCol("idCajero"), Text("CajeroNombreSnapshot", 160), Text("CajaCodigo", 40),
        Tiny("ListaPrecioNivel"), GuidCol("idListaPrecio"), Text("Observaciones", 1000, false, "(N'')"),
        Money("Subtotal"), Money("DescuentoTotal"), Money("Total"), Text("OperationKey", 120),
        Created(), Updated(), Date("FechaPreparado", true), Date("FechaSurtido", true), Date("FechaCancelado", true)
    }, foreignKeys: new[]
    {
        FK("FK_Pedidos_Clientes_EmpresaId", new[]{"idEmpresa","idCliente"}, "Clientes"),
        FK("FK_Pedidos_Sucursales_EmpresaId", new[]{"idEmpresa","idSucursal"}, "Sucursales"),
        FK("FK_Pedidos_Cotizaciones_EmpresaId", new[]{"idEmpresa","idCotizacionOrigen"}, "Cotizaciones"),
        FK("FK_Pedidos_Listas_EmpresaId", new[]{"idEmpresa","idListaPrecio"}, "ListaPreciosListas")
    }, uniques: new[]
    {
        U("UX_Pedidos_Empresa_Id", "idEmpresa", "id"), U("UX_Pedidos_Empresa_IdentityKey", "idEmpresa", "identityKey"),
        U("UX_Pedidos_Empresa_Folio", "idEmpresa", "Folio"), U("UX_Pedidos_Empresa_Operacion", "idEmpresa", "OperationKey"),
        UF("UX_Pedidos_Empresa_Cotizacion", "idCotizacionOrigen IS NOT NULL", "idEmpresa", "idCotizacionOrigen")
    }, checks: new[]
    {
        C("CK_Pedidos_Estado", "CHECK (Estado IN (1, 2, 3, 4))"),
        C("CK_Pedidos_Lista", "CHECK (ListaPrecioNivel BETWEEN 1 AND 10)"),
        C("CK_Pedidos_Totales", "CHECK (Subtotal >= 0 AND DescuentoTotal >= 0 AND Total >= 0)"),
        C("CK_Pedidos_FechasEstado", "CHECK ((Estado = 1 AND FechaSurtido IS NULL AND FechaCancelado IS NULL) OR (Estado = 2 AND FechaPreparado IS NOT NULL AND FechaSurtido IS NULL AND FechaCancelado IS NULL) OR (Estado = 3 AND FechaSurtido IS NOT NULL AND FechaCancelado IS NULL) OR (Estado = 4 AND FechaCancelado IS NOT NULL AND FechaSurtido IS NULL))")
    }, indexes: new[]
    {
        IXD("IX_Pedidos_Empresa_Sucursal_Estado_Fecha", "idEmpresa", "idSucursal", "Estado", "FechaCreacion"),
        IX("IX_Pedidos_Empresa_Cliente_Estado", "idEmpresa", "idCliente", "Estado")
    });

    private static SchemaTableContract PedidoDetalle() => LineTable(
        "PedidosClientesDetalle", "idPedido", "PedidosClientes", "FK_PedidoDetalle_Pedido_EmpresaId",
        extra: new[] { Tiny("Estado"), Decimal("CantidadSurtida", 28, 12, false, "((0))") },
        extraChecks: new[]
        {
            C("CK_PedidoDetalle_Estado", "CHECK (Estado IN (1, 2, 3, 4))"),
            C("CK_PedidoDetalle_SurtidoCompleto", "CHECK (CantidadSurtida = 0 OR CantidadSurtida = Cantidad)")
        },
        extraIndexes: new[]
        {
            AsIndex(U("UX_PedidoDetalle_Pedido_Numero", "idEmpresa", "idPedido", "NumeroPartida")),
            IX("IX_PedidoDetalle_Empresa_Pedido_Estado", "idEmpresa", "idPedido", "Estado")
        });

    private static SchemaTableContract PedidoHistorial() => Table("PedidosClientesHistorial", new[]
    {
        Id(), Tenant(), GuidCol("idPedido"), GuidCol("idPedidoDetalle", true), Text("Evento", 50),
        Tiny("EstadoAnterior", true), Tiny("EstadoNuevo", true), MaxText("DatosJson", true),
        GuidCol("idUsuario", true), GuidCol("CorrelationId"), Created()
    }, foreignKeys: new[]
    {
        FK("FK_PedidoHistorial_Pedido_EmpresaId", new[]{"idEmpresa","idPedido"}, "PedidosClientes"),
        FK("FK_PedidoHistorial_Detalle_EmpresaId", new[]{"idEmpresa","idPedidoDetalle"}, "PedidosClientesDetalle")
    }, indexes: new[]
    {
        IXD("IX_PedidoHistorial_Empresa_Pedido_Fecha", "idEmpresa", "idPedido", "FechaCreacion"),
        IX("IX_PedidoHistorial_Empresa_Correlation", "idEmpresa", "CorrelationId")
    });

    private static SchemaTableContract Ventas() => Table("Ventas", new[]
    {
        Id(), Tenant(), Identity(), Text("Folio", 30), Tiny("Estado"), GuidCol("idSucursal"), GuidCol("idCliente", true),
        GuidCol("idVendedor"), Text("VendedorNombreSnapshot", 160), GuidCol("idCajero"), Text("CajeroNombreSnapshot", 160),
        Text("CajaCodigo", 40), Bool("RequiereFactura", "((0))"), Tiny("ListaPrecioNivel"), GuidCol("idListaPrecio"),
        Money("Subtotal"), Money("DescuentoTotal"), Money("Total"), Money("TotalPagado"), Money("Cambio"),
        Text("OperationKey", 120), Date("FechaVenta"), Created(), Date("FechaCancelado", true)
    }, foreignKeys: new[]
    {
        FK("FK_Ventas_Sucursales_EmpresaId", new[]{"idEmpresa","idSucursal"}, "Sucursales"),
        FK("FK_Ventas_Clientes_EmpresaId", new[]{"idEmpresa","idCliente"}, "Clientes"),
        FK("FK_Ventas_Listas_EmpresaId", new[]{"idEmpresa","idListaPrecio"}, "ListaPreciosListas")
    }, uniques: new[]
    {
        U("UX_Ventas_Empresa_Id", "idEmpresa", "id"), U("UX_Ventas_Empresa_IdentityKey", "idEmpresa", "identityKey"),
        U("UX_Ventas_Empresa_Folio", "idEmpresa", "Folio"), U("UX_Ventas_Empresa_Operacion", "idEmpresa", "OperationKey")
    }, checks: new[]
    {
        C("CK_Ventas_Estado", "CHECK (Estado IN (1, 2))"), C("CK_Ventas_Lista", "CHECK (ListaPrecioNivel BETWEEN 1 AND 10)"),
        C("CK_Ventas_Totales", "CHECK (Subtotal >= 0 AND DescuentoTotal >= 0 AND Total >= 0 AND TotalPagado >= 0 AND Cambio >= 0)"),
        C("CK_Ventas_Cancelacion", "CHECK ((Estado = 1 AND FechaCancelado IS NULL) OR (Estado = 2 AND FechaCancelado IS NOT NULL))")
    }, indexes: new[]
    {
        IXD("IX_Ventas_Empresa_Sucursal_Fecha", "idEmpresa", "idSucursal", "FechaVenta"),
        IXD("IX_Ventas_Empresa_Cliente_Fecha", "idEmpresa", "idCliente", "FechaVenta")
    });

    private static SchemaTableContract VentaDetalle() => LineTable(
        "VentasDetalle", "idVenta", "Ventas", "FK_VentaDetalle_Venta_EmpresaId",
        extra: new[] { GuidCol("idInventarioMovimiento", true), Bool("SinDevolucion", "((0))") },
        extraForeignKeys: new[] { FK("FK_VentaDetalle_Movimiento_EmpresaId", new[]{"idEmpresa","idInventarioMovimiento"}, "InventarioMovimientos") },
        extraIndexes: new[]
        {
            AsIndex(U("UX_VentaDetalle_Venta_Numero", "idEmpresa", "idVenta", "NumeroPartida"))
        });

    private static SchemaTableContract VentaPagos() => Table("VentasPagos", new[]
    {
        Id(), Tenant(), GuidCol("idVenta"), GuidCol("idFormaPago"), Text("ClaveSnapshot", 30), Tiny("FamiliaSnapshot"),
        Money("Monto"), Text("Referencia", 120, false, "(N'')"), MaxText("DatosAutorizacionJson", true), Created()
    }, foreignKeys: new[]
    {
        FK("FK_VentaPagos_Venta_EmpresaId", new[]{"idEmpresa","idVenta"}, "Ventas"),
        FK("FK_VentaPagos_Forma_EmpresaId", new[]{"idEmpresa","idFormaPago"}, "ComercialFormasPago")
    }, uniques: new[] { U("UX_VentaPagos_Empresa_Id", "idEmpresa", "id") },
       checks: new[] { C("CK_VentaPagos_Monto", "CHECK (Monto > 0)"), C("CK_VentaPagos_Familia", "CHECK (FamiliaSnapshot BETWEEN 1 AND 11)") },
       indexes: new[] { IX("IX_VentaPagos_Empresa_Venta", "idEmpresa", "idVenta") });

    private static SchemaTableContract VentaPedidoAplicaciones() => Table("VentasPedidosAplicaciones", new[]
    {
        Id(), Tenant(), GuidCol("idVenta"), GuidCol("idPedido"), GuidCol("idPedidoDetalle"),
        Decimal("CantidadAplicada", 28, 12), Created()
    }, foreignKeys: new[]
    {
        FK("FK_VentaPedidoApp_Venta_EmpresaId", new[]{"idEmpresa","idVenta"}, "Ventas"),
        FK("FK_VentaPedidoApp_Pedido_EmpresaId", new[]{"idEmpresa","idPedido"}, "PedidosClientes"),
        FK("FK_VentaPedidoApp_Detalle_EmpresaId", new[]{"idEmpresa","idPedidoDetalle"}, "PedidosClientesDetalle")
    }, uniques: new[]
    {
        U("UX_VentaPedidoApp_Empresa_Id", "idEmpresa", "id"),
        U("UX_VentaPedidoApp_Empresa_PedidoDetalle", "idEmpresa", "idPedidoDetalle")
    }, checks: new[] { C("CK_VentaPedidoApp_Cantidad", "CHECK (CantidadAplicada > 0)") },
       indexes: new[] { IX("IX_VentaPedidoApp_Empresa_Venta", "idEmpresa", "idVenta", "idPedido") });

    private static SchemaTableContract Documentos() => Table("ComercialDocumentos", new[]
    {
        Id(), Tenant(), Identity(), Text("Folio", 40), Tiny("Tipo"), Tiny("Estado"), GuidCol("idSucursalEmision"),
        GuidCol("idCliente", true), GuidCol("idDevolucionOrigen", true), Money("ImporteOriginal"), Money("ImporteDisponible"),
        Date("FechaEmision"), Date("FechaConsumo", true), Date("FechaCancelacion", true), Created()
    }, foreignKeys: new[]
    {
        FK("FK_Documentos_Sucursal_EmpresaId", new[]{"idEmpresa","idSucursalEmision"}, "Sucursales"),
        FK("FK_Documentos_Clientes_EmpresaId", new[]{"idEmpresa","idCliente"}, "Clientes"),
        FK("FK_Documentos_DevolucionOrigen_EmpresaId", new[]{"idEmpresa","idDevolucionOrigen"}, "Devoluciones")
    }, uniques: new[]
    {
        U("UX_Documentos_Empresa_Id", "idEmpresa", "id"), U("UX_Documentos_Empresa_IdentityKey", "idEmpresa", "identityKey"),
        U("UX_Documentos_Empresa_Tipo_Folio", "idEmpresa", "Tipo", "Folio")
    }, checks: new[]
    {
        C("CK_Documentos_Tipo", "CHECK (Tipo IN (1, 2))"), C("CK_Documentos_Estado", "CHECK (Estado IN (1, 2, 3))"),
        C("CK_Documentos_ConsumoTotal", "CHECK (ImporteOriginal > 0 AND (ImporteDisponible = ImporteOriginal OR ImporteDisponible = 0))"),
        C("CK_Documentos_Fechas", "CHECK ((Estado = 1 AND ImporteDisponible = ImporteOriginal AND FechaConsumo IS NULL AND FechaCancelacion IS NULL) OR (Estado = 2 AND ImporteDisponible = 0 AND FechaConsumo IS NOT NULL AND FechaCancelacion IS NULL) OR (Estado = 3 AND ImporteDisponible = 0 AND FechaCancelacion IS NOT NULL))")
    }, indexes: new[]
    {
        IX("IX_Documentos_Empresa_Estado_Folio", "idEmpresa", "Estado", "Tipo", "Folio"),
        IXD("IX_Documentos_Empresa_Cliente_Fecha", "idEmpresa", "idCliente", "FechaEmision")
    });

    private static SchemaTableContract DocumentoMovimientos() => Table("ComercialDocumentosMovimientos", new[]
    {
        Id(), Tenant(), GuidCol("idDocumento"), Tiny("TipoMovimiento"), GuidCol("idVenta", true), GuidCol("idDevolucion", true),
        Money("Monto"), GuidCol("idUsuario", true), GuidCol("CorrelationId"), Created()
    }, foreignKeys: new[]
    {
        FK("FK_DocMov_Documento_EmpresaId", new[]{"idEmpresa","idDocumento"}, "ComercialDocumentos"),
        FK("FK_DocMov_Venta_EmpresaId", new[]{"idEmpresa","idVenta"}, "Ventas"),
        FK("FK_DocMov_Devolucion_EmpresaId", new[]{"idEmpresa","idDevolucion"}, "Devoluciones")
    }, checks: new[]
    {
        C("CK_DocMov_Tipo", "CHECK (TipoMovimiento IN (1, 2, 3))"), C("CK_DocMov_Monto", "CHECK (Monto > 0)")
    }, indexes: new[]
    {
        IXD("IX_DocMov_Empresa_Documento_Fecha", "idEmpresa", "idDocumento", "FechaCreacion"),
        IX("IX_DocMov_Empresa_Correlation", "idEmpresa", "CorrelationId")
    });

    private static SchemaTableContract Devoluciones() => Table("Devoluciones", new[]
    {
        Id(), Tenant(), Identity(), Text("Folio", 30), GuidCol("idVenta"), GuidCol("idSucursalVenta"),
        GuidCol("idSucursalOperacion"), GuidCol("idNotaCredito"), Tiny("Estado"), GuidCol("idVendedor"),
        Text("VendedorNombreSnapshot", 160), GuidCol("idCajero"), Text("CajeroNombreSnapshot", 160),
        Text("CajaCodigo", 40), Money("Total"), Text("OperationKey", 120), Date("FechaDevolucion"),
        Created(), Date("FechaCancelacion", true)
    }, foreignKeys: new[]
    {
        FK("FK_Devoluciones_Venta_EmpresaId", new[]{"idEmpresa","idVenta"}, "Ventas"),
        FK("FK_Devoluciones_SucursalVenta_EmpresaId", new[]{"idEmpresa","idSucursalVenta"}, "Sucursales"),
        FK("FK_Devoluciones_SucursalOperacion_EmpresaId", new[]{"idEmpresa","idSucursalOperacion"}, "Sucursales"),
        FK("FK_Devoluciones_NotaCredito_EmpresaId", new[]{"idEmpresa","idNotaCredito"}, "ComercialDocumentos")
    }, uniques: new[]
    {
        U("UX_Devoluciones_Empresa_Id", "idEmpresa", "id"), U("UX_Devoluciones_Empresa_IdentityKey", "idEmpresa", "identityKey"),
        U("UX_Devoluciones_Empresa_Folio", "idEmpresa", "Folio"), U("UX_Devoluciones_Empresa_Operacion", "idEmpresa", "OperationKey"),
        U("UX_Devoluciones_Empresa_NotaCredito", "idEmpresa", "idNotaCredito")
    }, checks: new[]
    {
        C("CK_Devoluciones_Estado", "CHECK (Estado IN (1, 2))"), C("CK_Devoluciones_Total", "CHECK (Total >= 0)"),
        C("CK_Devoluciones_Cancelacion", "CHECK ((Estado = 1 AND FechaCancelacion IS NULL) OR (Estado = 2 AND FechaCancelacion IS NOT NULL))")
    }, indexes: new[]
    {
        IXD("IX_Devoluciones_Empresa_SucursalOperacion_Fecha", "idEmpresa", "idSucursalOperacion", "FechaDevolucion"),
        IX("IX_Devoluciones_Empresa_Venta", "idEmpresa", "idVenta")
    });

    private static SchemaTableContract DevolucionDetalle() => Table("DevolucionesDetalle", new[]
    {
        Id(), Tenant(), GuidCol("idDevolucion"), GuidCol("idVentaDetalle"), GuidCol("idMotivoDevolucion"),
        Text("MotivoCodigoSnapshot", 40), Text("MotivoNombreSnapshot", 160), Decimal("CantidadSnapshot", 28, 12),
        Decimal("CantidadBaseSnapshot", 28, 12, true), Money("Importe"), GuidCol("idInventarioMovimiento", true),
        Text("Observaciones", 500, false, "(N'')"), Created()
    }, foreignKeys: new[]
    {
        FK("FK_DevDetalle_Devolucion_EmpresaId", new[]{"idEmpresa","idDevolucion"}, "Devoluciones"),
        FK("FK_DevDetalle_VentaDetalle_EmpresaId", new[]{"idEmpresa","idVentaDetalle"}, "VentasDetalle"),
        FK("FK_DevDetalle_Motivo_EmpresaId", new[]{"idEmpresa","idMotivoDevolucion"}, "ComercialMotivosDevolucion"),
        FK("FK_DevDetalle_Movimiento_EmpresaId", new[]{"idEmpresa","idInventarioMovimiento"}, "InventarioMovimientos")
    }, uniques: new[]
    {
        U("UX_DevDetalle_Empresa_Id", "idEmpresa", "id"),
        U("UX_DevDetalle_Empresa_VentaDetalle", "idEmpresa", "idVentaDetalle")
    }, checks: new[] { C("CK_DevDetalle_Importes", "CHECK (CantidadSnapshot > 0 AND Importe >= 0)") },
       indexes: new[] { IX("IX_DevDetalle_Empresa_Devolucion", "idEmpresa", "idDevolucion") });

    private static SchemaTableContract Operaciones() => Table("ComercialOperaciones", new[]
    {
        Id(), Tenant(), Text("TipoOperacion", 40), Text("OperationKey", 120), Text("PayloadHash", 64),
        GuidCol("idEntidadResultado", true), Tiny("Estado"), MaxText("ResultadoJson", true),
        GuidCol("idUsuario", true), Created(), Updated()
    }, uniques: new[]
    {
        U("UX_ComercialOperaciones_Empresa_Id", "idEmpresa", "id"),
        U("UX_ComercialOperaciones_Empresa_Tipo_Key", "idEmpresa", "TipoOperacion", "OperationKey")
    }, checks: new[] { C("CK_ComercialOperaciones_Estado", "CHECK (Estado IN (1, 2, 3))") },
       indexes: new[] { IXD("IX_ComercialOperaciones_Empresa_Fecha", "idEmpresa", "FechaCreacion") });

    private static SchemaTableContract LineTable(
        string name, string parentColumn, string parentTable, string parentFk,
        IReadOnlyCollection<SchemaColumnContract>? extra = null,
        IReadOnlyCollection<SchemaForeignKeyContract>? extraForeignKeys = null,
        IReadOnlyCollection<SchemaCheckContract>? extraChecks = null,
        IReadOnlyCollection<SchemaIndexContract>? extraIndexes = null)
    {
        List<SchemaColumnContract> columns = new()
        {
            Id(), Tenant(), GuidCol(parentColumn), Int("NumeroPartida"), Tiny("TipoIdentidad"),
            GuidCol("idProductoServicio"), GuidCol("idVariante", true), GuidCol("idPresentacionVenta", true),
            Text("CodigoSnapshot", 50), Text("NombreSnapshot", 200), Text("UnidadSnapshot", 100),
            Decimal("Cantidad", 28, 12), Decimal("EquivalenciaBaseSnapshot", 28, 12, true),
            Decimal("CantidadBaseSnapshot", 28, 12, true), Money("PrecioUnitarioSnapshot"),
            Decimal("DescuentoPctSnapshot", 9, 2), Money("TotalSnapshot"), MaxText("Lp08Snapshot"), Created()
        };
        columns.AddRange(extra ?? Array.Empty<SchemaColumnContract>());
        List<SchemaForeignKeyContract> fks = new()
        {
            FK(parentFk, new[]{"idEmpresa",parentColumn}, parentTable),
            FK($"FK_{name}_Producto_EmpresaId", new[]{"idEmpresa","idProductoServicio"}, "ProductosServicios"),
            FK($"FK_{name}_Variante_EmpresaId", new[]{"idEmpresa","idVariante"}, "ProductosServiciosVariantes"),
            FK($"FK_{name}_Presentacion_EmpresaId", new[]{"idEmpresa","idPresentacionVenta"}, "ProductosServiciosPresentacionesVenta")
        };
        fks.AddRange(extraForeignKeys ?? Array.Empty<SchemaForeignKeyContract>());
        List<SchemaCheckContract> checks = new()
        {
            C($"CK_{name}_Identidad", "CHECK (TipoIdentidad IN (1, 2, 3, 4))"),
            C($"CK_{name}_Forma", "CHECK ((TipoIdentidad IN (1, 2) AND idVariante IS NULL AND idPresentacionVenta IS NULL) OR (TipoIdentidad = 3 AND idVariante IS NOT NULL AND idPresentacionVenta IS NULL) OR (TipoIdentidad = 4 AND idVariante IS NULL AND idPresentacionVenta IS NOT NULL))"),
            C($"CK_{name}_Cantidad", "CHECK (Cantidad > 0 AND (CantidadBaseSnapshot IS NULL OR CantidadBaseSnapshot > 0))"),
            C($"CK_{name}_Importe", "CHECK (PrecioUnitarioSnapshot >= 0 AND DescuentoPctSnapshot BETWEEN 0 AND 100 AND TotalSnapshot >= 0)")
        };
        checks.AddRange(extraChecks ?? Array.Empty<SchemaCheckContract>());
        return Table(name, columns, fks, indexes: extraIndexes, checks: checks);
    }

    private static SchemaTableContract Table(
        string name,
        IReadOnlyCollection<SchemaColumnContract> columns,
        IReadOnlyCollection<SchemaForeignKeyContract>? foreignKeys = null,
        IReadOnlyCollection<SchemaUniqueContract>? uniques = null,
        IReadOnlyCollection<SchemaCheckContract>? checks = null,
        IReadOnlyCollection<SchemaIndexContract>? indexes = null)
    {
        List<SchemaUniqueContract> allUniques = (uniques ?? Array.Empty<SchemaUniqueContract>()).ToList();
        if (!allUniques.Any(value => value.Columns.SequenceEqual(new[] { "idEmpresa", "id" })))
            allUniques.Insert(0, U($"UX_{name}_Empresa_Id", "idEmpresa", "id"));
        return new SchemaTableContract(
            "dbo", name, columns, new SchemaPrimaryKeyContract($"PK_{name}", new[] { "id" }, true),
            foreignKeys ?? Array.Empty<SchemaForeignKeyContract>(),
            allUniques,
            checks ?? Array.Empty<SchemaCheckContract>(),
            (indexes ?? Array.Empty<SchemaIndexContract>()).Concat(allUniques.Select(AsIndex)).ToArray());
    }

    private static SchemaColumnContract Id() => GuidCol("id", false, "(NEWID())");
    private static SchemaColumnContract Tenant() => GuidCol("idEmpresa");
    private static SchemaColumnContract Identity() => GuidCol("identityKey", false, "(NEWID())");
    private static SchemaColumnContract Created() => Date("FechaCreacion", false, "(SYSUTCDATETIME())");
    private static SchemaColumnContract Updated() => Date("FechaActualizacion", false, "(SYSUTCDATETIME())");
    private static SchemaColumnContract GuidCol(string name, bool nullable = false, string? def = null) => Col(name, "UNIQUEIDENTIFIER", nullable, def: def);
    private static SchemaColumnContract Text(string name, int length, bool nullable = false, string? def = null) => Col(name, $"NVARCHAR({length})", nullable, length, def: def);
    private static SchemaColumnContract MaxText(string name, bool nullable = false) => Col(name, "NVARCHAR(MAX)", nullable, -1);
    private static SchemaColumnContract Tiny(string name, bool nullable = false) => Col(name, "TINYINT", nullable);
    private static SchemaColumnContract Int(string name) => Col(name, "INT", false);
    private static SchemaColumnContract Bool(string name, string def) => Col(name, "BIT", false, def: def);
    private static SchemaColumnContract Money(string name) => Decimal(name, 18, 2);
    private static SchemaColumnContract Decimal(string name, byte precision, int scale, bool nullable = false, string? def = null) => Col(name, $"DECIMAL({precision},{scale})", nullable, precision: precision, scale: scale, def: def);
    private static SchemaColumnContract Date(string name, bool nullable = false, string? def = null) => Col(name, "DATETIME2(0)", nullable, scale: 0, def: def);
    private static SchemaColumnContract Col(string name, string type, bool nullable, int? max = null, byte? precision = null, int? scale = null, string? def = null) => new(name, type, max, precision, scale, nullable, def, false, false, null);
    private static SchemaForeignKeyContract FK(string name, string[] columns, string table) => new(name, columns, "dbo", table, new[] { "idEmpresa", "id" });
    private static SchemaUniqueContract U(string name, params string[] columns) => new(name, columns, null);
    private static SchemaUniqueContract UF(string name, string filter, params string[] columns) => new(name, columns, filter);
    private static SchemaCheckContract C(string name, string definition) => new(name, definition);
    private static SchemaIndexContract IX(string name, params string[] columns) => new(name, false, false, columns.Select(x => new SchemaIndexColumnContract(x, false)).ToArray(), Array.Empty<string>(), null);
    private static SchemaIndexContract IXD(string name, params string[] columns) => new(name, false, false, columns.Select((x, i) => new SchemaIndexColumnContract(x, i == columns.Length - 1)).ToArray(), Array.Empty<string>(), null);
    private static SchemaIndexContract AsIndex(SchemaUniqueContract value) => new(value.Name, true, false, value.Columns.Select(x => new SchemaIndexColumnContract(x, false)).ToArray(), Array.Empty<string>(), value.FilterDefinition);
}
