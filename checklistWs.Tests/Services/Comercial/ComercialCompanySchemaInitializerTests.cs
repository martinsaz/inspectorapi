using checklistWs.Services.Comercial;
using checklistWs.Services.Tenant;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialCompanySchemaInitializerTests
{
    private static readonly TenantDatabaseDescriptor Descriptor = new()
    {
        IdEmpresa = Guid.Parse("11111111-1111-1111-1111-111111111111"),
        EmpresaKey = "QA",
        ConnectionString = "Server=unit;Database=tenant"
    };

    [Fact]
    public async Task InvalidTenantContext_FailsClosedBeforeDatabaseServices()
    {
        Harness h = new();
        ComercialCompanySchemaInitializationResult result = await h.Service.InitializeAsync(new TenantDatabaseDescriptor());

        Assert.False(result.IsReady);
        Assert.Equal("COMPANY_SCHEMA_CONTEXT_INVALID", result.ReasonCode);
        Assert.Equal(0, h.Identity.Calls);
        Assert.Empty(h.Bootstrapper.Scopes);
    }

    [Fact]
    public async Task CompatibleScopes_AreIdempotentAndDoNotProvision()
    {
        Harness h = new();
        h.Gate.Enqueue(DatabaseScopes.Comercial, true);
        h.Gate.Enqueue(DatabaseScopes.Asistencia, true);

        ComercialCompanySchemaInitializationResult result = await h.Service.InitializeAsync(Descriptor);

        Assert.True(result.IsReady);
        Assert.False(result.SchemaChanged);
        Assert.Equal("COMPANY_SCHEMA_ALREADY_READY", result.ReasonCode);
        Assert.Empty(h.Bootstrapper.Scopes);
        Assert.Equal(0, h.Migrations.Calls);
    }

    [Fact]
    public async Task EmptyCommercialAndAttendance_UseOfficialProvisionAndMigrationPipeline()
    {
        Harness h = new();
        h.Gate.Enqueue(DatabaseScopes.Comercial, false, true);
        h.Gate.Enqueue(DatabaseScopes.Asistencia, false, true);

        ComercialCompanySchemaInitializationResult result = await h.Service.InitializeAsync(Descriptor);

        Assert.True(result.IsReady);
        Assert.True(result.SchemaChanged);
        Assert.Equal("COMPANY_SCHEMA_INITIALIZED", result.ReasonCode);
        Assert.Equal(new[] { DatabaseScopes.Comercial, DatabaseScopes.Asistencia }, h.Bootstrapper.Scopes);
        Assert.Equal(1, h.Migrations.Calls);
        Assert.Equal(1, h.Preflight.Calls);
    }

    [Fact]
    public async Task FailedReadOnlyPreflight_BlocksBeforeAnySchemaWrite()
    {
        Harness h = new();
        h.Gate.Enqueue(DatabaseScopes.Comercial, false);
        h.Preflight.Result = new(false, false, false, false, "COMERCIAL_PREFLIGHT_BLOCKED", "UNIT/DB/ID",
            new[] { "database_identity_verified=false" }, new[] { "candidate key missing" });

        ComercialCompanySchemaInitializationResult result = await h.Service.InitializeAsync(Descriptor);

        Assert.False(result.IsReady);
        Assert.Equal("COMERCIAL_PREFLIGHT_BLOCKED", result.ReasonCode);
        Assert.Empty(h.Bootstrapper.Scopes);
        Assert.Equal(0, h.Migrations.Calls);
    }

    [Fact]
    public async Task PartialCommercialScope_IsNeverAutoRepairedOrMigrated()
    {
        Harness h = new();
        h.Gate.Enqueue(DatabaseScopes.Comercial, false);
        h.Bootstrapper.Result = new SchemaProvisionResult
        {
            Status = SchemaProvisionResultStatus.NoProvision,
            ReasonCode = "PROVISION_NOT_ALLOWED_PARTIAL",
            Scope = DatabaseScopes.Comercial
        };

        ComercialCompanySchemaInitializationResult result = await h.Service.InitializeAsync(Descriptor);

        Assert.False(result.IsReady);
        Assert.Equal("PROVISION_NOT_ALLOWED_PARTIAL", result.ReasonCode);
        Assert.Equal(0, h.Migrations.Calls);
    }

    private sealed class Harness
    {
        public FakeIdentity Identity { get; } = new();
        public FakeGate Gate { get; } = new();
        public FakeBootstrapper Bootstrapper { get; } = new();
        public FakeMigrations Migrations { get; } = new();
        public FakePreflight Preflight { get; } = new();
        public ComercialCompanySchemaInitializer Service { get; }

        public Harness()
        {
            Service = new(Identity, Gate, Bootstrapper, Migrations, Preflight,
                NullLogger<ComercialCompanySchemaInitializer>.Instance);
        }
    }

    private sealed class FakeIdentity : IDatabaseIdentityResolver
    {
        public int Calls { get; private set; }
        public Task<DatabaseIdentity> ResolveAsync(TenantDatabaseDescriptor descriptor, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Task.FromResult(new DatabaseIdentity("UNIT", "UNIT", "", "DB", "ID"));
        }
    }

    private sealed class FakeGate : IProductosServiciosCompatibilityGate
    {
        private readonly Dictionary<string, Queue<bool>> _results = new(StringComparer.OrdinalIgnoreCase);
        public void Enqueue(string scope, params bool[] values) => _results[scope] = new Queue<bool>(values);
        public Task<CompatibilityDecision> EvaluateAsync(TenantDatabaseDescriptor descriptor, string scope = DatabaseScopes.ProductosServicios, CancellationToken cancellationToken = default)
        {
            bool allowed = _results.TryGetValue(scope, out Queue<bool>? values) && values.Count > 0 && values.Dequeue();
            return Task.FromResult(new CompatibilityDecision { IsAllowed = allowed, Scope = scope, ReasonCode = allowed ? "COMPATIBLE" : "SCHEMA_EMPTY" });
        }
    }

    private sealed class FakeBootstrapper : IProductosServiciosSchemaBootstrapper
    {
        public List<string> Scopes { get; } = new();
        public SchemaProvisionResult? Result { get; set; }
        public Task<SchemaProvisionResult> ProvisionScopeAsync(TenantDatabaseDescriptor descriptor, DatabaseIdentity identity, string scope, CancellationToken cancellationToken = default)
        {
            Scopes.Add(scope);
            return Task.FromResult(Result ?? new SchemaProvisionResult { Status = SchemaProvisionResultStatus.Provisioned, ReasonCode = "PROVISIONED", Scope = scope });
        }
    }

    private sealed class FakeMigrations : ISchemaMigrationRunner
    {
        public int Calls { get; private set; }
        public Task<SchemaMigrationExecutionResult> MigrateToLatestAsync(TenantDatabaseDescriptor descriptor, DatabaseIdentity identity, string scope, CancellationToken cancellationToken = default)
        {
            Calls++;
            return Task.FromResult(new SchemaMigrationExecutionResult { Status = SchemaMigrationExecutionStatus.Migrated, ReasonCode = "MIGRATED", Scope = scope });
        }
        public Task<SchemaMigrationExecutionResult> RecoverUncertainCommitAsync(TenantDatabaseDescriptor descriptor, DatabaseIdentity identity, string scope, string migrationId, Guid attemptId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    private sealed class FakePreflight : IComercialAuthorizedPreflight
    {
        public int Calls { get; private set; }
        public ComercialAuthorizedPreflightResult Result { get; set; } = new(true, false, false, true,
            "COMERCIAL_BOOTSTRAP_READY", "UNIT/DB/ID", new[] { "bootstrap_prerequisites=ready" }, Array.Empty<string>());
        public Task<ComercialAuthorizedPreflightResult> EvaluateAsync(TenantDatabaseDescriptor tenant, CancellationToken ct = default)
        {
            Calls++;
            return Task.FromResult(Result);
        }
    }
}
