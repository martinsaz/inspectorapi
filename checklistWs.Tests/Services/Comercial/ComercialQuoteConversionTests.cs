using checklistWs.Models.Comercial;
using checklistWs.Services.Comercial;
using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialQuoteConversionTests
{
    private static readonly Guid Tenant=Guid.NewGuid();
    private static readonly Guid Client=Guid.NewGuid();
    private static readonly Guid Branch=Guid.NewGuid();

    [Fact]
    public void Only_authorized_quote_is_convertible()
    {
        ComercialDomainException error=Assert.Throws<ComercialDomainException>(()=>Validate(1));
        Assert.Equal("COTIZACION_NO_AUTORIZADA",error.Code);
        Validate(3);
    }

    [Fact]
    public void Tenant_client_and_branch_are_server_authoritative()
    {
        AssertCode("COTIZACION_TENANT_MISMATCH",new(Guid.NewGuid(),3,Client,Branch),Tenant,Client,Branch,0);
        AssertCode("COTIZACION_CLIENTE_MISMATCH",new(Tenant,3,Guid.NewGuid(),Branch),Tenant,Client,Branch,0);
        AssertCode("COTIZACION_SUCURSAL_MISMATCH",new(Tenant,3,Client,Guid.NewGuid()),Tenant,Client,Branch,0);
        AssertCode("COTIZACION_SUCURSAL_MISMATCH",new(Tenant,3,Client,null),Tenant,Client,Branch,0);
    }

    [Fact]
    public void Client_cannot_spoof_quote_lines_or_snapshots()
        => AssertCode("COTIZACION_PARTIDAS_CLIENTE_NO_PERMITIDAS",new(Tenant,3,Client,Branch),Tenant,Client,Branch,1);

    [Fact]
    public void Sql_loads_quote_and_official_lines_with_tenant_scope_without_lp08_recalculation()
    {
        string source=File.ReadAllText(Path.Combine(Root(),"checklistWs","Services","Comercial","ComercialAuthoritativeResolver.cs"));
        Assert.Contains("FROM dbo.Cotizaciones WHERE idEmpresa=@E AND id=@Id",source);
        Assert.Contains("FROM dbo.CotizacionesPartidas p",source);
        Assert.Contains("p.idEmpresa=@E AND p.idCotizacion=@Id",source);
        Assert.Contains("r.GetDecimal(6)",source); // PrecioUnitario histórico, incluido override autorizado.
        Assert.DoesNotContain("_lp08.ResolverAsync(_tenant.IdEmpresa,line.ListaPrecioNivel,identity,ct);\n        return new(header.Estado",source);
    }

    private static void Validate(byte state)=>ComercialAuthoritativeResolver.ValidateQuoteConversion(new(Tenant,state,Client,Branch),Tenant,Client,Branch,0);
    private static void AssertCode(string code,ComercialCotizacionConversionHeader header,Guid tenant,Guid client,Guid branch,int lines)
    {
        ComercialDomainException error=Assert.Throws<ComercialDomainException>(()=>ComercialAuthoritativeResolver.ValidateQuoteConversion(header,tenant,client,branch,lines));
        Assert.Equal(code,error.Code);
    }
    private static string Root(){DirectoryInfo? current=new(AppContext.BaseDirectory);while(current!=null&&!File.Exists(Path.Combine(current.FullName,"checklistWs.sln")))current=current.Parent;return current?.FullName??throw new InvalidOperationException();}
}
