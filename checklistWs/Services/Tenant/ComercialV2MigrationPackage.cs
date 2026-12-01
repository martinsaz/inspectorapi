namespace checklistWs.Services.Tenant;

/// <summary>
/// Paquete oficial de migración Comercial V1→V2. El alta 0→1 se conserva en
/// <see cref="ComercialV1MigrationPackage"/> y se ejecuta exclusivamente por el
/// bootstrapper; no forma parte del runner porque una migración registrada debe
/// partir de una versión física ya certificada.
/// </summary>
public static class ComercialV2MigrationPackage
{
    public static SchemaMigrationPackage Create(
        ISchemaManifestProvider? manifests = null,
        ISchemaContractSqlGenerator? sqlGenerator = null)
    {
        manifests ??= new SchemaManifestProvider();
        sqlGenerator ??= new SchemaProvisionSqlGenerator();
        SchemaContract source = ComercialSchemaContractFactory.GetV1Contract();
        SchemaContract target = ComercialV2SchemaContractFactory.GetV2Contract();
        SchemaManifest targetManifest = manifests.CreateManifest(target);
        string sql = BuildSql(sqlGenerator);
        SchemaMigrationDefinition v2 = new(
            ComercialV2SchemaContractFactory.MigrationId,
            ComercialSchemaContractFactory.BaselineId,
            ComercialSchemaContractFactory.Scope,
            1,
            2,
            1,
            new[] { "dbo.Usuarios.UX_Usuarios_Empresa_Id", "dbo.ComercialUsuariosCapacidades" },
            BuildPreconditions(source),
            new[]
            {
                "NO_CAPABILITY_ASSIGNMENT_OR_BUSINESS_ROW_SEED",
                "NO_USER_ROLE_PERMISSION_OR_LOGIN_MUTATION",
                "USUARIOS_TENANT_KEY_MUST_BE_CERTIFIED"
            },
            SchemaMigrationHash.Sha256(sql),
            targetManifest.ManifestHash,
            "SingleTransaction",
            "High",
            true,
            TimeSpan.FromMinutes(2),
            new[] { manifests.CreateManifest(source).ManifestHash },
            "RollbackTransactionAndRequirePhysicalReclassification",
            sql,
            target,
            source);
        return new SchemaMigrationPackage(
            new SchemaReleaseManifest(
                ComercialSchemaContractFactory.Scope,
                ComercialSchemaContractFactory.BaselineId,
                1,
                2,
                targetManifest.ManifestHash,
                new[] { ComercialV2SchemaContractFactory.MigrationId }),
            new[] { v2 });
    }

    public static string BuildSql(ISchemaContractSqlGenerator? generator = null)
    {
        generator ??= new SchemaProvisionSqlGenerator();
        SchemaContract addition = new(
            ComercialSchemaContractFactory.Scope, 2, "Comercial",
            new[] { ComercialV2SchemaContractFactory.GetCapabilityTable() },
            new[] { "COM-VTA-08 V2 ADDITION" },
            new DateTime(2026, 10, 19, 0, 0, 0, DateTimeKind.Utc));
        return $@"SET XACT_ABORT ON;
SET NOCOUNT ON;

IF OBJECT_ID(N'dbo.ComercialUsuariosCapacidades', N'U') IS NOT NULL
    THROW 51191, 'COMERCIAL_V2_TARGET_NOT_EMPTY_OR_PARTIAL', 1;

IF NOT {AsistenciaV1MigrationPackage.HasTenantCandidateKey("Usuarios")}
BEGIN
    IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Usuarios',N'U') AND name=N'UX_Usuarios_Empresa_Id')
        THROW 51193, 'COMERCIAL_V2_USUARIOS_TENANT_KEY_NAME_CONFLICT', 1;
    CREATE UNIQUE NONCLUSTERED INDEX UX_Usuarios_Empresa_Id ON dbo.Usuarios(idEmpresa,id);
END;

{string.Join(Environment.NewLine + Environment.NewLine, generator.CreateProvisioningCommands(addition))}";
    }

    public static IReadOnlyCollection<string> BuildPreconditions(SchemaContract v1) => new[]
    {
        $"SELECT CASE WHEN {string.Join(" AND ", v1.Tables.Select(x => $"OBJECT_ID(N'{x.FullName}', N'U') IS NOT NULL"))} AND OBJECT_ID(N'dbo.ComercialUsuariosCapacidades', N'U') IS NULL THEN 1 ELSE 0 END;",
        $@"SELECT CASE WHEN OBJECT_ID(N'dbo.Usuarios',N'U') IS NOT NULL
AND COL_LENGTH(N'dbo.Usuarios',N'idEmpresa') IS NOT NULL AND COL_LENGTH(N'dbo.Usuarios',N'id') IS NOT NULL
AND NOT EXISTS(SELECT 1 FROM dbo.Usuarios WHERE idEmpresa IS NULL OR id IS NULL)
AND NOT EXISTS(SELECT idEmpresa,id FROM dbo.Usuarios GROUP BY idEmpresa,id HAVING COUNT_BIG(*)>1)
AND ({AsistenciaV1MigrationPackage.HasTenantCandidateKey("Usuarios")} OR NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Usuarios',N'U') AND name=N'UX_Usuarios_Empresa_Id'))
THEN 1 ELSE 0 END;"
    };
}
