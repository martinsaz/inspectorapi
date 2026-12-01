using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialMvcRouteSourceTests
{
    [Fact]
    public void VentasRoutes_ExposeAuthorizedPedido_AndReuseFrozenCotizaciones()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string controller = File.ReadAllText(Path.Combine(mvcRoot, "Controllers/Ventas/VentasController.cs"));

        Assert.Contains("[HttpGet(\"Cotizaciones\")]", controller);
        Assert.Contains("RedirectToAction(\"Reporte\", \"Cotizaciones\")", controller);
        Assert.Contains("[HttpGet(\"Pedidos\")]", controller);
        Assert.Contains("HasPermission(PedidosPermission, false)", controller);
        Assert.Contains("HasPermission(CotizacionesPermission, false)", controller);
    }

    [Fact]
    public void VentasMvcUsesOfficialLockedSuperAdminPermissionsIncludingCommercialConfiguration()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string controller = File.ReadAllText(Path.Combine(mvcRoot, "Controllers/Ventas/VentasController.cs"));
        string builder = File.ReadAllText(Path.Combine(mvcRoot, "Clases/ProveeduriaMenuBuilder.cs"));

        Assert.Contains("IsSuperAdminSession()", controller);
        Assert.Contains("ProveeduriaMenuBuilder.HasOfficialSuperAdminPermission(code, requireWrite)", controller);
        foreach (string code in new[] { "06001000", "06002000", "06003000", "06004000", "06005000" })
        {
            Assert.Contains(code, builder);
        }
        Assert.Contains("VentasConfiguracionPermissionCode", builder);
    }

    [Fact]
    public void DefaultCookieAccessDeniedRouteExistsAndReturnsHttp403()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string controller = File.ReadAllText(Path.Combine(mvcRoot, "Controllers/AccountController.cs"));

        Assert.Contains("[Route(\"Account\")]", controller);
        Assert.Contains("[HttpGet(\"AccessDenied\")]", controller);
        Assert.Contains("StatusCodes.Status403Forbidden", controller);
        Assert.DoesNotContain("RedirectToAction", controller);
        Assert.DoesNotContain("Login", controller);
    }

    [Fact]
    public void WriteRoutesProxyToGuardedApiInsteadOfReturningFakeSuccess()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string controller = File.ReadAllText(Path.Combine(mvcRoot, "Controllers/Ventas/VentasController.cs"));

        Assert.Contains("[HttpPost(\"RegistrarVenta\")]", controller);
        Assert.Contains("[HttpPost(\"RegistrarPedido\")]", controller);
        Assert.Contains("[HttpPost(\"RegistrarDevolucion\")]", controller);
        Assert.Contains("AddSignedTenantHeaders", controller);
        Assert.Contains("api/Comercial", controller);
        Assert.DoesNotContain("return Ok(\"", controller);
    }

    [Fact]
    public void ReadRoutesAndUiUseGuardedPagedOrdersAndSales()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string controller = File.ReadAllText(Path.Combine(mvcRoot, "Controllers/Ventas/VentasController.cs"));
        string javascript = File.ReadAllText(Path.Combine(mvcRoot, "wwwroot/js/Ventas/comercial.js"));
        string api = File.ReadAllText(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../checklistWs/Controllers/Ventas/ComercialController.cs")));

        foreach(string route in new[]{"ConsultarPedidos","ConsultarPedido","PedidosParaVenta","PedidoParaVenta","BuscarVentas","ConsultarVenta"}) Assert.Contains(route,controller);
        Assert.Contains("GetOrdersAsync",api);
        Assert.Contains("FindSalesAsync",api);
        Assert.Contains("/Ventas/Runtime/",javascript);
        Assert.Contains("/Ventas/ConsultarPedidos",javascript);
        Assert.Contains("/Ventas/PedidosParaVenta",javascript);
        Assert.Contains("/Ventas/PedidoParaVenta/",javascript);
        Assert.Contains("/Ventas/BuscarVentas",javascript);
        Assert.Contains("/Ventas/ConsultarVenta/",javascript);
        Assert.Contains("Catalogo/{flow}/{kind}",controller);
        Assert.Contains("/Ventas/Catalogo/nueva/clientes",javascript);
        Assert.Contains("/Ventas/Catalogo/nueva/sucursales",javascript);
        Assert.Contains("/Ventas/Catalogo/nueva/identidades",javascript);
        Assert.Contains("comercial-ver-pedido",javascript);
        Assert.Contains("devolucion-motivo",javascript);
    }

    [Fact]
    public void MutableCommercialScreens_BuildAuthoritativeRequests_AndNeverSimulateSuccess()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string javascript = File.ReadAllText(Path.Combine(mvcRoot, "wwwroot/js/Ventas/comercial.js"));
        string sale = File.ReadAllText(Path.Combine(mvcRoot, "Views/Ventas/Nueva.cshtml"));
        string orders = File.ReadAllText(Path.Combine(mvcRoot, "Views/Ventas/Pedidos.cshtml"));
        string returns = File.ReadAllText(Path.Combine(mvcRoot, "Views/Ventas/Devoluciones.cshtml"));

        Assert.Contains("/Ventas/RegistrarVenta", javascript);
        Assert.Contains("/Ventas/RegistrarPedido", javascript);
        Assert.Contains("/Ventas/RegistrarDevolucion", javascript);
        Assert.Contains("/Ventas/CancelarPedido/", javascript);
        Assert.Contains("operationKey(", javascript);
        Assert.Contains("idProductoServicio", javascript);
        Assert.Contains("idVariante", javascript);
        Assert.Contains("idPresentacionVenta", javascript);
        Assert.Contains("listaPrecioNivel", javascript);
        Assert.Contains("devolucion-linea:checked", javascript);
        Assert.DoesNotContain("Promise.resolve({ success: true", javascript);

        Assert.Contains("id=\"venta-cobrar\"", sale);
        Assert.Contains("id=\"venta-forma-pago\"", sale);
        Assert.Contains("id=\"venta-origen\"", sale);
        Assert.Contains("id=\"venta-pedido-resultados\"", sale);
        Assert.Contains("id=\"venta-cliente-busqueda\"", sale);
        Assert.Contains("id=\"venta-identidad-busqueda\"", sale);
        Assert.Contains("id=\"modalVentaResumen\"", sale);
        Assert.Contains("id=\"venta-finalizar\"", sale);
        Assert.Contains("data-can-configure", sale);
        Assert.Contains("id=\"personal-comercial-titulo\"", sale);
        Assert.Contains("/Ventas/PersonalComercial", javascript);
        Assert.Contains("/Ventas/ConfigurarVendedor", javascript);
        Assert.Contains("/Ventas/RegistrarAsistencia", javascript);
        Assert.Contains("loadSaleClients", javascript);
        Assert.Contains("loadSaleIdentities", javascript);
        Assert.Contains("openSaleSummary", javascript);
        Assert.Contains("id=\"pedido-guardar\"", orders);
        Assert.Contains("id=\"pedido-partidas\"", orders);
        Assert.Contains("id=\"devolucion-confirmar\"", returns);
        Assert.Contains("id=\"devolucion-vendedor\"", returns);
    }

    [Fact]
    public void CommercialUi_FailsClosedForMissingOperationalInputsAndInvalidOrderCancellation()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string javascript = File.ReadAllText(Path.Combine(mvcRoot, "wwwroot/js/Ventas/comercial.js"));

        Assert.Contains("!saleLines.length||!document.getElementById(\"venta-caja\").value", javascript);
        Assert.Contains("dataset.requiresReference===\"true\"&&!paymentReference", javascript);
        Assert.Contains("!core.idCaja || (!quoteOrder&&!core.lineas.length)", javascript);
        Assert.Contains("No hay motivos de devolución activos configurados", javascript);
        Assert.Contains("[1, 2].includes(Number(x.estado))", javascript);
        Assert.Contains("select.disabled = true", javascript);
    }

    [Fact]
    public void CompanyRegistration_InitializesCommercialSchemaWithoutChangingLoginIdentity()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string controller = File.ReadAllText(Path.Combine(mvcRoot, "Controllers/LoginController.cs"));
        string model = File.ReadAllText(Path.Combine(mvcRoot, "Models/Firebase/Conexion.cs"));

        Assert.Contains("CHECKAPP_COMPANY_REGISTRATION", controller);
        Assert.Contains("api/internal/company-schema/comercial/initialize", controller);
        Assert.Contains("EnsureCommercialCompanySchemaAsync(idEmpresa, numeroEmpresa)", controller);
        Assert.Contains("bool bootstrapCompleto = organizationalBootstrapComplete && schemaReady", controller);
        Assert.Contains("ComercialSchemaCompleto", model);
        Assert.DoesNotContain("ConnectionString =", controller);
    }

    [Fact]
    public void Canonical_quotes_enforce_06002000_on_mvc_and_api_and_alias_only_redirects()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string mvc = File.ReadAllText(Path.Combine(mvcRoot, "Controllers/Cotizaciones/CotizacionesController.cs"));
        string alias = File.ReadAllText(Path.Combine(mvcRoot, "Controllers/Ventas/VentasController.cs"));
        string api = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "../../../../checklistWs/Controllers/Cotizaciones/CotizacionesController.cs"));
        Assert.Contains("CotizacionesPermission = \"06002000\"", mvc);
        Assert.Contains("OnActionExecutionAsync", mvc);
        Assert.Contains("HasPermission(CotizacionesPermission, write)", mvc);
        Assert.Contains("VentasCotizacionesPermissionCode", api);
        Assert.Contains("[NonAction]", api);
        Assert.Contains("OnActionExecutionAsync", api);
        Assert.Contains("COTIZACIONES_FORBIDDEN", api);
        Assert.Contains("RedirectToAction(\"Reporte\", \"Cotizaciones\")", alias);
        Assert.DoesNotContain("return View();", alias[alias.IndexOf("IActionResult Cotizaciones",StringComparison.Ordinal)..alias.IndexOf("[HttpGet(\"Pedidos\")]",StringComparison.Ordinal)]);
    }

    [Fact]
    public void Commercial_configuration_uses_official_dynamic_grids_and_cash_abc_inside_branch_settings()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string script = File.ReadAllText(Path.Combine(mvcRoot, "wwwroot/js/Ajustes/comercial-config.js"));
        string controller = File.ReadAllText(Path.Combine(mvcRoot, "Controllers/Ventas/VentasController.cs"));
        Assert.Contains("ui.createDynamicGrid", script);
        Assert.Contains("commercial-pv-grid", script);
        Assert.Contains("commercial-payment-grid", script);
        Assert.Contains("commercial-cash-grid", script);
        Assert.Contains("ConfiguracionCajas", controller);
        Assert.Contains("GuardarCaja", controller);
        Assert.Contains("/Ventas/GuardarCaja", script);
        Assert.Contains("id=\"cash-form\"", File.ReadAllText(Path.Combine(mvcRoot, "Views/Ajustes/AjustesPvPorTienda.cshtml")));
        Assert.Contains("ConfiguracionMotivosDevolucion", controller);
        Assert.Contains("GuardarMotivoDevolucion", controller);
        Assert.Contains("/Ventas/GuardarMotivoDevolucion", script);
        Assert.Contains("id=\"reason-form\"", File.ReadAllText(Path.Combine(mvcRoot, "Views/Ajustes/AjustesPvPorTienda.cshtml")));
        Assert.Contains("~/js/checkapp-ui.js", File.ReadAllText(Path.Combine(mvcRoot, "Views/Ajustes/AjustesPvPorTienda.cshtml")));
        Assert.Contains("~/js/checkapp-ui.js", File.ReadAllText(Path.Combine(mvcRoot, "Views/Ajustes/FormasPago.cshtml")));
    }

    [Fact]
    public void MenuTenantContext_ComesOnlyFromAuthenticatedServerSessionOrClaims()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string controller = File.ReadAllText(Path.Combine(mvcRoot, "Controllers/HomeController.cs"));
        string javascript = File.ReadAllText(Path.Combine(mvcRoot, "wwwroot/js/Utilerias.js"));

        Assert.Contains("Task<IActionResult> BuildMenu()", controller);
        Assert.Contains("string idEmpresa = ResolveIdEmpresa();", controller);
        Assert.Contains("string cadena = ResolveCadena();", controller);
        Assert.Contains("string numeroEmpresa = ResolveEmpresa();", controller);
        Assert.Contains("string emailUsuario = ResolveCorreo();", controller);
        Assert.Contains("User.FindFirstValue(ClaimTypes.SerialNumber)", controller);
        Assert.DoesNotContain("BuildMenu(string idEmpresa", controller);
        Assert.DoesNotContain("idEmpresa: sessionStorage.getItem('idEmpresa')", javascript);
        Assert.DoesNotContain("cadena: sessionStorage.getItem('cadenaBase64')", javascript);
    }

    [Fact]
    public void Quote_to_order_and_order_to_sale_ui_keep_server_authority_and_explicit_states()
    {
        string mvcRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../inspector/checklist"));
        string javascript = File.ReadAllText(Path.Combine(mvcRoot, "wwwroot/js/Ventas/comercial.js"));
        string api = File.ReadAllText(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../checklistWs/Controllers/Ventas/ComercialController.cs")));

        Assert.Contains("new URLSearchParams(globalThis.location.search).get(\"idCotizacion\")", javascript);
        Assert.Contains("/Ventas/CotizacionParaPedido/", javascript);
        Assert.Contains("idCotizacion: quoteOrder?.id || null", javascript);
        Assert.Contains("lineas: quoteOrder?[]:orderLines.map(identityRequest)", javascript);
        Assert.Contains("ResolveAuthorizedQuoteAsync(request.IdCotizacion.Value", api);
        Assert.Contains("lines=quote.Lineas", api);

        Assert.Contains("/Ventas/PedidosParaVenta", javascript);
        Assert.Contains("/Ventas/PedidoParaVenta/", javascript);
        Assert.Contains("Partidas completas del pedido agregadas.", javascript);
        Assert.Contains("Buscando pedidos...", javascript);
        Assert.Contains("No hay pedidos surtibles.", javascript);
        Assert.Contains("Cargando pedidos...", javascript);
        Assert.Contains("No hay pedidos que coincidan con la búsqueda.", javascript);
        Assert.Contains("Cargando detalle...", javascript);
        Assert.Contains("alert alert-danger", javascript);
    }
}
