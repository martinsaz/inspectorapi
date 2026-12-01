using checklistWs.Models.Comercial;
using checklistWs.Services.Comercial;
using checklistWs.Services.Tenant;
using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialReturnPolicyTests
{
    [Fact]
    public async Task Missing_branch_policy_fails_closed_without_global_or_day_fallback()
    {
        IComercialReturnPolicyProvider provider=new UnconfiguredComercialReturnPolicyProvider();
        TenantDatabaseDescriptor tenant=new(){IdEmpresa=Guid.NewGuid(),EmpresaKey="163",ConnectionString="unused"};
        ComercialDomainException error=await Assert.ThrowsAsync<ComercialDomainException>(()=>provider.GetDaysAsync(tenant,Guid.NewGuid()));
        Assert.Equal("POLITICA_DEVOLUCION_SUCURSAL_NO_RECUPERADA",error.Code);
    }

    [Fact]
    public void ProductionProvider_UsesExplicitTenantBranchValueWithoutFallback()
    {
        string root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../checklistWs"));
        string provider=File.ReadAllText(Path.Combine(root,"Services/Comercial/ComercialReturnPolicyProvider.cs"));
        string program=File.ReadAllText(Path.Combine(root,"Program.cs"));

        Assert.Contains("WHERE idEmpresa=@E AND idSucursal=@S",provider);
        Assert.Contains("POLITICA_DEVOLUCION_SUCURSAL_NO_CONFIGURADA",provider);
        Assert.DoesNotContain("return 30",provider,StringComparison.OrdinalIgnoreCase);
        Assert.Contains("SqlComercialReturnPolicyProvider",program);
        Assert.DoesNotContain("AddScoped<checklistWs.Services.Comercial.IComercialReturnPolicyProvider, checklistWs.Services.Comercial.UnconfiguredComercialReturnPolicyProvider>",program);
    }

    [Fact]
    public void BranchPolicy_HasAuthorizedUiApiAndSerializablePersistenceWithoutInventedValue()
    {
        string root=Path.GetFullPath(Path.Combine(AppContext.BaseDirectory,"../../../../checklistWs"));
        string service=File.ReadAllText(Path.Combine(root,"Services/Comercial/ComercialConfigurationService.cs"));
        string api=File.ReadAllText(Path.Combine(root,"Controllers/Ventas/ComercialController.cs"));
        string mvcRoot=Path.GetFullPath(Path.Combine(root,"../../inspector/checklist"));
        string mvc=File.ReadAllText(Path.Combine(mvcRoot,"Controllers/Ventas/VentasController.cs"));
        string view=File.ReadAllText(Path.Combine(mvcRoot,"Views/Ajustes/AjustesPvPorTienda.cshtml"));
        string script=File.ReadAllText(Path.Combine(mvcRoot,"wwwroot/js/Ajustes/comercial-config.js"));

        Assert.Contains("BeginTransaction(IsolationLevel.Serializable)",service);
        Assert.Contains("idEmpresa=@Empresa AND idSucursal=@Sucursal",service);
        Assert.Contains("diasParaDevolver<0",service);
        Assert.DoesNotContain("=30",service,StringComparison.OrdinalIgnoreCase);
        Assert.Contains("ExecuteAsync(\"configuracion\",true",api);
        Assert.Contains("ConfigurarPoliticaDevolucion",mvc);
        Assert.Contains("id=\"pv-rows\"",view);
        Assert.Contains("/Ventas/ConfigurarPoliticaDevolucion",script);
    }
}
