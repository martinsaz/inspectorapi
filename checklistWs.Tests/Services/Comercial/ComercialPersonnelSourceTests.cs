using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialPersonnelSourceTests
{
    [Fact]
    public void Api_SeparatesPersonnelReadFromAdministrativeWrites()
    {
        string source=Read("checklistWs","Controllers","Ventas","ComercialController.cs");
        Assert.Contains("[HttpGet(\"personal\")]",source);
        Assert.Contains("ExecuteAsync(\"nueva\",false",source);
        Assert.Contains("[HttpPost(\"personal/capacidad-vendedor\")]",source);
        Assert.Contains("[HttpPost(\"personal/asistencia\")]",source);
        Assert.True(source.Split("ExecuteAsync(\"configuracion\",true",StringSplitOptions.None).Length>=3);
        Assert.Contains("VentasConfiguracionPermissionCode",source);
        Assert.Contains("ResolveActorAsync(ctx.UserId",source);
    }

    [Fact]
    public void PersonnelPersistence_IsSerializableTenantScopedAndAttendanceAppendOnly()
    {
        string source=Read("checklistWs","Services","Comercial","ComercialPersonnelService.cs");
        Assert.Contains("BeginTransaction(IsolationLevel.Serializable)",source);
        Assert.Contains("WHERE idEmpresa=@Empresa AND idUsuario=@Usuario",source);
        Assert.Contains("WHERE idEmpresa=@Empresa AND OperationKey=@Key",source);
        Assert.Contains("ASISTENCIA_OPERATION_KEY_CONFLICT",source);
        Assert.Contains("INSERT dbo.UsuariosAsistenciaMovimientos",source);
        Assert.DoesNotContain("UPDATE dbo.UsuariosAsistenciaMovimientos",source,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("FROM dbo.UsuariosPuestos",source,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("FROM dbo.Roles",source,StringComparison.OrdinalIgnoreCase);
        Assert.Contains("America/Mexico_City",source);
    }

    [Fact]
    public void Mvc_EmbedsGuardedPersonnelAdministrationInSaleConfigurationPanel()
    {
        string controller=ReadMvc("Controllers","Ventas","VentasController.cs");
        string view=ReadMvc("Views","Ventas","Nueva.cshtml");
        string script=ReadMvc("wwwroot","js","Ventas","comercial.js");
        Assert.Contains("PersonalComercial",controller);
        Assert.Contains("ConfigurarVendedor",controller);
        Assert.Contains("RegistrarAsistencia",controller);
        Assert.Contains("id=\"personal-comercial-lista\"",view);
        Assert.Contains("/Ventas/PersonalComercial?idSucursal=",script);
        Assert.Contains("/Ventas/ConfigurarVendedor",script);
        Assert.Contains("/Ventas/RegistrarAsistencia",script);
        Assert.Contains("data-can-configure",view);
        Assert.Contains("canConfigure",script);
        Assert.DoesNotContain("idEmpresa:",script,StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CommercialGate_DelegatesToOfficialVersionHashAndDriftGate()
    {
        string gate=Read("checklistWs","Services","Comercial","ComercialCompatibilityGate.cs");
        string controller=Read("checklistWs","Controllers","Ventas","ComercialController.cs");
        Assert.Contains("IProductosServiciosCompatibilityGate",gate);
        Assert.Contains("DatabaseScopes.Comercial",gate);
        Assert.Contains("DatabaseScopes.Asistencia",File.ReadAllText(Path.Combine(FindRoot(),"checklistWs","Services","Tenant","ProductosServiciosCompatibilityGate.cs")));
        Assert.DoesNotContain("_validator.ValidateAsync",gate,StringComparison.Ordinal);
        Assert.Contains("DatabaseScopes.Asistencia",controller);
        Assert.Contains("_officialSchemaGate.EvaluateAsync",controller);
    }

    private static string Read(params string[] parts)=>File.ReadAllText(Path.Combine(FindRoot(),Path.Combine(parts)));
    private static string ReadMvc(params string[] parts)=>File.ReadAllText(Path.Combine(FindRoot(),"..","inspector","checklist",Path.Combine(parts)));
    private static string FindRoot(){DirectoryInfo? d=new(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"checklistWs")))d=d.Parent;return d?.FullName??throw new DirectoryNotFoundException();}
}
