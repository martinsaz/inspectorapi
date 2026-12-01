using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

public sealed record ComercialCompanySchemaInitializationResult(
    bool IsReady,
    string ReasonCode,
    string SanitizedIdentity,
    bool SchemaChanged,
    IReadOnlyList<string> Evidence);

public interface IComercialCompanySchemaInitializer
{
    Task<ComercialCompanySchemaInitializationResult> InitializeAsync(
        TenantDatabaseDescriptor descriptor,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Ciclo oficial e idempotente para preparar Comercial y Asistencia en una base
/// tenant ya registrada. Nunca resuelve conexiones desde el request, no crea
/// datos de negocio y no intenta reparar estados parciales/desconocidos.
/// </summary>
public sealed class ComercialCompanySchemaInitializer : IComercialCompanySchemaInitializer
{
    private readonly IDatabaseIdentityResolver _identityResolver;
    private readonly IProductosServiciosCompatibilityGate _gate;
    private readonly IProductosServiciosSchemaBootstrapper _bootstrapper;
    private readonly ISchemaMigrationRunner _migrationRunner;
    private readonly IComercialAuthorizedPreflight _preflight;
    private readonly ILogger<ComercialCompanySchemaInitializer> _logger;

    public ComercialCompanySchemaInitializer(
        IDatabaseIdentityResolver identityResolver,
        IProductosServiciosCompatibilityGate gate,
        IProductosServiciosSchemaBootstrapper bootstrapper,
        ISchemaMigrationRunner migrationRunner,
        IComercialAuthorizedPreflight preflight,
        ILogger<ComercialCompanySchemaInitializer> logger)
    {
        _identityResolver = identityResolver;
        _gate = gate;
        _bootstrapper = bootstrapper;
        _migrationRunner = migrationRunner;
        _preflight = preflight;
        _logger = logger;
    }

    public async Task<ComercialCompanySchemaInitializationResult> InitializeAsync(
        TenantDatabaseDescriptor descriptor,
        CancellationToken cancellationToken = default)
    {
        if (descriptor == null || descriptor.IdEmpresa == Guid.Empty ||
            string.IsNullOrWhiteSpace(descriptor.EmpresaKey) ||
            string.IsNullOrWhiteSpace(descriptor.ConnectionString))
            return Block("COMPANY_SCHEMA_CONTEXT_INVALID", string.Empty);

        string identityText = string.Empty;
        bool changed = false;
        List<string> evidence = new();
        try
        {
            DatabaseIdentity identity = await _identityResolver.ResolveAsync(descriptor, cancellationToken);
            identityText = identity.ToSanitizedString();

            CompatibilityDecision commercial = await _gate.EvaluateAsync(descriptor, DatabaseScopes.Comercial, cancellationToken);
            if (!commercial.IsAllowed)
            {
                ComercialAuthorizedPreflightResult preflight = await _preflight.EvaluateAsync(descriptor, cancellationToken);
                evidence.AddRange(preflight.Evidence);
                if (!preflight.IdentityVerified || !preflight.BootstrapPrerequisitesReady)
                    return Block(preflight.ReasonCode, identityText, changed, evidence, preflight.Discrepancies);

                SchemaProvisionResult provision = await _bootstrapper.ProvisionScopeAsync(
                    descriptor, identity, DatabaseScopes.Comercial, cancellationToken);
                changed |= provision.Status == SchemaProvisionResultStatus.Provisioned;
                if (!CanContinueCommercial(provision))
                    return Block(provision.ReasonCode, identityText, changed, evidence, provision.Warnings.Concat(provision.Discrepancies));

                SchemaMigrationExecutionResult migration = await _migrationRunner.MigrateToLatestAsync(
                    descriptor, identity, DatabaseScopes.Comercial, cancellationToken);
                changed |= migration.Status == SchemaMigrationExecutionStatus.Migrated;
                if (!MigrationReady(migration))
                    return Block(migration.ReasonCode, identityText, changed, evidence, migration.Discrepancies);

                commercial = await _gate.EvaluateAsync(descriptor, DatabaseScopes.Comercial, cancellationToken);
                if (!commercial.IsAllowed)
                    return Block("COMMERCIAL_GATE_NOT_COMPATIBLE", identityText, changed, evidence);
            }
            evidence.Add("commercial=compatible");

            CompatibilityDecision attendance = await _gate.EvaluateAsync(descriptor, DatabaseScopes.Asistencia, cancellationToken);
            if (!attendance.IsAllowed)
            {
                SchemaProvisionResult provision = await _bootstrapper.ProvisionScopeAsync(
                    descriptor, identity, DatabaseScopes.Asistencia, cancellationToken);
                changed |= provision.Status == SchemaProvisionResultStatus.Provisioned;
                if (provision.Status != SchemaProvisionResultStatus.Provisioned &&
                    !string.Equals(provision.ReasonCode, "ALREADY_PROVISIONED", StringComparison.OrdinalIgnoreCase))
                    return Block(provision.ReasonCode, identityText, changed, evidence, provision.Warnings.Concat(provision.Discrepancies));

                attendance = await _gate.EvaluateAsync(descriptor, DatabaseScopes.Asistencia, cancellationToken);
                if (!attendance.IsAllowed)
                    return Block("ATTENDANCE_GATE_NOT_COMPATIBLE", identityText, changed, evidence);
            }
            evidence.Add("attendance=compatible");

            string reference = Guid.NewGuid().ToString("N");
            _logger.LogInformation(
                "Company commercial schema initialized. ReferenceId={ReferenceId} Identity={IdentityHash} IdEmpresa={IdEmpresa} Changed={Changed}",
                reference, Hash(identityText), descriptor.IdEmpresa, changed);
            evidence.Add($"referenceId={reference}");
            return new(true, changed ? "COMPANY_SCHEMA_INITIALIZED" : "COMPANY_SCHEMA_ALREADY_READY", identityText, changed, evidence);
        }
        catch (OperationCanceledException)
        {
            return Block("COMPANY_SCHEMA_CANCELLED", identityText, changed, evidence);
        }
        catch (Exception ex)
        {
            string reference = Guid.NewGuid().ToString("N");
            _logger.LogError(ex,
                "Company commercial schema failed. ReferenceId={ReferenceId} Identity={IdentityHash} IdEmpresa={IdEmpresa}",
                reference, Hash(identityText), descriptor.IdEmpresa);
            evidence.Add($"referenceId={reference}");
            return Block("COMPANY_SCHEMA_REQUIRES_REVIEW", identityText, changed, evidence);
        }
    }

    private static bool CanContinueCommercial(SchemaProvisionResult result) =>
        result.Status == SchemaProvisionResultStatus.Provisioned ||
        string.Equals(result.ReasonCode, "ALREADY_PROVISIONED", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(result.ReasonCode, "PROVISION_NOT_ALLOWED_OUTDATED", StringComparison.OrdinalIgnoreCase);

    private static bool MigrationReady(SchemaMigrationExecutionResult result) =>
        result.Status == SchemaMigrationExecutionStatus.Migrated ||
        (result.Status == SchemaMigrationExecutionStatus.NoProvision &&
         (result.ReasonCode.Contains("NO_PENDING", StringComparison.OrdinalIgnoreCase) ||
          result.ReasonCode.Contains("ALREADY", StringComparison.OrdinalIgnoreCase)));

    private static ComercialCompanySchemaInitializationResult Block(
        string code,
        string identity,
        bool changed = false,
        IEnumerable<string>? evidence = null,
        IEnumerable<string>? discrepancies = null) =>
        new(false, code, identity, changed,
            (evidence ?? Array.Empty<string>()).Concat(discrepancies ?? Array.Empty<string>()).ToArray());

    private static string Hash(string value) => string.IsNullOrWhiteSpace(value)
        ? string.Empty
        : Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value)));
}
