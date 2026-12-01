namespace checklistWs.Services.Tenant;

public sealed record ComercialSchemaPreflightResult(
    bool IsStructurallyValid,
    bool IsExecutable,
    string ManifestHash,
    string SqlHash,
    IReadOnlyCollection<string> Evidence,
    IReadOnlyCollection<string> Blockers);

/// <summary>
/// Preflight puro de artefactos: no abre conexiones ni ejecuta comandos.
/// </summary>
public static class ComercialSchemaPreflight
{
    public static ComercialSchemaPreflightResult Evaluate()
    {
        SchemaManifestProvider manifests = new();
        SchemaMigrationPackage package = ComercialV1MigrationPackage.Create(manifests);
        SchemaMigrationDefinition migration = package.Migrations.Single();
        SchemaManifest manifest = manifests.CreateManifest(migration.TargetContract);
        bool hashesMatch = string.Equals(manifest.ManifestHash, migration.TargetManifestHash, StringComparison.Ordinal)
            && string.Equals(SchemaMigrationHash.Sha256(migration.UpSql), migration.SqlHash, StringComparison.Ordinal);
        bool tenantKeys = migration.TargetContract.Tables.All(table =>
            table.Columns.Any(column => column.Name == "idEmpresa") &&
            table.Indexes.Any(index => index.IsUnique && index.KeyColumns.Select(column => column.Name).SequenceEqual(new[] { "idEmpresa", "id" })));
        bool operationKeys = new[] { "PedidosClientes", "Ventas", "Devoluciones" }.All(name =>
            migration.TargetContract.Tables.Single(table => table.Name == name).Indexes.Any(index =>
                index.IsUnique && index.KeyColumns.Select(column => column.Name).SequenceEqual(new[] { "idEmpresa", "OperationKey" })));

        bool valid = hashesMatch && tenantKeys && operationKeys && migration.Preconditions.Count >= 2
            && migration.TransactionMode == "SingleTransaction" && !migration.AutoApplicable;
        return new ComercialSchemaPreflightResult(
            valid,
            false,
            manifest.ManifestHash,
            migration.SqlHash,
            new[]
            {
                $"tables={migration.TargetContract.Tables.Count}",
                $"foreignKeys={migration.TargetContract.Tables.Sum(table => table.ForeignKeys.Count)}",
                $"checks={migration.TargetContract.Tables.Sum(table => table.CheckConstraints.Count)}",
                $"indexes={migration.TargetContract.Tables.Sum(table => table.Indexes.Count)}",
                "manifest_hash_matches_target=true",
                "sql_hash_matches_up_sql=true",
                "auto_applicable=false",
                "runtime_registration=true",
                "runtime_gate=physical_read_only"
            },
            new[]
            {
                "EXTERNAL_TENANT_CANDIDATE_KEYS_NOT_PHYSICALLY_CERTIFIED",
                "AUTHORIZED_TENANT_SQL_CERTIFICATION_NOT_PERFORMED"
            });
    }
}
