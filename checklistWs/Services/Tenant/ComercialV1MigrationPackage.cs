namespace checklistWs.Services.Tenant;

/// <summary>
/// Paquete oficial basado en los tipos de migración CheckApp. Se expone mediante
/// ProductosServiciosMigrationPackageProvider y AutoApplicable permanece false.
/// </summary>
public static class ComercialV1MigrationPackage
{
    public const string MigrationId = "COM-M20261018-V0-V1-BASE-FUNCIONAL";

    public static SchemaMigrationPackage Create(
        ISchemaManifestProvider? manifests = null,
        ISchemaContractSqlGenerator? sqlGenerator = null)
    {
        manifests ??= new SchemaManifestProvider();
        sqlGenerator ??= new SchemaProvisionSqlGenerator();
        SchemaContract target = ComercialSchemaContractFactory.GetV1Contract();
        SchemaContract source = EmptyContract();
        SchemaManifest targetManifest = manifests.CreateManifest(target);
        string sql = BuildSql(target, sqlGenerator);

        SchemaMigrationDefinition migration = new(
            MigrationId,
            ComercialSchemaContractFactory.BaselineId,
            ComercialSchemaContractFactory.Scope,
            0,
            ComercialSchemaContractFactory.Version,
            1,
            new[] { "dbo.Clientes.UX_Clientes_Empresa_Id" }
                .Concat(target.Tables.Select(table => table.FullName))
                .ToArray(),
            BuildSqlPreconditions(target),
            new[]
            {
                "EMPTY_COMERCIAL_SCOPE_ONLY",
                "NO_BUSINESS_ROW_BACKFILL",
                "NO_PERMISSION_OR_ROLE_MUTATION",
                "NO_COTIZACIONES_ENUM_MUTATION",
                "LP08_LIST_MUST_BE_ENSURED_BEFORE_PERSISTING",
                "INVENTORY_WRITES_ONLY_THROUGH_INVENTARIO_V1",
                "CLIENTES_TENANT_KEY_ADDED_ONLY_AFTER_DATA_CERTIFICATION",
                "EXTERNAL_TENANT_KEYS_MUST_BE_CERTIFIED",
                "MANUAL_PO_REVIEW_REQUIRED"
            },
            SchemaMigrationHash.Sha256(sql),
            targetManifest.ManifestHash,
            "SingleTransaction",
            "High",
            false,
            TimeSpan.FromMinutes(5),
            new[] { manifests.CreateManifest(source).ManifestHash },
            "RollbackTransactionAndRequirePhysicalReclassification",
            sql,
            target,
            source);

        return new SchemaMigrationPackage(
            new SchemaReleaseManifest(
                ComercialSchemaContractFactory.Scope,
                ComercialSchemaContractFactory.BaselineId,
                0,
                ComercialSchemaContractFactory.Version,
                targetManifest.ManifestHash,
                new[] { MigrationId }),
            new[] { migration });
    }

    public static string BuildSql(SchemaContract contract, ISchemaContractSqlGenerator? generator = null)
    {
        generator ??= new SchemaProvisionSqlGenerator();
        string[] names = contract.Tables.Select(table => $"OBJECT_ID(N'{table.FullName}', N'U') IS NOT NULL").ToArray();
        string guard = string.Join(" OR\n    ", names);
        return $@"SET XACT_ABORT ON;
SET NOCOUNT ON;

IF {guard}
    THROW 51180, 'COMERCIAL_V1_TARGET_NOT_EMPTY_OR_PARTIAL', 1;

IF NOT {HasTenantCandidateKey("Clientes")}
BEGIN
    IF EXISTS (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.Clientes', N'U')
          AND name = N'UX_Clientes_Empresa_Id'
    )
        THROW 51181, 'COMERCIAL_V1_CLIENTES_TENANT_KEY_NAME_CONFLICT', 1;

    CREATE UNIQUE NONCLUSTERED INDEX UX_Clientes_Empresa_Id
        ON dbo.Clientes(idEmpresa, id);
END;

{string.Join(Environment.NewLine + Environment.NewLine, generator.CreateProvisioningCommands(contract))}";
    }

    public static IReadOnlyCollection<string> BuildSqlPreconditions(SchemaContract contract)
    {
        string empty = string.Join(" AND ", contract.Tables.Select(table => $"OBJECT_ID(N'{table.FullName}', N'U') IS NULL"));
        string[] candidateKeyTables =
        {
            "Sucursales", "Cotizaciones", "ListaPreciosListas", "ProductosServicios",
            "ProductosServiciosVariantes", "ProductosServiciosPresentacionesVenta", "InventarioMovimientos"
        };

        return new[]
        {
            $"SELECT CASE WHEN {empty} THEN 1 ELSE 0 END;",
            $@"IF OBJECT_ID(N'dbo.Clientes',N'U') IS NULL
   OR COL_LENGTH(N'dbo.Clientes',N'idEmpresa') IS NULL
   OR COL_LENGTH(N'dbo.Clientes',N'id') IS NULL
BEGIN
    SELECT 0;
END
ELSE
BEGIN
    EXEC sys.sp_executesql N'
        SELECT CASE WHEN
            NOT EXISTS (SELECT 1 FROM dbo.Clientes WHERE idEmpresa IS NULL OR id IS NULL)
            AND NOT EXISTS (
                SELECT idEmpresa, id
                FROM dbo.Clientes
                GROUP BY idEmpresa, id
                HAVING COUNT_BIG(*) > 1
            )
            AND (
                {HasTenantCandidateKey("Clientes").Replace("'", "''")}
                OR NOT EXISTS (
                    SELECT 1 FROM sys.indexes
                    WHERE object_id=OBJECT_ID(N''dbo.Clientes'',N''U'')
                      AND name=N''UX_Clientes_Empresa_Id''
                )
            )
        THEN 1 ELSE 0 END;';
END;",
            $"SELECT CASE WHEN {string.Join(" AND ", candidateKeyTables.Select(HasTenantCandidateKey))} THEN 1 ELSE 0 END;"
        };
    }

    private static string HasTenantCandidateKey(string table) => $@"EXISTS (
SELECT 1
FROM sys.indexes i
JOIN sys.tables t ON t.object_id=i.object_id
JOIN sys.schemas s ON s.schema_id=t.schema_id
WHERE s.name=N'dbo' AND t.name=N'{table}' AND i.is_unique=1 AND i.has_filter=0
  AND 2=(SELECT COUNT(*) FROM sys.index_columns ic WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0)
  AND EXISTS (SELECT 1 FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal=1 AND c.name=N'idEmpresa')
  AND EXISTS (SELECT 1 FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal=2 AND c.name=N'id')
)";

    private static SchemaContract EmptyContract() => new(
        ComercialSchemaContractFactory.Scope,
        0,
        "Comercial",
        Array.Empty<SchemaTableContract>(),
        new[] { "COMERCIAL_EMPTY_BASELINE_CANDIDATE" },
        new DateTime(2026, 10, 18, 0, 0, 0, DateTimeKind.Utc));
}
