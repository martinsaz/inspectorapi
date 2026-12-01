using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialCatalogSourceTests
{
    private static string ApiRoot => Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../checklistWs"));

    [Fact]
    public void Catalogs_AreTenantScopedPagedAndResolveEverySupportedLp08Identity()
    {
        string source=File.ReadAllText(Path.Combine(ApiRoot,"Services/Comercial/ComercialCatalogService.cs"));

        Assert.Contains("dbo.Clientes WHERE idEmpresa=@E",source);
        Assert.Contains("dbo.Sucursales WHERE idEmpresa=@E",source);
        Assert.Contains("dbo.ProductosServicios ps",source);
        Assert.Contains("dbo.ProductosServiciosVariantes",source);
        Assert.Contains("dbo.ProductosServiciosPresentacionesVenta",source);
        Assert.Contains("v.idEmpresa=@E",source);
        Assert.Contains("pv.idEmpresa=@E",source);
        Assert.Contains("OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY",source);
        Assert.Contains("_lp08.ResolverAsync(_tenant.IdEmpresa,level,identity",source);
        Assert.Contains("if(level<1||level>10)",source);
        Assert.Contains("id AS Id,N'' AS Codigo,Nombre AS Nombre FROM dbo.Clientes",source);
        Assert.Contains("id AS Id,N'' AS Codigo,Nombre AS Nombre FROM dbo.Sucursales",source);
        Assert.Contains("SELECT CAST(3 AS tinyint),ps.id,v.id,NULL",source);
        Assert.Contains("SELECT CAST(4 AS tinyint),ps.id,NULL,pv.id",source);
        Assert.Contains("reader.GetByte(0)",source);
        Assert.DoesNotContain("Linea",source,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Sublinea",source,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Kit",source,StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CatalogSqlShapes_PreserveNamedDerivedColumnsAndTinyintIdentityContract()
    {
        string source=File.ReadAllText(Path.Combine(ApiRoot,"Services/Comercial/ComercialCatalogService.cs"));

        Assert.DoesNotContain("SELECT id,N'',Nombre FROM dbo.Clientes",source);
        Assert.DoesNotContain("SELECT id,N'',Nombre FROM dbo.Sucursales",source);
        Assert.DoesNotContain("\n SELECT 3,ps.id,v.id,NULL",source);
        Assert.DoesNotContain("\n SELECT 4,ps.id,NULL,pv.id",source);
    }

    [Fact]
    public void SellerCatalog_UsesSingleAttendanceCapabilityProviderAndFailsClosedWhenSchemaIsAbsent()
    {
        string controller=File.ReadAllText(Path.Combine(ApiRoot,"Controllers/Ventas/ComercialController.cs"));
        string source=File.ReadAllText(Path.Combine(ApiRoot,"Services/Comercial/SqlComercialSellerEligibilitySource.cs"));
        Assert.Contains("SellerCatalogAsync(ctx,idSucursal,page,pageSize)",controller);
        Assert.Contains("GetEligibleAsync(context.IdEmpresa,branch",controller);
        Assert.Contains("SellerProvider(ctx.Descriptor).EnsureEligibleAsync",controller);
        Assert.Contains("dbo.ComercialUsuariosCapacidades",source);
        Assert.Contains("dbo.UsuariosAsistenciaMovimientos",source);
        Assert.Contains("u.idSucursal=@Sucursal",source);
        Assert.Contains("ORDER BY a.FechaHoraUtc DESC,a.id DESC",source);
        Assert.Contains("VENDEDORES_ASISTENCIA_NO_CONFIGURADA",source);
        Assert.DoesNotContain("JOIN dbo.Puestos",source,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("JOIN dbo.Roles",source,StringComparison.OrdinalIgnoreCase);
    }
}
