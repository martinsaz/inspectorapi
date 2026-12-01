namespace checklistWs.Services.Tenant;

/// <summary>
/// Paquete oficial 0→1 registrado en el ciclo CheckApp; nunca se autoaplica.
/// </summary>
public static class AsistenciaV1MigrationPackage
{
    public const string MigrationId = "ASIS-M20261019-V0-V1-MOVIMIENTOS";

    public static SchemaMigrationPackage Create(
        ISchemaManifestProvider? manifests = null,
        ISchemaContractSqlGenerator? sqlGenerator = null)
    {
        manifests ??= new SchemaManifestProvider();
        sqlGenerator ??= new SchemaProvisionSqlGenerator();
        SchemaContract source = EmptyContract();
        SchemaContract target = AsistenciaSchemaContractFactory.GetV1Contract();
        SchemaManifest manifest = manifests.CreateManifest(target);
        string sql = BuildSql(target, sqlGenerator);
        SchemaMigrationDefinition migration = new(
            MigrationId,
            AsistenciaSchemaContractFactory.BaselineId,
            AsistenciaSchemaContractFactory.Scope,
            0,
            1,
            1,
            new[] { "dbo.Usuarios.UX_Usuarios_Empresa_Id" }.Concat(target.Tables.Select(x => x.FullName)).ToArray(),
            BuildPreconditions(),
            new[]
            {
                "NO_BUSINESS_ROW_BACKFILL",
                "NO_USER_ROLE_PERMISSION_OR_LOGIN_MUTATION",
                "USUARIOS_AND_SUCURSALES_TENANT_KEYS_MUST_BE_CERTIFIED"
            },
            SchemaMigrationHash.Sha256(sql),
            manifest.ManifestHash,
            "SingleTransaction",
            "High",
            false,
            TimeSpan.FromMinutes(2),
            new[] { manifests.CreateManifest(source).ManifestHash },
            "RollbackTransactionAndRequirePhysicalReclassification",
            sql,
            target,
            source);
        return new SchemaMigrationPackage(
            new SchemaReleaseManifest(AsistenciaSchemaContractFactory.Scope, AsistenciaSchemaContractFactory.BaselineId, 0, 1, manifest.ManifestHash, new[] { MigrationId }),
            new[] { migration });
    }

    public static string BuildSql(SchemaContract contract, ISchemaContractSqlGenerator? generator = null)
    {
        generator ??= new SchemaProvisionSqlGenerator();
        return $@"SET XACT_ABORT ON;
SET NOCOUNT ON;

IF OBJECT_ID(N'dbo.UsuariosAsistenciaMovimientos', N'U') IS NOT NULL
    THROW 51190, 'ASISTENCIA_V1_TARGET_NOT_EMPTY_OR_PARTIAL', 1;

IF NOT {HasTenantCandidateKey("Usuarios")}
BEGIN
    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Usuarios',N'U') AND name=N'UX_Usuarios_Empresa_Id')
        THROW 51192, 'ASISTENCIA_V1_USUARIOS_TENANT_KEY_NAME_CONFLICT', 1;
    CREATE UNIQUE NONCLUSTERED INDEX UX_Usuarios_Empresa_Id ON dbo.Usuarios(idEmpresa,id);
END;

{string.Join(Environment.NewLine + Environment.NewLine, generator.CreateProvisioningCommands(contract))}";
    }

    public static IReadOnlyCollection<string> BuildPreconditions() => new[]
    {
        "SELECT CASE WHEN OBJECT_ID(N'dbo.UsuariosAsistenciaMovimientos', N'U') IS NULL THEN 1 ELSE 0 END;",
        $@"SELECT CASE WHEN OBJECT_ID(N'dbo.Usuarios',N'U') IS NOT NULL
AND COL_LENGTH(N'dbo.Usuarios',N'idEmpresa') IS NOT NULL AND COL_LENGTH(N'dbo.Usuarios',N'id') IS NOT NULL
AND NOT EXISTS(SELECT 1 FROM dbo.Usuarios WHERE idEmpresa IS NULL OR id IS NULL)
AND NOT EXISTS(SELECT idEmpresa,id FROM dbo.Usuarios GROUP BY idEmpresa,id HAVING COUNT_BIG(*)>1)
AND ({HasTenantCandidateKey("Usuarios")} OR NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Usuarios',N'U') AND name=N'UX_Usuarios_Empresa_Id'))
AND {HasTenantCandidateKey("Sucursales")} THEN 1 ELSE 0 END;"
    };

    internal static string HasTenantCandidateKey(string table) => $@"EXISTS (
SELECT 1 FROM sys.indexes i
JOIN sys.tables t ON t.object_id=i.object_id
JOIN sys.schemas s ON s.schema_id=t.schema_id
WHERE s.name=N'dbo' AND t.name=N'{table}' AND i.is_unique=1 AND i.has_filter=0
  AND 2=(SELECT COUNT(*) FROM sys.index_columns ic WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0)
  AND EXISTS (SELECT 1 FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal=1 AND c.name=N'idEmpresa')
  AND EXISTS (SELECT 1 FROM sys.index_columns ic JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal=2 AND c.name=N'id'))";

    private static SchemaContract EmptyContract() => new(
        AsistenciaSchemaContractFactory.Scope, 0, "Asistencia", Array.Empty<SchemaTableContract>(),
        new[] { "ASISTENCIA_EMPTY_BASELINE" }, new DateTime(2026, 10, 19, 0, 0, 0, DateTimeKind.Utc));
}
