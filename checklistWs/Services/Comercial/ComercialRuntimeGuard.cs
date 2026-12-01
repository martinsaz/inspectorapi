using checklistWs.Models.Comercial;

namespace checklistWs.Services.Comercial;

public enum ComercialRuntimeCapability
{
    ReadCatalogs,
    ReadOrders,
    ReadSales,
    CreateOrder,
    ChargeSale,
    CreateReturn,
    CancelOrder
}

public sealed record ComercialRuntimeReadiness(
    bool ScopeRegistered,
    bool GateRegistered,
    bool PhysicalSchemaCertified,
    string AccessPermissionCode,
    string WritePermissionCode);

public sealed record ComercialRuntimeDecision(
    bool IsAllowed,
    string Code,
    ComercialRuntimeCapability Capability);

public interface IComercialRuntimeGuard
{
    ComercialRuntimeDecision Evaluate(ComercialRuntimeCapability capability);
    void Demand(ComercialRuntimeCapability capability);
}

/// <summary>
/// Guard explícito para los futuros endpoints comerciales. No consulta ni inventa
/// permisos: sólo permite operar cuando scope, gate, schema y códigos oficiales
/// fueron suministrados por la composición autorizada.
/// </summary>
public sealed class ComercialRuntimeGuard : IComercialRuntimeGuard
{
    private readonly ComercialRuntimeReadiness _readiness;

    public ComercialRuntimeGuard(ComercialRuntimeReadiness readiness)
        => _readiness = readiness ?? throw new ArgumentNullException(nameof(readiness));

    public ComercialRuntimeDecision Evaluate(ComercialRuntimeCapability capability)
    {
        if (!_readiness.ScopeRegistered)
            return Block(capability, "COMERCIAL_SCOPE_NOT_REGISTERED");
        if (!_readiness.GateRegistered)
            return Block(capability, "COMERCIAL_GATE_NOT_REGISTERED");
        if (!_readiness.PhysicalSchemaCertified)
            return Block(capability, "COMERCIAL_SCHEMA_NOT_CERTIFIED");
        if (string.IsNullOrWhiteSpace(_readiness.AccessPermissionCode))
            return Block(capability, "COMERCIAL_ACCESS_PERMISSION_NOT_CONFIGURED");
        if (RequiresWrite(capability) && string.IsNullOrWhiteSpace(_readiness.WritePermissionCode))
            return Block(capability, "COMERCIAL_WRITE_PERMISSION_NOT_CONFIGURED");

        return new ComercialRuntimeDecision(true, "OK", capability);
    }

    public void Demand(ComercialRuntimeCapability capability)
    {
        ComercialRuntimeDecision decision = Evaluate(capability);
        if (!decision.IsAllowed)
            throw new ComercialDomainException(decision.Code);
    }

    private static bool RequiresWrite(ComercialRuntimeCapability capability)
        => capability is ComercialRuntimeCapability.CreateOrder
            or ComercialRuntimeCapability.ChargeSale
            or ComercialRuntimeCapability.CreateReturn
            or ComercialRuntimeCapability.CancelOrder;

    private static ComercialRuntimeDecision Block(ComercialRuntimeCapability capability, string code)
        => new(false, code, capability);
}
