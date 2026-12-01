using checklistWs.Services.Comercial;
using checklistWs.Services.Tenant;
using Microsoft.AspNetCore.Mvc;

namespace checklistWs.Controllers.Ventas;

[ApiController]
[ApiExplorerSettings(IgnoreApi = true)]
[Route("api/internal/company-schema/comercial")]
public sealed class ComercialCompanySchemaController : ControllerBase
{
    internal const string RegistrationActor = "CHECKAPP_COMPANY_REGISTRATION";
    private readonly IConfiguration _configuration;
    private readonly ITenantDatabaseResolver _tenantResolver;
    private readonly IComercialCompanySchemaInitializer _initializer;

    public ComercialCompanySchemaController(
        IConfiguration configuration,
        ITenantDatabaseResolver tenantResolver,
        IComercialCompanySchemaInitializer initializer)
    {
        _configuration = configuration;
        _tenantResolver = tenantResolver;
        _initializer = initializer;
    }

    [HttpPost("initialize")]
    public async Task<IActionResult> Initialize()
    {
        if (!ProductosServiciosIdentityValidation.TryValidate(
                User, Request.Headers, _configuration["fireBdata:fireClave"] ?? string.Empty,
                DateTimeOffset.UtcNow, out TenantDatabaseContext context, out string actor) ||
            !string.Equals(actor, RegistrationActor, StringComparison.Ordinal))
            return Unauthorized(new { code = "COMPANY_SCHEMA_CONTEXT_INVALID" });

        TenantDatabaseDescriptor descriptor;
        try
        {
            descriptor = await _tenantResolver.ResolveAsync(context, HttpContext.RequestAborted);
        }
        catch (TenantDatabaseResolutionException ex)
        {
            return StatusCode(503, new { code = ex.Code.ToString() });
        }

        ComercialCompanySchemaInitializationResult result = await _initializer.InitializeAsync(
            descriptor, HttpContext.RequestAborted);
        return result.IsReady ? Ok(result) : StatusCode(503, result);
    }
}
