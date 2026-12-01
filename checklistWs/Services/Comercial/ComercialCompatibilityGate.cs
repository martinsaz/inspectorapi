using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

public interface IComercialCompatibilityGate
{
    Task<CompatibilityDecision> EvaluateAsync(TenantDatabaseDescriptor descriptor, CancellationToken cancellationToken = default);
}

/// <summary>Valida físicamente la versión Comercial vigente sin provisionar ni migrar.</summary>
public sealed class ComercialCompatibilityGate : IComercialCompatibilityGate
{
    private readonly IProductosServiciosCompatibilityGate _officialGate;
    public ComercialCompatibilityGate(IProductosServiciosCompatibilityGate officialGate) => _officialGate = officialGate;

    public async Task<CompatibilityDecision> EvaluateAsync(TenantDatabaseDescriptor descriptor, CancellationToken cancellationToken = default)
    {
        if (descriptor == null || descriptor.IdEmpresa == Guid.Empty)
            return Block(Guid.NewGuid().ToString("N"), "COMERCIAL_TENANT_CONTEXT_INVALID");
        return await _officialGate.EvaluateAsync(descriptor,DatabaseScopes.Comercial,cancellationToken);
    }

    private static CompatibilityDecision Block(string reference, string code) => new()
    {
        IsAllowed = false, Scope = DatabaseScopes.Comercial, LatestSupportedVersion = ComercialV3SchemaContractFactory.Version,
        ReasonCode = code, Retryable = true, ReferenceId = reference
    };
}
