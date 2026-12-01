using checklistWs.Services.Tenant;
using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialSchemaContractTests
{
    [Fact]
    public void Contract_UsesOfficialManifestAndIsStable()
    {
        ProductosServiciosSchemaContractProvider contracts = new();
        SchemaContract contract = contracts.GetContract(DatabaseScopes.Comercial);
        SchemaContract v1 = contracts.GetContract(DatabaseScopes.Comercial, 1);
        SchemaManifestProvider provider = new();
        SchemaManifest first = provider.CreateManifest(v1);
        SchemaManifest second = provider.CreateManifest(ComercialSchemaContractFactory.GetV1Contract());

        Assert.Equal(DatabaseScopes.Comercial, contract.Scope);
        Assert.Equal(3, contract.ContractVersion);
        Assert.Equal(3, new KnownSchemaVersionProvider().GetKnownCurrentVersion(DatabaseScopes.Comercial));
        Assert.Equal(18, contract.Tables.Count);
        Assert.Equal(15,v1.Tables.Count);
        Assert.Equal(first.ManifestHash, second.ManifestHash);
        Assert.Equal(64, first.ManifestHash.Length);
        Assert.Equal(16, contracts.GetContract(DatabaseScopes.Comercial, 2).Tables.Count);
        Assert.Throws<InvalidOperationException>(() => contracts.GetContract(DatabaseScopes.Comercial, 4));
        Assert.Equal(
            contract.Tables.Select(table => table.FullName),
            new ProductScopeInventory().GetExpectedTables(DatabaseScopes.Comercial));
    }

    [Fact]
    public void EveryCommercialTableHasTenantCandidateKey()
    {
        foreach (SchemaTableContract table in ComercialSchemaContractFactory.GetV1Contract().Tables)
        {
            Assert.Contains(table.Columns, column => column.Name == "idEmpresa" && !column.IsNullable);
            Assert.Contains(table.Indexes, index => index.IsUnique &&
                index.KeyColumns.Select(column => column.Name).SequenceEqual(new[] { "idEmpresa", "id" }));
            Assert.All(table.ForeignKeys, foreignKey =>
            {
                Assert.Equal("idEmpresa", foreignKey.Columns.First());
                Assert.Equal(new[] { "idEmpresa", "id" }, foreignKey.ReferencedColumns);
            });
        }
    }

    [Fact]
    public void Contract_CoversSourceRulesWithoutLegacyPhysicalTables()
    {
        SchemaContract contract = ComercialSchemaContractFactory.GetV1Contract();
        string[] names = contract.Tables.Select(table => table.Name).ToArray();
        Assert.Contains("ComercialFormasPago", names);
        Assert.Contains("ComercialMotivosDevolucion", names);
        Assert.Contains("VentasPedidosAplicaciones", names);
        Assert.Contains("ComercialDocumentos", names);
        Assert.Contains("ComercialDocumentosMovimientos", names);
        Assert.Contains("PedidosClientesHistorial", names);
        Assert.Contains("ComercialSucursalesConfiguracion", names);

        SchemaTableContract branchPolicy = contract.Tables.Single(table => table.Name == "ComercialSucursalesConfiguracion");
        Assert.Contains(branchPolicy.Columns,column => column.Name == "DiasParaDevolver" && column.IsNullable);
        Assert.Contains(branchPolicy.UniqueConstraints,unique => unique.Columns.SequenceEqual(new[]{"idEmpresa","idSucursal"}));
        Assert.Contains(branchPolicy.CheckConstraints,check => check.Name == "CK_ComercialSucursalConfig_DiasDevolucion");

        SchemaTableContract documents = contract.Tables.Single(table => table.Name == "ComercialDocumentos");
        Assert.Contains(documents.CheckConstraints, check => check.Name == "CK_Documentos_ConsumoTotal");
        SchemaTableContract returns = contract.Tables.Single(table => table.Name == "Devoluciones");
        Assert.Contains(returns.Columns, column => column.Name == "idSucursalVenta");
        Assert.Contains(returns.Columns, column => column.Name == "idSucursalOperacion");
        Assert.Contains(returns.Columns, column => column.Name == "idNotaCredito" && !column.IsNullable);

        string canonical = new SchemaManifestProvider().CreateManifest(contract).CanonicalJson;
        Assert.DoesNotContain("dbo.fma", canonical, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("dbo.detnotas", canonical, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("dbo.detdev", canonical, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("dbo.existen", canonical, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Package_IsHashedSingleTransactionManualAndRegisteredInOfficialProvider()
    {
        ProductosServiciosSchemaContractProvider contracts = new();
        SchemaManifestProvider manifests = new();
        SchemaMigrationPackage package = new ProductosServiciosMigrationPackageProvider(contracts, manifests)
            .GetPackage(DatabaseScopes.Comercial);
        SchemaMigrationDefinition migration = Assert.Single(ComercialV1MigrationPackage.Create(manifests).Migrations);
        Assert.Equal(ComercialV1MigrationPackage.MigrationId, migration.MigrationId);
        Assert.False(migration.AutoApplicable);
        Assert.Equal("High", migration.Risk);
        Assert.Equal("SingleTransaction", migration.TransactionMode);
        Assert.Equal(SchemaMigrationHash.Sha256(migration.UpSql), migration.SqlHash);
        Assert.Contains("COMERCIAL_V1_TARGET_NOT_EMPTY_OR_PARTIAL", migration.UpSql);
        Assert.Contains("CREATE UNIQUE NONCLUSTERED INDEX UX_Clientes_Empresa_Id", migration.UpSql);
        Assert.Contains("COMERCIAL_V1_CLIENTES_TENANT_KEY_NAME_CONFLICT", migration.UpSql);
        Assert.Contains(migration.Preconditions, precondition =>
            precondition.Contains("NOT EXISTS (SELECT 1 FROM dbo.Clientes WHERE idEmpresa IS NULL OR id IS NULL)", StringComparison.Ordinal) &&
            precondition.Contains("GROUP BY idEmpresa, id", StringComparison.Ordinal) &&
            precondition.Contains("HAVING COUNT_BIG(*) > 1", StringComparison.Ordinal));
        Assert.Contains("dbo.Clientes.UX_Clientes_Empresa_Id", migration.ObjectsAffected);
        Assert.DoesNotContain("INSERT INTO", migration.UpSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("UPDATE ", migration.UpSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DELETE FROM", migration.UpSql, StringComparison.OrdinalIgnoreCase);

        Assert.Equal(DatabaseScopes.Comercial, package.Release.Scope);
        Assert.Equal(ComercialSchemaContractFactory.BaselineId, package.Release.BaselineId);
        Assert.Equal(1, package.Release.BaselineVersion);
        Assert.Equal(3, package.Release.LatestSchemaVersion);
        Assert.Equal(new[]{ComercialV2SchemaContractFactory.MigrationId,ComercialV3SchemaContractFactory.MigrationId},package.Release.ApprovedMigrationIds);
        Assert.Equal(2,package.Migrations.Count);
        Assert.All(package.Migrations,migrationDefinition=>Assert.True(migrationDefinition.AutoApplicable));
        Assert.Equal(manifests.CreateManifest(contracts.GetContract(DatabaseScopes.Comercial)).ManifestHash, package.Release.LatestManifestHash);
    }

    [Fact]
    public void OfficialRuntimeGates_RecognizeComercialScope()
    {
        Assert.True(InvokeSupportedScope(typeof(ProductosServiciosSchemaBootstrapper)));
        Assert.True(InvokeSupportedScope(typeof(SchemaMigrationRunner)));
        Assert.True(InvokeSupportedScope(typeof(ProductosServiciosCompatibilityGate)));
    }

    [Fact]
    public void Preflight_IsPureValidAndExplicitlyNonExecutable()
    {
        ComercialSchemaPreflightResult result = ComercialSchemaPreflight.Evaluate();
        Assert.True(result.IsStructurallyValid);
        Assert.False(result.IsExecutable);
        Assert.Contains("runtime_registration=true", result.Evidence);
        Assert.Contains("AUTHORIZED_TENANT_SQL_CERTIFICATION_NOT_PERFORMED", result.Blockers);
        Assert.DoesNotContain("PO_SCHEMA_REVIEW_REQUIRED", result.Blockers);
        Assert.Equal(64, result.ManifestHash.Length);
        Assert.Equal(64, result.SqlHash.Length);
    }

    [Fact]
    public void HistoricalSqlFile_IsFailingTraceOnlyNotParallelDdl()
    {
        string sql = File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "../../../../checklistWs/Scripts/comercial-v1-proposal.sql"));
        Assert.Contains("OBSOLETO / NO EJECUTAR", sql);
        Assert.Contains("THROW 51189", sql);
        Assert.DoesNotContain("CREATE TABLE", sql, StringComparison.OrdinalIgnoreCase);
    }

    private static bool InvokeSupportedScope(Type type)
    {
        var method = type.GetMethod(
            "IsSupportedScope",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
        return (bool)method!.Invoke(null, new object[] { DatabaseScopes.Comercial })!;
    }
}
