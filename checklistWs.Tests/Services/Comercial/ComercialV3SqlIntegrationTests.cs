using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using checklistWs.Services.Tenant;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;
using Xunit.Abstractions;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialV3SqlIntegrationTests
{
    private const string UmbrellaFinalVariable = "MOKA_COM_V2_EXEC_FINAL";
    private const string LabVariable = "MOKA_CHECKAPPERP_QA_CONNECTION";
    private const string LabIdentity = "VPS3348900/CHECKAPPERP/A0E05B05-F509-44D3-8BE4-218F875720CA";
    private const string UmbrellaIdentity = "SQL5111/DB_A883C3_CHECKLIST/E398ABAB-6416-4E68-8084-7FF7CB232EF5";
    private static readonly Guid UmbrellaCompany = Guid.Parse("b17aaece-2b78-4e35-b554-9e694eeb15a7");
    private readonly ITestOutputHelper _output;

    public ComercialV3SqlIntegrationTests(ITestOutputHelper output) => _output = output;

    [Fact]
    [Trait("Category", "SqlCertification")]
    public async Task OfficialUmbrellaOnly_PreflightV2_IsReadOnlyAndAuditable()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable(UmbrellaFinalVariable), "PREFLIGHT", StringComparison.Ordinal))
            return;

        UmbrellaFinalEvidence evidence = await ExecuteUmbrellaPreflightOnlyAsync(CancellationToken.None);
        _output.WriteLine(JsonSerializer.Serialize(evidence));
    }

    [Fact]
    [Trait("Category", "SqlCertification")]
    public async Task OfficialUmbrellaOnly_MigrateV2ToV3_UsesRunnerWithoutBootstrap()
    {
        if (!string.Equals(Environment.GetEnvironmentVariable(UmbrellaFinalVariable), "MIGRATE", StringComparison.Ordinal))
            return;

        UmbrellaFinalEvidence evidence = await ExecuteUmbrellaMigrationOnlyAsync(CancellationToken.None);
        _output.WriteLine(JsonSerializer.Serialize(evidence));
    }

    [Fact(Skip = "NO_EJECUTADO: certificación SQL COM-V2-02 requiere configuración segura y autorización física; el entrypoint explícito falla cerrado sin configuración.")]
    [Trait("Category", "SqlCertification")]
    public async Task OfficialSequence_CheckAppErpThenUmbrella_CertifiesV3()
    {
        string? labConnection = Environment.GetEnvironmentVariable(LabVariable);
        await ExecuteExplicitCertificationAsync(labConnection, CancellationToken.None);
    }

    [Fact(Skip = "NO_EJECUTADO: COM-V2-EXEC requiere dependencias externas Clientes/Usuarios autorizadas y compatibles antes de aprovisionar las 18 tablas Comercial V3.")]
    [Trait("Category", "SqlCertification")]
    public async Task OfficialCheckAppErpOnly_CertifiesV3WithoutUmbrella()
    {
        string? labConnection = Environment.GetEnvironmentVariable(LabVariable);
        await ExecuteCheckAppErpOnlyAsync(labConnection, CancellationToken.None);
    }

    internal static async Task<CheckAppErpCertificationEvidence> ExecuteCheckAppErpOnlyAsync(
        string? labConnection,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(labConnection))
            throw new InvalidOperationException("CHECKAPPERP_CONNECTION_REQUIRED");

        Guid runId = Guid.NewGuid();
        CheckAppErpCertificationEvidence evidence = await CertifyCheckAppErpAsync(
            runId, labConnection, cancellationToken);
        if (evidence.RunId != runId)
            throw new InvalidOperationException("CHECKAPPERP_EVIDENCE_FROM_DIFFERENT_RUN");
        return evidence;
    }

    internal static async Task ExecuteExplicitCertificationAsync(
        string? labConnection,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(labConnection))
            throw new InvalidOperationException("CHECKAPPERP_CONNECTION_REQUIRED");

        ComercialV3CertificationSequence sequence = new(
            (runId, ct) => CertifyCheckAppErpAsync(runId, labConnection, ct),
            PreflightUmbrellaAsync,
            MigrateAndCertifyUmbrellaAsync);
        await sequence.ExecuteAsync(cancellationToken);
    }

    internal static async Task<UmbrellaFinalEvidence> ExecuteUmbrellaPreflightOnlyAsync(
        CancellationToken cancellationToken)
    {
        string umbrellaConnection = await ReadUmbrellaConnectionAsync();
        TenantDatabaseDescriptor umbrella = new()
        {
            EmpresaKey = "163",
            IdEmpresa = UmbrellaCompany,
            ConnectionString = umbrellaConnection
        };
        umbrellaConnection = string.Empty;
        Harness harness = new();
        DatabaseIdentity identity = await harness.IdentityResolver.ResolveAsync(umbrella, cancellationToken);
        Assert.Equal(UmbrellaIdentity, identity.ToSanitizedString());

        SchemaContract v2 = ComercialV2SchemaContractFactory.GetV2Contract();
        SchemaContract v3 = ComercialV3SchemaContractFactory.GetV3Contract();
        SchemaControlState state = Assert.IsType<SchemaControlState>(
            await harness.Repository.GetStateAsync(umbrella, identity, DatabaseScopes.Comercial));
        Assert.Equal(ComercialV2SchemaContractFactory.Version, state.CurrentVersion);
        string expectedV2Hash = harness.Manifests.CreateManifest(v2).ManifestHash;
        Assert.Equal(expectedV2Hash, state.ManifestHash, ignoreCase: true);
        SchemaContractValidationResult physicalV2 = await harness.Validator.ValidateAsync(umbrella, v2);
        Assert.True(physicalV2.IsValid, string.Join("; ", physicalV2.Discrepancies));
        Assert.Equal(16, physicalV2.DetectedTables);
        SchemaDriftReport drift = await harness.Drift.ValidateAsync(
            umbrella, identity, DatabaseScopes.Comercial,
            ComercialV2SchemaContractFactory.Version, expectedV2Hash);
        Assert.Equal(SchemaValidationGlobalResult.SchemaOk, drift.GlobalResult);
        Assert.Empty(drift.Items);
        Assert.Equal(0, await ScalarIntAsync(umbrella.ConnectionString, @"
SELECT
 (CASE WHEN OBJECT_ID(N'dbo.ComercialCajas',N'U') IS NOT NULL THEN 1 ELSE 0 END) +
 (CASE WHEN OBJECT_ID(N'dbo.ComercialFormasPagoSucursales',N'U') IS NOT NULL THEN 1 ELSE 0 END) +
 (CASE WHEN COL_LENGTH(N'dbo.ComercialFormasPago',N'idUsuarioCreacion') IS NOT NULL THEN 1 ELSE 0 END) +
 (CASE WHEN COL_LENGTH(N'dbo.ComercialFormasPago',N'idUsuarioActualizacion') IS NOT NULL THEN 1 ELSE 0 END) +
 (CASE WHEN COL_LENGTH(N'dbo.ComercialSucursalesConfiguracion',N'idUsuarioCreacion') IS NOT NULL THEN 1 ELSE 0 END) +
 (CASE WHEN COL_LENGTH(N'dbo.ComercialSucursalesConfiguracion',N'idUsuarioActualizacion') IS NOT NULL THEN 1 ELSE 0 END) +
 (CASE WHEN COL_LENGTH(N'dbo.VentasPagos',N'ClaveFiscalSnapshot') IS NOT NULL THEN 1 ELSE 0 END) +
 (CASE WHEN COL_LENGTH(N'dbo.VentasPagos',N'MetodoFiscalSnapshot') IS NOT NULL THEN 1 ELSE 0 END) +
 (CASE WHEN COL_LENGTH(N'dbo.PedidosClientes',N'idCaja') IS NOT NULL THEN 1 ELSE 0 END) +
 (CASE WHEN COL_LENGTH(N'dbo.Ventas',N'idCaja') IS NOT NULL THEN 1 ELSE 0 END) +
 (CASE WHEN COL_LENGTH(N'dbo.Devoluciones',N'idCaja') IS NOT NULL THEN 1 ELSE 0 END);"));
        await AssertExactScopeAsync(
            harness, umbrella, identity, DatabaseScopes.Asistencia,
            ProductosServiciosSchemaContractProvider.AsistenciaLatestVersion,
            requireCompatibleGate: true);
        await AssertExactScopeAsync(
            harness, umbrella, identity, DatabaseScopes.Cotizaciones,
            ProductosServiciosSchemaContractProvider.CotizacionesLatestVersion,
            requireCompatibleGate: true);

        DatabaseClassificationResult classification = await harness.Classifier.ClassifyAsync(
            umbrella, identity, DatabaseScopes.Comercial);
        Assert.NotNull(state.CurrentVersion);
        Assert.NotNull(state.ManifestHash);
        CompatibilityDecision gate = await harness.Gate.EvaluateAsync(umbrella, DatabaseScopes.Comercial);
        SchemaContractValidationResult physicalV3 = await harness.Validator.ValidateAsync(umbrella, v3);
        Assert.False(physicalV3.IsValid);
        Assert.Equal(DatabaseStructureState.Partial, classification.State);
        Assert.Equal("SCOPE_TABLES_INCOMPLETE", classification.ReasonCode);
        Assert.False(gate.IsAllowed);
        Assert.Equal("SCHEMA_PARTIAL", gate.ReasonCode);
        Assert.Equal(16, v2.Tables.Count);
        Assert.Equal(16, physicalV2.DetectedTables);
        Assert.Equal(16, physicalV3.DetectedTables);
        Assert.Empty(drift.Items);

        return new UmbrellaFinalEvidence(
            "PREFLIGHT_READ_ONLY",
            identity.ToSanitizedString(),
            state.CurrentVersion.Value,
            state.ManifestHash,
            harness.Manifests.CreateManifest(v2).ManifestHash,
            harness.Manifests.CreateManifest(v3).ManifestHash,
            "OutdatedV2Exact",
            gate.ReasonCode,
            drift.GlobalResult.ToString(),
            drift.Items.Count,
            physicalV2.DetectedTables,
            await CommercialBusinessFingerprintAsync(umbrella.ConnectionString),
            null,
            null,
            null);
    }

    internal static async Task<UmbrellaFinalEvidence> ExecuteUmbrellaMigrationOnlyAsync(
        CancellationToken cancellationToken)
    {
        UmbrellaFinalEvidence before = await ExecuteUmbrellaPreflightOnlyAsync(cancellationToken);
        string umbrellaConnection = await ReadUmbrellaConnectionAsync();
        TenantDatabaseDescriptor umbrella = new()
        {
            EmpresaKey = "163",
            IdEmpresa = UmbrellaCompany,
            ConnectionString = umbrellaConnection
        };
        umbrellaConnection = string.Empty;
        Harness harness = new();
        DatabaseIdentity identity = await harness.IdentityResolver.ResolveAsync(umbrella, cancellationToken);
        Assert.Equal(UmbrellaIdentity, identity.ToSanitizedString());

        SchemaMigrationExecutionResult migration = await harness.Runner.MigrateToLatestAsync(
            umbrella, identity, DatabaseScopes.Comercial, cancellationToken);
        Assert.Equal(SchemaMigrationExecutionStatus.Migrated, migration.Status);
        await AssertV3CertifiedAsync(harness, umbrella, identity);
        string fingerprintAfter = await CommercialBusinessFingerprintAsync(umbrella.ConnectionString);
        Assert.Equal(before.FingerprintBefore, fingerprintAfter);

        SchemaMigrationExecutionResult second = await harness.Runner.MigrateToLatestAsync(
            umbrella, identity, DatabaseScopes.Comercial, cancellationToken);
        Assert.Equal(SchemaMigrationExecutionStatus.NoProvision, second.Status);
        Assert.Contains(second.ReasonCode, new[] { "NO_PENDING_MIGRATIONS", "TARGET_ALREADY_REACHED" });

        SchemaControlState state = Assert.IsType<SchemaControlState>(
            await harness.Repository.GetStateAsync(umbrella, identity, DatabaseScopes.Comercial));
        Assert.NotNull(state.CurrentVersion);
        Assert.NotNull(state.ManifestHash);
        SchemaContract v3 = ComercialV3SchemaContractFactory.GetV3Contract();
        SchemaDriftReport drift = await harness.Drift.ValidateAsync(
            umbrella, identity, DatabaseScopes.Comercial, state.CurrentVersion.Value, state.ManifestHash);
        CompatibilityDecision gate = await harness.Gate.EvaluateAsync(umbrella, DatabaseScopes.Comercial);
        SchemaContractValidationResult physical = await harness.Validator.ValidateAsync(umbrella, v3);

        return before with
        {
            Phase = "MIGRATED_AND_CERTIFIED",
            Version = state.CurrentVersion.Value,
            ManifestHash = state.ManifestHash,
            Classification = DatabaseStructureState.Current.ToString(),
            Gate = gate.ReasonCode,
            Drift = drift.GlobalResult.ToString(),
            DriftItems = drift.Items.Count,
            DetectedTables = physical.DetectedTables,
            FingerprintAfter = fingerprintAfter,
            MigrationStatus = migration.Status.ToString(),
            SecondExecution = $"{second.Status}:{second.ReasonCode}"
        };
    }

    private static async Task<CheckAppErpCertificationEvidence> CertifyCheckAppErpAsync(
        Guid runId,
        string labConnection,
        CancellationToken cancellationToken)
    {
        TenantDatabaseDescriptor lab = new()
        {
            EmpresaKey = "CHECKAPPERP",
            IdEmpresa = Guid.Empty,
            ConnectionString = labConnection
        };

        Harness harness = new();
        DatabaseIdentity labDatabase = await harness.IdentityResolver.ResolveAsync(lab, cancellationToken);
        Assert.Equal(LabIdentity, labDatabase.ToSanitizedString());

        string fingerprintBefore = await CommercialBusinessFingerprintAsync(lab.ConnectionString);
        await PrepareAndMigrateLabAsync(harness, lab, labDatabase);
        await AssertV3CertifiedAsync(harness, lab, labDatabase);
        await AssertPhysicalTenantAndBranchRulesAsync(lab.ConnectionString);
        await AssertDriftFailsClosedAndRestoresAsync(harness, lab, labDatabase);
        string fingerprintAfter = await CommercialBusinessFingerprintAsync(lab.ConnectionString);

        return CheckAppErpCertificationEvidence.Create(
            runId,
            CheckAppErpCertificationRequirement.All,
            fingerprintBefore,
            fingerprintAfter);
    }

    private static async Task PrepareAndMigrateLabAsync(
        Harness harness,
        TenantDatabaseDescriptor descriptor,
        DatabaseIdentity identity)
    {
        DatabaseClassificationResult classification = await harness.Classifier.ClassifyAsync(descriptor, identity, DatabaseScopes.Comercial);
        if (classification.State == DatabaseStructureState.Empty)
        {
            await AssertEmptyProvisioningRejectsPartialAsync(harness, descriptor, identity);
            await AssertRollbackAsync(harness, descriptor, identity);

            SchemaProvisionResult[] provisionRuns = await Task.WhenAll(
                harness.Bootstrapper.ProvisionScopeAsync(descriptor, identity, DatabaseScopes.Comercial),
                harness.Bootstrapper.ProvisionScopeAsync(descriptor, identity, DatabaseScopes.Comercial));
            Assert.True(
                provisionRuns.Any(item => item.Status == SchemaProvisionResultStatus.Provisioned),
                string.Join(" | ", provisionRuns.Select(item =>
                    $"{item.Status}:{item.ReasonCode}:{item.AttemptId}:{string.Join(",", item.Warnings)}")));
            SchemaProvisionResult provision = Assert.Single(provisionRuns, item => item.Status == SchemaProvisionResultStatus.Provisioned);
            Assert.Single(provisionRuns, item => item.Status == SchemaProvisionResultStatus.NoProvision);
            Assert.Equal(ProductosServiciosSchemaContractProvider.V3, provision.ContractVersion);
            Assert.Equal(18, provision.TablesCreated);
            Assert.Equal(260, provision.ColumnsCreated);
            Assert.Equal(75, provision.IndexesCreated);
            Assert.Equal(54, provision.ForeignKeysCreated);
            Assert.Equal(42, provision.ChecksCreated);

            SchemaProvisionResult idempotentProvision = await harness.Bootstrapper.ProvisionScopeAsync(descriptor, identity, DatabaseScopes.Comercial);
            Assert.Equal(SchemaProvisionResultStatus.NoProvision, idempotentProvision.Status);
            Assert.Equal("ALREADY_PROVISIONED", idempotentProvision.ReasonCode);
            return;
        }

        SchemaControlState? state = await harness.Repository.GetStateAsync(descriptor, identity, DatabaseScopes.Comercial);
        Assert.NotNull(state);
        if (state.CurrentVersion == ComercialV3SchemaContractFactory.Version)
        {
            SchemaProvisionResult idempotentProvision = await harness.Bootstrapper.ProvisionScopeAsync(
                descriptor,
                identity,
                DatabaseScopes.Comercial);
            Assert.Equal(SchemaProvisionResultStatus.NoProvision, idempotentProvision.Status);
            Assert.Equal("ALREADY_PROVISIONED", idempotentProvision.ReasonCode);
            return;
        }
        Assert.Contains(state.CurrentVersion, new int?[]
        {
            ComercialSchemaContractFactory.Version,
            ComercialV2SchemaContractFactory.Version
        });

        await AssertPartialRejectedAsync(harness, descriptor, identity);
        await AssertRollbackAsync(harness, descriptor, identity);

        state = await harness.Repository.GetStateAsync(descriptor, identity, DatabaseScopes.Comercial);
        Assert.NotNull(state);
        Assert.True(state.CurrentVersion < ComercialV3SchemaContractFactory.Version);
        SchemaMigrationExecutionResult[] concurrent = await Task.WhenAll(
            harness.Runner.MigrateToLatestAsync(descriptor, identity, DatabaseScopes.Comercial),
            harness.Runner.MigrateToLatestAsync(descriptor, identity, DatabaseScopes.Comercial));
        Assert.Contains(concurrent, result => result.Status == SchemaMigrationExecutionStatus.Migrated);
        Assert.DoesNotContain(concurrent, result => result.Status is SchemaMigrationExecutionStatus.Failed or SchemaMigrationExecutionStatus.RequiresReview);

        SchemaMigrationExecutionResult second = await harness.Runner.MigrateToLatestAsync(descriptor, identity, DatabaseScopes.Comercial);
        Assert.Equal(SchemaMigrationExecutionStatus.NoProvision, second.Status);
        Assert.Contains(second.ReasonCode, new[] { "NO_PENDING_MIGRATIONS", "TARGET_ALREADY_REACHED" });
    }

    private static async Task AssertEmptyProvisioningRejectsPartialAsync(
        Harness harness,
        TenantDatabaseDescriptor descriptor,
        DatabaseIdentity identity)
    {
        await ExecuteAsync(descriptor.ConnectionString, "CREATE TABLE dbo.PedidosClientes(MokaPartial int NOT NULL);");
        try
        {
            SchemaProvisionResult result = await harness.Bootstrapper.ProvisionScopeAsync(
                descriptor, identity, DatabaseScopes.Comercial);
            Assert.Equal(SchemaProvisionResultStatus.NoProvision, result.Status);
            Assert.Equal("PROVISION_NOT_ALLOWED_PARTIAL", result.ReasonCode);
        }
        finally
        {
            await ExecuteAsync(descriptor.ConnectionString, "DROP TABLE dbo.PedidosClientes;");
        }
    }

    private static async Task<UmbrellaPreflightEvidence> PreflightUmbrellaAsync(
        Guid runId,
        CheckAppErpCertificationEvidence lab,
        CancellationToken cancellationToken)
    {
        string umbrellaConnection = await ReadUmbrellaConnectionAsync();
        TenantDatabaseDescriptor umbrella = new()
        {
            EmpresaKey = "163",
            IdEmpresa = UmbrellaCompany,
            ConnectionString = umbrellaConnection
        };
        umbrellaConnection = string.Empty;
        Harness harness = new();
        DatabaseIdentity identity = await harness.IdentityResolver.ResolveAsync(umbrella, cancellationToken);
        Assert.Equal(UmbrellaIdentity, identity.ToSanitizedString());

        await AssertExactScopeAsync(
            harness,
            umbrella,
            identity,
            DatabaseScopes.Comercial,
            ComercialV2SchemaContractFactory.Version,
            requireCompatibleGate: false,
            expectedBlockedGateReason: "SCHEMA_OUTDATED");
        await AssertExactScopeAsync(
            harness,
            umbrella,
            identity,
            DatabaseScopes.Asistencia,
            ProductosServiciosSchemaContractProvider.AsistenciaLatestVersion,
            requireCompatibleGate: true);
        await AssertExactScopeAsync(
            harness,
            umbrella,
            identity,
            DatabaseScopes.Cotizaciones,
            ProductosServiciosSchemaContractProvider.CotizacionesLatestVersion,
            requireCompatibleGate: true);

        string fingerprint = await CommercialBusinessFingerprintAsync(umbrella.ConnectionString);
        return UmbrellaPreflightEvidence.Create(
            runId,
            lab,
            UmbrellaPreflightRequirement.All,
            fingerprint);
    }

    private static async Task MigrateAndCertifyUmbrellaAsync(
        Guid runId,
        CheckAppErpCertificationEvidence lab,
        UmbrellaPreflightEvidence preflight,
        CancellationToken cancellationToken)
    {
        Assert.Equal(runId, lab.RunId);
        Assert.Equal(runId, preflight.RunId);
        string umbrellaConnection = await ReadUmbrellaConnectionAsync();
        TenantDatabaseDescriptor umbrella = new()
        {
            EmpresaKey = "163",
            IdEmpresa = UmbrellaCompany,
            ConnectionString = umbrellaConnection
        };
        umbrellaConnection = string.Empty;
        Harness harness = new();
        DatabaseIdentity identity = await harness.IdentityResolver.ResolveAsync(umbrella, cancellationToken);
        Assert.Equal(UmbrellaIdentity, identity.ToSanitizedString());

        SchemaMigrationExecutionResult migration = await harness.Runner.MigrateToLatestAsync(
            umbrella, identity, DatabaseScopes.Comercial, cancellationToken);
        Assert.Equal(SchemaMigrationExecutionStatus.Migrated, migration.Status);
        await AssertV3CertifiedAsync(harness, umbrella, identity);
        Assert.Equal(preflight.BusinessFingerprint, await CommercialBusinessFingerprintAsync(umbrella.ConnectionString));

        SchemaMigrationExecutionResult second = await harness.Runner.MigrateToLatestAsync(
            umbrella, identity, DatabaseScopes.Comercial, cancellationToken);
        Assert.Equal(SchemaMigrationExecutionStatus.NoProvision, second.Status);
        Assert.Contains(second.ReasonCode, new[] { "NO_PENDING_MIGRATIONS", "TARGET_ALREADY_REACHED" });
    }

    private static async Task AssertExactScopeAsync(
        Harness harness,
        TenantDatabaseDescriptor descriptor,
        DatabaseIdentity identity,
        string scope,
        int expectedVersion,
        bool requireCompatibleGate,
        string? expectedBlockedGateReason = null)
    {
        DatabaseClassificationResult classification = await harness.Classifier.ClassifyAsync(descriptor, identity, scope);
        Assert.Equal(
            requireCompatibleGate ? DatabaseStructureState.Current : DatabaseStructureState.Outdated,
            classification.State);

        SchemaControlState? state = await harness.Repository.GetStateAsync(descriptor, identity, scope);
        Assert.NotNull(state);
        Assert.Equal(expectedVersion, state.CurrentVersion);
        SchemaContract contract = harness.Contracts.GetContract(scope, expectedVersion);
        string expectedHash = harness.Manifests.CreateManifest(contract).ManifestHash;
        Assert.Equal(expectedHash, state.ManifestHash, ignoreCase: true);

        SchemaContractValidationResult physical = await harness.Validator.ValidateAsync(descriptor, contract);
        Assert.True(physical.IsValid, string.Join("; ", physical.Discrepancies));
        Assert.Equal(contract.Tables.Count, physical.DetectedTables);
        SchemaDriftReport drift = await harness.Drift.ValidateAsync(
            descriptor, identity, scope, expectedVersion, expectedHash);
        Assert.Equal(SchemaValidationGlobalResult.SchemaOk, drift.GlobalResult);
        Assert.Empty(drift.Items);

        CompatibilityDecision gate = await harness.Gate.EvaluateAsync(descriptor, scope);
        if (requireCompatibleGate)
        {
            Assert.True(gate.IsAllowed, gate.ReasonCode);
            Assert.Equal("COMPATIBLE", gate.ReasonCode);
        }
        else
        {
            Assert.False(gate.IsAllowed);
            Assert.Equal(expectedBlockedGateReason, gate.ReasonCode);
        }
    }

    private static async Task AssertPartialRejectedAsync(Harness harness, TenantDatabaseDescriptor descriptor, DatabaseIdentity identity)
    {
        await ExecuteAsync(descriptor.ConnectionString, "ALTER TABLE dbo.PedidosClientes ADD idCaja UNIQUEIDENTIFIER NULL;");
        try
        {
            SchemaMigrationExecutionResult result = await harness.Runner.MigrateToLatestAsync(descriptor, identity, DatabaseScopes.Comercial);
            Assert.Equal(SchemaMigrationExecutionStatus.RequiresReview, result.Status);
            Assert.Equal("REQUIERE_REVISION", result.ReasonCode);
            Assert.Equal(0, await ScalarIntAsync(descriptor.ConnectionString,
                "SELECT COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID(N'dbo') AND name IN (N'ComercialCajas',N'ComercialFormasPagoSucursales');"));
        }
        finally
        {
            await ExecuteAsync(descriptor.ConnectionString, "ALTER TABLE dbo.PedidosClientes DROP COLUMN idCaja;");
        }
    }

    private static async Task AssertRollbackAsync(Harness harness, TenantDatabaseDescriptor descriptor, DatabaseIdentity identity)
    {
        SchemaContract current = ComercialV2SchemaContractFactory.GetV2Contract();
        SchemaMigrationDefinition failing = new(
            "COM-V3-QA-ROLLBACK", ComercialSchemaContractFactory.BaselineId, DatabaseScopes.Comercial,
            2, 3, 99, new[] { "dbo.MOKA_ComercialV3Rollback" }, Array.Empty<string>(),
            new[] { "QA_ONLY" }, "0", "0", "SingleTransaction", "High", true, TimeSpan.FromMinutes(1),
            Array.Empty<string>(), "Rollback", "CREATE TABLE dbo.MOKA_ComercialV3Rollback(id int NOT NULL); THROW 51209, 'MOKA_ROLLBACK', 1;", current, current);
        await Assert.ThrowsAsync<SqlException>(() => harness.SqlExecutor.ExecuteAsync(
            descriptor, identity, failing, (_, _) => Task.FromResult(new SchemaContractValidationResult()), CancellationToken.None));
        Assert.Equal(0, await ScalarIntAsync(descriptor.ConnectionString,
            "SELECT COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID(N'dbo') AND name=N'MOKA_ComercialV3Rollback';"));
    }

    private static async Task AssertV3CertifiedAsync(Harness harness, TenantDatabaseDescriptor descriptor, DatabaseIdentity identity)
    {
        SchemaContract contract = ComercialV3SchemaContractFactory.GetV3Contract();
        string hash = harness.Manifests.CreateManifest(contract).ManifestHash;
        SchemaControlState? state = await harness.Repository.GetStateAsync(descriptor, identity, DatabaseScopes.Comercial);
        Assert.NotNull(state);
        Assert.Equal(3, state.CurrentVersion);
        Assert.Equal(hash, state.ManifestHash);
        SchemaContractValidationResult physical = await harness.Validator.ValidateAsync(descriptor, contract);
        Assert.True(physical.IsValid, string.Join("; ", physical.Discrepancies));
        Assert.Equal(18, physical.DetectedTables);
        SchemaDriftReport drift = await harness.Drift.ValidateAsync(descriptor, identity, DatabaseScopes.Comercial, 3, hash);
        Assert.Equal(SchemaValidationGlobalResult.SchemaOk, drift.GlobalResult);
        Assert.Empty(drift.Items);
        CompatibilityDecision gate = await harness.Gate.EvaluateAsync(descriptor, DatabaseScopes.Comercial);
        Assert.True(gate.IsAllowed, gate.ReasonCode);
        Assert.Equal("COMPATIBLE", gate.ReasonCode);
    }

    private static async Task AssertPhysicalTenantAndBranchRulesAsync(string connectionString)
    {
        Guid companyA = Guid.NewGuid();
        Guid companyB = Guid.NewGuid();
        Guid branchA1 = Guid.NewGuid();
        Guid branchA2 = Guid.NewGuid();
        Guid branchB = Guid.NewGuid();
        Guid payment = Guid.NewGuid();
        Guid cash = Guid.NewGuid();
        Guid priceList = Guid.NewGuid();
        try
        {
            await ExecuteAsync(connectionString, @"
INSERT dbo.Sucursales(Id,IdEmpresa,Nombre,IdRazonSocial,IdSucursalTipo) VALUES
(@BranchA1,@CompanyA,N'MOKA COM V3 A1',NEWID(),NEWID()),
(@BranchA2,@CompanyA,N'MOKA COM V3 A2',NEWID(),NEWID()),
(@BranchB,@CompanyB,N'MOKA COM V3 B',NEWID(),NEWID());
INSERT dbo.ListaPreciosListas(id,idEmpresa,identityKey,Nivel,Nombre,EsDefault,Activo,FechaCreacion,FechaActualizacion)
VALUES(@PriceList,@CompanyA,NEWID(),1,N'MOKA COM V3',0,1,SYSUTCDATETIME(),SYSUTCDATETIME());
INSERT dbo.ComercialFormasPago(id,idEmpresa,identityKey,Clave,Nombre,Familia) VALUES
(@Payment,@CompanyA,NEWID(),N'MOKA-COM-V3',N'MOKA COM V3',1);
INSERT dbo.ComercialCajas(id,idEmpresa,identityKey,idSucursal,Codigo,Nombre,FechaCreacion,FechaActualizacion)
VALUES(@Cash,@CompanyA,NEWID(),@BranchA1,N'CAJA-QA',N'Caja QA',SYSUTCDATETIME(),SYSUTCDATETIME());
INSERT dbo.ComercialFormasPagoSucursales(id,idEmpresa,identityKey,idSucursal,idFormaPago,FechaCreacion,FechaActualizacion)
VALUES(NEWID(),@CompanyA,NEWID(),@BranchA1,@Payment,SYSUTCDATETIME(),SYSUTCDATETIME());",
                command => Bind(command, companyA, companyB, branchA1, branchA2, branchB, payment, cash, priceList));

            await AssertRejectedAsync(connectionString,
                "INSERT dbo.ComercialCajas(id,idEmpresa,identityKey,idSucursal,Codigo,Nombre,FechaCreacion,FechaActualizacion) VALUES(NEWID(),@CompanyA,NEWID(),@BranchA1,N'CAJA-QA',N'Duplicada',SYSUTCDATETIME(),SYSUTCDATETIME());",
                companyA, companyB, branchA1, branchA2, branchB, payment, cash, priceList);
            await AssertRejectedAsync(connectionString,
                "INSERT dbo.ComercialCajas(id,idEmpresa,identityKey,idSucursal,Codigo,Nombre,FechaCreacion,FechaActualizacion) VALUES(NEWID(),@CompanyA,NEWID(),@BranchB,N'CROSS',N'Cross tenant',SYSUTCDATETIME(),SYSUTCDATETIME());",
                companyA, companyB, branchA1, branchA2, branchB, payment, cash, priceList);
            await AssertRejectedAsync(connectionString, @"
INSERT dbo.Ventas(id,idEmpresa,identityKey,Folio,Estado,idSucursal,idCliente,idVendedor,VendedorNombreSnapshot,idCajero,CajeroNombreSnapshot,CajaCodigo,RequiereFactura,ListaPrecioNivel,idListaPrecio,Subtotal,DescuentoTotal,Total,TotalPagado,Cambio,OperationKey,FechaVenta,FechaCreacion,idCaja)
VALUES(NEWID(),@CompanyA,NEWID(),N'MOKA-CROSS-BRANCH',1,@BranchA2,NULL,NEWID(),N'Vendedor QA',NEWID(),N'Cajero QA',N'CAJA-QA',0,1,@PriceList,0,0,0,0,0,N'MOKA-CROSS-BRANCH',SYSUTCDATETIME(),SYSUTCDATETIME(),@Cash);",
                companyA, companyB, branchA1, branchA2, branchB, payment, cash, priceList);
            await AssertRejectedAsync(connectionString,
                "INSERT dbo.ComercialFormasPagoSucursales(id,idEmpresa,identityKey,idSucursal,idFormaPago,FechaCreacion,FechaActualizacion) VALUES(NEWID(),@CompanyA,NEWID(),@BranchA1,@Payment,SYSUTCDATETIME(),SYSUTCDATETIME());",
                companyA, companyB, branchA1, branchA2, branchB, payment, cash, priceList);
            await AssertRejectedAsync(connectionString,
                "INSERT dbo.ComercialFormasPagoSucursales(id,idEmpresa,identityKey,idSucursal,idFormaPago,FechaCreacion,FechaActualizacion) VALUES(NEWID(),@CompanyB,NEWID(),@BranchB,@Payment,SYSUTCDATETIME(),SYSUTCDATETIME());",
                companyA, companyB, branchA1, branchA2, branchB, payment, cash, priceList);
            Assert.Equal(0, await ScalarIntAsync(connectionString,
                "SELECT COUNT(*) FROM dbo.ComercialFormasPagoSucursales WHERE idEmpresa=@CompanyA AND idSucursal=@BranchA2;",
                command => Bind(command, companyA, companyB, branchA1, branchA2, branchB, payment, cash, priceList)));
        }
        finally
        {
            await ExecuteAsync(connectionString, @"
DELETE dbo.Ventas WHERE idEmpresa IN (@CompanyA,@CompanyB) AND OperationKey=N'MOKA-CROSS-BRANCH';
DELETE dbo.ComercialFormasPagoSucursales WHERE idEmpresa IN (@CompanyA,@CompanyB);
DELETE dbo.ComercialCajas WHERE idEmpresa IN (@CompanyA,@CompanyB);
DELETE dbo.ComercialFormasPago WHERE idEmpresa IN (@CompanyA,@CompanyB);
DELETE dbo.ListaPreciosListas WHERE idEmpresa IN (@CompanyA,@CompanyB) AND id=@PriceList;
DELETE dbo.Sucursales WHERE IdEmpresa IN (@CompanyA,@CompanyB);",
                command => Bind(command, companyA, companyB, branchA1, branchA2, branchB, payment, cash, priceList));
        }
    }

    private static async Task AssertDriftFailsClosedAndRestoresAsync(Harness harness, TenantDatabaseDescriptor descriptor, DatabaseIdentity identity)
    {
        await ExecuteAsync(descriptor.ConnectionString, "DROP INDEX IX_ComercialCajas_Empresa_Sucursal_Activo_Nombre ON dbo.ComercialCajas;");
        try
        {
            CompatibilityDecision gate = await harness.Gate.EvaluateAsync(descriptor, DatabaseScopes.Comercial);
            Assert.False(gate.IsAllowed);
            Assert.Equal("SCHEMA_DRIFT", gate.ReasonCode);
        }
        finally
        {
            await ExecuteAsync(descriptor.ConnectionString,
                "CREATE NONCLUSTERED INDEX IX_ComercialCajas_Empresa_Sucursal_Activo_Nombre ON dbo.ComercialCajas(idEmpresa,idSucursal,Activo,Nombre);");
        }
        await AssertV3CertifiedAsync(harness, descriptor, identity);
    }

    private static async Task<string> CommercialBusinessFingerprintAsync(string connectionString)
    {
        string[] tables = ComercialV2SchemaContractFactory.GetV2Contract().Tables
            .Select(table => table.Name)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();
        StringBuilder canonical = new();
        using SqlConnection connection = new(connectionString);
        await connection.OpenAsync();
        foreach (string table in tables)
        {
            using SqlCommand exists = new($"SELECT OBJECT_ID(N'dbo.[{table}]',N'U');", connection);
            if (await exists.ExecuteScalarAsync() is not int)
            {
                canonical.Append(table).Append("|0|0;");
                continue;
            }

            using SqlCommand fingerprint = new(
                $"SELECT COUNT_BIG(*),COALESCE(CHECKSUM_AGG(BINARY_CHECKSUM(*)),0) FROM dbo.[{table}];",
                connection);
            using SqlDataReader reader = await fingerprint.ExecuteReaderAsync();
            Assert.True(await reader.ReadAsync());
            canonical.Append(table)
                .Append('|').Append(reader.GetInt64(0))
                .Append('|').Append(reader.GetInt32(1))
                .Append(';');
        }
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical.ToString())))
            .ToLowerInvariant();
    }

    private static Task AssertRejectedAsync(string connectionString, string sql, Guid companyA, Guid companyB, Guid branchA1, Guid branchA2, Guid branchB, Guid payment, Guid cash, Guid priceList)
        => Assert.ThrowsAsync<SqlException>(() => ExecuteAsync(connectionString, sql,
            command => Bind(command, companyA, companyB, branchA1, branchA2, branchB, payment, cash, priceList)));

    private static void Bind(SqlCommand command, Guid companyA, Guid companyB, Guid branchA1, Guid branchA2, Guid branchB, Guid payment, Guid cash, Guid priceList)
    {
        command.Parameters.AddWithValue("@CompanyA", companyA);
        command.Parameters.AddWithValue("@CompanyB", companyB);
        command.Parameters.AddWithValue("@BranchA1", branchA1);
        command.Parameters.AddWithValue("@BranchA2", branchA2);
        command.Parameters.AddWithValue("@BranchB", branchB);
        command.Parameters.AddWithValue("@Payment", payment);
        command.Parameters.AddWithValue("@Cash", cash);
        command.Parameters.AddWithValue("@PriceList", priceList);
    }

    private static async Task ExecuteAsync(string connectionString, string sql, Action<SqlCommand>? bind = null)
    {
        using SqlConnection connection = new(connectionString);
        await connection.OpenAsync();
        using SqlCommand command = new(sql, connection) { CommandTimeout = 300 };
        bind?.Invoke(command);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<int> ScalarIntAsync(string connectionString, string sql, Action<SqlCommand>? bind = null)
    {
        using SqlConnection connection = new(connectionString);
        await connection.OpenAsync();
        using SqlCommand command = new(sql, connection);
        bind?.Invoke(command);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    private static async Task<string> ReadUmbrellaConnectionAsync()
    {
        string path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "checklistWs", "appsettings.json"));
        using JsonDocument configuration = JsonDocument.Parse(await File.ReadAllTextAsync(path));
        return configuration.RootElement.GetProperty("ConnectionStrings").GetProperty("CadenaConexionSQLServer").GetString()
            ?? throw new InvalidOperationException("Missing SQL connection configuration.");
    }

    internal sealed record UmbrellaFinalEvidence(
        string Phase,
        string DatabaseIdentity,
        int Version,
        string ManifestHash,
        string ExpectedV2Hash,
        string ExpectedV3Hash,
        string Classification,
        string Gate,
        string Drift,
        int DriftItems,
        int DetectedTables,
        string FingerprintBefore,
        string? FingerprintAfter,
        string? MigrationStatus,
        string? SecondExecution);

    private sealed class Harness
    {
        public TenantSqlConnectionFactory Connections { get; } = new();
        public ProductosServiciosSchemaContractProvider Contracts { get; } = new();
        public SchemaManifestProvider Manifests { get; } = new();
        public DatabaseIdentityResolver IdentityResolver { get; }
        public DatabaseStateClassifier Classifier { get; }
        public SchemaVersionRepository Repository { get; }
        public SchemaContractPhysicalValidator Validator { get; }
        public SchemaDriftValidator Drift { get; }
        public ProductosServiciosCompatibilityGate Gate { get; }
        public ProductosServiciosSchemaBootstrapper Bootstrapper { get; }
        public SchemaMigrationSqlExecutor SqlExecutor { get; }
        public SchemaMigrationRunner Runner { get; }

        public Harness()
        {
            Repository = new SchemaVersionRepository(Connections);
            KnownSchemaVersionProvider versions = new();
            IdentityResolver = new DatabaseIdentityResolver(new SqlDatabaseMetadataReader(Connections));
            Classifier = new DatabaseStateClassifier(new SqlDatabaseSchemaProbe(Connections, new ProductScopeInventory()), new DatabaseVersionEvidenceReader(Repository, versions));
            Validator = new SchemaContractPhysicalValidator(Connections);
            Drift = new SchemaDriftValidator(Connections, Contracts, Manifests, new SqlSchemaPhysicalSnapshotReader());
            Gate = new ProductosServiciosCompatibilityGate(IdentityResolver, Classifier, Repository, versions, Contracts, Manifests, Drift, NullLogger<ProductosServiciosCompatibilityGate>.Instance);
            SqlSchemaOperationLock schemaLock = new(Connections);
            Bootstrapper = new ProductosServiciosSchemaBootstrapper(Classifier, Repository, Contracts, Manifests,
                new SchemaProvisionExecutor(Connections, new SchemaProvisionSqlGenerator()), schemaLock);
            SqlExecutor = new SchemaMigrationSqlExecutor(Connections);
            Runner = new SchemaMigrationRunner(Classifier, Repository,
                new ProductosServiciosMigrationPackageProvider(Contracts, Manifests), new SchemaMigrationResolver(), SqlExecutor, schemaLock, Validator);
        }
    }
}
