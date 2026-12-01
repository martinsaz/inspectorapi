using checklistWs.Services.Tenant;
using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialPermissionsAndSqlPersistenceTests
{
    [Theory]
    [InlineData(ProductosServiciosAuthorizationDefaults.VentasNuevaPermissionCode)]
    [InlineData(ProductosServiciosAuthorizationDefaults.VentasCotizacionesPermissionCode)]
    [InlineData(ProductosServiciosAuthorizationDefaults.VentasDevolucionesPermissionCode)]
    [InlineData(ProductosServiciosAuthorizationDefaults.VentasPedidosPermissionCode)]
    [InlineData(ProductosServiciosAuthorizationDefaults.VentasConfiguracionPermissionCode)]
    public void Commercial_permissions_require_their_own_stored_node(string code)
    {
        const string unrelated = "[{\"Opcion\":\"06000000\",\"Permisos\":{\"Acceso\":1,\"Escritura\":0},\"Hijos\":[]}]";
        ProductosServiciosAuthorizationDecision decision = ProductosServiciosAuthorizationService.EvaluateStoredPermission(unrelated, code);
        Assert.False(decision.HasAccess);
        Assert.False(decision.CanWrite);
        Assert.Equal("PERMISSION_NOT_FOUND", decision.ReasonCode);
    }

    [Fact]
    public void Commercial_parent_is_access_only_and_children_are_explicit()
    {
        const string json = "[{\"Opcion\":\"06000000\",\"Permisos\":{\"Acceso\":1,\"Escritura\":1},\"Hijos\":[{\"Opcion\":\"06001000\",\"Permisos\":{\"Acceso\":1,\"Escritura\":1},\"Hijos\":[]}]}]";
        ProductosServiciosAuthorizationDecision parent = ProductosServiciosAuthorizationService.EvaluateStoredPermission(json, ProductosServiciosAuthorizationDefaults.VentasPermissionCode);
        ProductosServiciosAuthorizationDecision child = ProductosServiciosAuthorizationService.EvaluateStoredPermission(json, ProductosServiciosAuthorizationDefaults.VentasNuevaPermissionCode);
        Assert.True(parent.HasAccess);
        Assert.False(parent.CanWrite);
        Assert.True(child.CanWrite);
    }

    [Fact]
    public void Sql_persistence_is_parameterized_tenant_scoped_and_uses_inventory_v1()
    {
        string root = FindSolutionRoot();
        string source = File.ReadAllText(Path.Combine(root,"checklistWs","Services","Comercial","SqlComercialPersistence.cs"));
        Assert.Contains("IsolationLevel.Serializable", source);
        Assert.Contains("IInventarioScopeLedgerService", source);
        Assert.Contains("@IdEmpresa", source);
        Assert.Contains("WHERE idEmpresa=@", source);
        Assert.DoesNotContain("InventarioTipoMovimiento.Reserva", source);
        Assert.DoesNotContain("AddWithValue", source);
    }

    [Fact]
    public void Roles_ui_defines_all_commercial_nodes_default_off()
    {
        string root = FindSolutionRoot();
        string controller = File.ReadAllText(Path.GetFullPath(Path.Combine(root,"..","inspector","checklist","Controllers","RolesPermisos","RolesPermisosController.cs")));
        string home = File.ReadAllText(Path.GetFullPath(Path.Combine(root,"..","inspector","checklist","Controllers","HomeController.cs")));
        string view = File.ReadAllText(Path.GetFullPath(Path.Combine(root,"..","inspector","checklist","Views","RolesPermisos","RolesPermisos.cshtml")));
        foreach(string code in new[]{"06000000","06001000","06002000","06003000","06004000","06005000"}) Assert.Contains(code,controller);
        foreach(string id in new[]{"sw06001000A","sw06002000A","sw06003000A","sw06004000A","sw06005000A"}) Assert.Contains(id,view);
        Assert.Contains("Opcion = VentasPermissionCode,\n                Permisos = new Permisos { Acceso = 0, Escritura = 0 }",controller);
        Assert.Contains("BuildVentasMenu(opciones)",home);
        foreach(string code in new[]{"06001000","06002000","06003000","06004000"}) Assert.Contains($"x.Opcion == \"{code}\" && x.Permisos.Acceso == 1",home);
        foreach(string route in new[]{"/Ventas/Nueva","/Cotizaciones/Reporte","/Ventas/Devoluciones","/Ventas/Pedidos"}) Assert.Contains(route,home);
        Assert.DoesNotContain("/Ventas/Cotizaciones",home);
        Assert.Contains("VentasConfiguracionPermissionCode, Permisos = new Permisos { Acceso = 0, Escritura = 0 }",controller);
    }

    private static string FindSolutionRoot()
    {
        DirectoryInfo? current=new(AppContext.BaseDirectory);
        while(current!=null&&!File.Exists(Path.Combine(current.FullName,"checklistWs.sln")))current=current.Parent;
        return current?.FullName??throw new InvalidOperationException("SOLUTION_ROOT_NOT_FOUND");
    }
}
