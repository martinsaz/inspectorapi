using checklistWs.Models.Comercial;
using checklistWs.Services.Comercial;
using checklistWs.Services.Tenant;
using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialAttendanceAndSellerContractTests
{
    [Fact]
    public void AsistenciaV1_IsTenantSafeAppendOnlyAndInert()
    {
        SchemaContract contract = AsistenciaSchemaContractFactory.GetV1Contract();
        SchemaTableContract table = Assert.Single(contract.Tables);
        Assert.Equal("UsuariosAsistenciaMovimientos", table.Name);
        Assert.Contains(table.UniqueConstraints, x => x.Columns.SequenceEqual(new[] { "idEmpresa", "OperationKey" }));
        Assert.Contains(table.Indexes, x => x.Name == "IX_UsuariosAsistencia_Empresa_Usuario_Dia_Fecha" &&
            x.KeyColumns.ElementAt(x.KeyColumns.Count - 2).IsDescending && x.KeyColumns.Last().IsDescending);
        Assert.All(table.ForeignKeys, x => Assert.Equal("idEmpresa", x.Columns.First()));

        SchemaMigrationDefinition migration = Assert.Single(AsistenciaV1MigrationPackage.Create().Migrations);
        Assert.False(migration.AutoApplicable);
        Assert.Equal("High", migration.Risk);
        Assert.Equal(SchemaMigrationHash.Sha256(migration.UpSql), migration.SqlHash);
        Assert.DoesNotContain("INSERT INTO", migration.UpSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("UPDATE ", migration.UpSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DELETE FROM", migration.UpSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("GRANT ", migration.UpSql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("UX_Usuarios_Empresa_Id", migration.UpSql);
        Assert.Contains("dbo.Usuarios WHERE idEmpresa IS NULL OR id IS NULL", string.Join("\n", migration.Preconditions));
        Assert.Contains("GROUP BY idEmpresa,id HAVING COUNT_BIG(*)>1", string.Join("\n", migration.Preconditions));
    }

    [Fact]
    public void AsistenciaV1_IsRegisteredInOfficialSchemaCycle()
    {
        ProductosServiciosSchemaContractProvider contracts=new();
        SchemaManifestProvider manifests=new();
        Assert.Equal(AsistenciaSchemaContractFactory.Version,contracts.GetContract(DatabaseScopes.Asistencia).ContractVersion);
        Assert.Equal(new[]{"dbo.UsuariosAsistenciaMovimientos"},new ProductScopeInventory().GetExpectedTables(DatabaseScopes.Asistencia));
        Assert.Equal(AsistenciaSchemaContractFactory.Version,new KnownSchemaVersionProvider().GetKnownCurrentVersion(DatabaseScopes.Asistencia));
        SchemaMigrationPackage package=new ProductosServiciosMigrationPackageProvider(contracts,manifests).GetPackage(DatabaseScopes.Asistencia);
        Assert.Single(package.Migrations);
        Assert.Equal(AsistenciaV1MigrationPackage.MigrationId,package.Migrations.Single().MigrationId);

        string root=FindSolutionRoot();
        foreach(string file in new[]{"ProductosServiciosSchemaBootstrapper.cs","SchemaMigrationRunner.cs","SchemaProvisionExecutor.cs"})
            Assert.Contains("DatabaseScopes.Asistencia",File.ReadAllText(Path.Combine(root,"checklistWs","Services","Tenant",file)));
    }

    [Fact]
    public void ComercialV2_IsAdditiveAndPreservesV1Manifest()
    {
        SchemaManifestProvider manifests = new();
        SchemaContract v1Before = ComercialSchemaContractFactory.GetV1Contract();
        string v1Hash = manifests.CreateManifest(v1Before).ManifestHash;
        SchemaContract v2 = ComercialV2SchemaContractFactory.GetV2Contract();
        SchemaMigrationPackage package = ComercialV2MigrationPackage.Create(manifests);

        Assert.Equal(v1Hash, manifests.CreateManifest(ComercialSchemaContractFactory.GetV1Contract()).ManifestHash);
        Assert.Equal(v1Before.Tables.Count + 1, v2.Tables.Count);
        SchemaMigrationDefinition migration = Assert.Single(package.Migrations);
        Assert.Equal(1, migration.FromVersion);
        Assert.Equal(2, migration.ToVersion);
        Assert.Equal(v1Hash, Assert.Single(migration.Dependencies));
        Assert.True(migration.AutoApplicable);
        Assert.Equal(new[] { ComercialV2SchemaContractFactory.MigrationId }, package.Release.ApprovedMigrationIds);
        Assert.Contains("UX_Usuarios_Empresa_Id", migration.UpSql);
        Assert.DoesNotContain("INSERT INTO", migration.UpSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("GRANT ", migration.UpSql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CapabilityContract_IsExplicitPerUserAndDoesNotDuplicateBranch()
    {
        SchemaTableContract table = ComercialV2SchemaContractFactory.GetCapabilityTable();
        Assert.Contains(table.Columns, x => x.Name == "idUsuario" && !x.IsNullable);
        Assert.Contains(table.Columns, x => x.Name == "Capacidad" && x.SqlType == "TINYINT");
        Assert.DoesNotContain(table.Columns, x => x.Name == "idSucursal");
        Assert.Contains(table.UniqueConstraints, x => x.Columns.SequenceEqual(new[] { "idEmpresa", "idUsuario", "Capacidad" }));
        Assert.Contains(table.CheckConstraints, x => x.Definition.Contains("Capacidad IN (1)", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(false, true, false, true)]
    [InlineData(false, false, true, true)]
    [InlineData(false, false, false, false)]
    [InlineData(true, true, true, false)]
    public void Eligibility_UsesCheckAppActiveSemantics(bool deleted, bool? estado, bool? estatus, bool expected)
    {
        Fixture f = new();
        ComercialSellerEligibilitySnapshot baseline = f.Valid();
        ComercialSellerEligibilitySnapshot snapshot = baseline with
        {
            User = baseline.User with { Borrado = deleted, Estado = estado, Estatus = estatus }
        };
        ComercialSellerEligibilityResult result = ComercialSellerEligibilityProvider.Evaluate(snapshot, f.Tenant, f.Branch, f.Day, f.Now.UtcDateTime);
        Assert.Equal(expected, result.IsEligible);
        if (!expected) Assert.Equal("VENDEDOR_INACTIVO", result.Code);
    }

    [Fact]
    public void Eligibility_RequiresCapabilityBranchAndLatestOpenEntry()
    {
        Fixture f = new();
        Assert.Equal("VENDEDOR_CAPACIDAD_REQUERIDA", Evaluate(f, f.Valid() with { Capability = null }).Code);
        Assert.Equal("VENDEDOR_SUCURSAL_NO_COINCIDE", Evaluate(f, f.Valid() with { User = f.Valid().User with { IdSucursal = Guid.NewGuid() } }).Code);
        Assert.Equal("VENDEDOR_SIN_ENTRADA_ABIERTA", Evaluate(f, f.Valid() with { LastMovement = f.Valid().LastMovement! with { TipoMovimiento = AsistenciaTipoMovimiento.Salida } }).Code);
        Assert.Equal("VENDEDOR_SIN_ENTRADA_ABIERTA", Evaluate(f, f.Valid() with { LastMovement = f.Valid().LastMovement! with { FechaNegocioLocal = f.Day.AddDays(-1) } }).Code);
    }

    [Fact]
    public void Eligibility_RejectsFutureExpiredAndCrossTenantCapability()
    {
        Fixture f = new();
        Assert.Equal("VENDEDOR_CAPACIDAD_REQUERIDA", Evaluate(f, f.Valid() with { Capability = f.Valid().Capability! with { VigenteDesdeUtc = f.Now.UtcDateTime.AddMinutes(1) } }).Code);
        Assert.Equal("VENDEDOR_CAPACIDAD_REQUERIDA", Evaluate(f, f.Valid() with { Capability = f.Valid().Capability! with { VigenteHastaUtc = f.Now.UtcDateTime.AddSeconds(-1) } }).Code);
        Assert.Equal("VENDEDOR_CAPACIDAD_REQUERIDA", Evaluate(f, f.Valid() with { Capability = f.Valid().Capability! with { IdEmpresa = Guid.NewGuid() } }).Code);
    }

    [Fact]
    public void Eligibility_FailsClosedForCrossTenantUserOrMovement()
    {
        Fixture f = new();
        ComercialSellerEligibilitySnapshot baseline = f.Valid();
        Assert.Equal("VENDEDOR_NO_ELEGIBLE", Evaluate(f, baseline with
        {
            User = baseline.User with { IdEmpresa = Guid.NewGuid() }
        }).Code);
        Assert.Equal("VENDEDOR_SIN_ENTRADA_ABIERTA", Evaluate(f, baseline with
        {
            LastMovement = baseline.LastMovement! with { IdEmpresa = Guid.NewGuid() }
        }).Code);
    }

    [Fact]
    public void LastMovement_UsesTimestampThenGuidAsDeterministicTieBreaker()
    {
        Fixture f = new();
        Guid user = Guid.NewGuid();
        DateTime instant = f.Now.UtcDateTime;
        Guid low = Guid.Parse("00000000-0000-0000-0000-000000000001");
        Guid high = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");
        ComercialSellerAttendanceSnapshot[] movements =
        {
            new(low, f.Tenant, user, f.Branch, AsistenciaTipoMovimiento.Entrada, instant, f.Day),
            new(high, f.Tenant, user, f.Branch, AsistenciaTipoMovimiento.Salida, instant, f.Day),
            new(Guid.NewGuid(), Guid.NewGuid(), user, f.Branch, AsistenciaTipoMovimiento.Entrada, instant.AddMinutes(1), f.Day)
        };

        ComercialSellerAttendanceSnapshot selected = Assert.IsType<ComercialSellerAttendanceSnapshot>(
            ComercialSellerEligibilityProvider.SelectLastMovement(movements, f.Tenant, user, f.Day));
        Assert.Equal(high, selected.Id);
        Assert.Equal(AsistenciaTipoMovimiento.Salida, selected.TipoMovimiento);
    }

    [Fact]
    public async Task Provider_UsesSameRuleForListAndConfirmation()
    {
        Fixture f = new();
        ComercialSellerEligibilitySnapshot valid = f.Valid();
        ComercialSellerEligibilitySnapshot exited = f.Valid(Guid.NewGuid(), "Salió") with
        {
            LastMovement = f.Valid().LastMovement! with { IdUsuario = Guid.NewGuid(), TipoMovimiento = AsistenciaTipoMovimiento.Salida }
        };
        exited = exited with { LastMovement = exited.LastMovement! with { IdUsuario = exited.User.IdUsuario } };
        FakeSource source = new(valid, exited);
        ComercialSellerEligibilityProvider provider = new(source, TimeZoneInfo.Utc);

        IReadOnlyList<ComercialSellerOption> list = await provider.GetEligibleAsync(f.Tenant, f.Branch, f.Now);
        ComercialSellerOption confirmed = await provider.EnsureEligibleAsync(f.Tenant, f.Branch, valid.User.IdUsuario, f.Now);
        ComercialDomainException rejected = await Assert.ThrowsAsync<ComercialDomainException>(() =>
            provider.EnsureEligibleAsync(f.Tenant, f.Branch, exited.User.IdUsuario, f.Now));

        Assert.Single(list);
        Assert.Equal(confirmed.IdUsuario, list[0].IdUsuario);
        Assert.Equal("VENDEDOR_SIN_ENTRADA_ABIERTA", rejected.Code);
    }

    [Fact]
    public void BusinessDate_IsDerivedFromMexicoLocalDay()
    {
        TimeZoneInfo mexico = TimeZoneInfo.CreateCustomTimeZone("QA-MEX", TimeSpan.FromHours(-6), "QA-MEX", "QA-MEX");
        Assert.Equal(new DateOnly(2026, 10, 18),
            ComercialSellerEligibilityProvider.GetBusinessDate(new DateTimeOffset(2026, 10, 19, 5, 30, 0, TimeSpan.Zero), mexico));
        Assert.Equal(new DateOnly(2026, 10, 19),
            ComercialSellerEligibilityProvider.GetBusinessDate(new DateTimeOffset(2026, 10, 19, 6, 30, 0, TimeSpan.Zero), mexico));
    }

    private static ComercialSellerEligibilityResult Evaluate(Fixture f, ComercialSellerEligibilitySnapshot snapshot)
        => ComercialSellerEligibilityProvider.Evaluate(snapshot, f.Tenant, f.Branch, f.Day, f.Now.UtcDateTime);

    private static string FindSolutionRoot()
    {
        DirectoryInfo? current=new(AppContext.BaseDirectory);
        while(current!=null&&!File.Exists(Path.Combine(current.FullName,"checklistWs.sln")))current=current.Parent;
        return current?.FullName??throw new InvalidOperationException("SOLUTION_ROOT_NOT_FOUND");
    }

    private sealed class Fixture
    {
        public Guid Tenant { get; } = Guid.NewGuid();
        public Guid Branch { get; } = Guid.NewGuid();
        public DateTimeOffset Now { get; } = new(2026, 10, 19, 18, 0, 0, TimeSpan.Zero);
        public DateOnly Day => DateOnly.FromDateTime(Now.UtcDateTime);

        public ComercialSellerEligibilitySnapshot Valid(Guid? id = null, string name = "Vendedor")
        {
            Guid user = id ?? Guid.NewGuid();
            return new(
                new(Tenant, user, Branch, name, false, true, false),
                new(Tenant, user, ComercialUsuarioCapacidad.Vendedor, true, Now.UtcDateTime.AddDays(-1), null),
                new(Guid.NewGuid(), Tenant, user, Branch, AsistenciaTipoMovimiento.Entrada, Now.UtcDateTime.AddMinutes(-1), Day));
        }
    }

    private sealed class FakeSource : IComercialSellerEligibilitySource
    {
        private readonly IReadOnlyCollection<ComercialSellerEligibilitySnapshot> _items;
        public FakeSource(params ComercialSellerEligibilitySnapshot[] items) => _items = items;
        public Task<IReadOnlyCollection<ComercialSellerEligibilitySnapshot>> GetCandidatesAsync(Guid idEmpresa, Guid idSucursal, DateOnly businessDate, CancellationToken cancellationToken = default)
            => Task.FromResult(_items);
        public Task<ComercialSellerEligibilitySnapshot?> GetCandidateAsync(Guid idEmpresa, Guid idSucursal, Guid idUsuario, DateOnly businessDate, CancellationToken cancellationToken = default)
            => Task.FromResult(_items.SingleOrDefault(x => x.User.IdUsuario == idUsuario));
    }
}
