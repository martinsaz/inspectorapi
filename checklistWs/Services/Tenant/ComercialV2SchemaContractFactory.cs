namespace checklistWs.Services.Tenant;

/// <summary>
/// Extensión aditiva del contrato Comercial V1. V1 nunca se reescribe.
/// </summary>
public static class ComercialV2SchemaContractFactory
{
    public const int Version = 2;
    public const string MigrationId = "COM-M20261019-V1-V2-USUARIO-CAPACIDAD";

    public static SchemaContract GetV2Contract()
    {
        SchemaContract v1 = ComercialSchemaContractFactory.GetV1Contract();
        return new SchemaContract(
            v1.Scope,
            Version,
            v1.Product,
            v1.Tables.Concat(new[] { GetCapabilityTable() }).ToArray(),
            v1.Sources.Concat(new[] { "COM-VTA-08 capacidad VENDEDOR por Usuario" }).ToArray(),
            new DateTime(2026, 10, 19, 0, 0, 0, DateTimeKind.Utc));
    }

    public static SchemaTableContract GetCapabilityTable() => new(
        "dbo",
        "ComercialUsuariosCapacidades",
        new[]
        {
            Col("id", "UNIQUEIDENTIFIER", false, def: "(NEWID())"),
            Col("idEmpresa", "UNIQUEIDENTIFIER", false),
            Col("identityKey", "UNIQUEIDENTIFIER", false, def: "(NEWID())"),
            Col("idUsuario", "UNIQUEIDENTIFIER", false),
            Col("Capacidad", "TINYINT", false),
            Col("Activo", "BIT", false, def: "((1))"),
            Col("VigenteDesdeUtc", "DATETIME2(0)", false, scale: 0, def: "(SYSUTCDATETIME())"),
            Col("VigenteHastaUtc", "DATETIME2(0)", true, scale: 0),
            Col("idUsuarioRegistro", "UNIQUEIDENTIFIER", false),
            Col("FechaCreacionUtc", "DATETIME2(0)", false, scale: 0, def: "(SYSUTCDATETIME())"),
            Col("FechaActualizacionUtc", "DATETIME2(0)", false, scale: 0, def: "(SYSUTCDATETIME())")
        },
        new SchemaPrimaryKeyContract("PK_ComercialUsuariosCapacidades", new[] { "id" }, true),
        new[]
        {
            Fk("FK_ComercialUsuarioCap_Usuario_EmpresaId", new[] { "idEmpresa", "idUsuario" }),
            Fk("FK_ComercialUsuarioCap_Registrador_EmpresaId", new[] { "idEmpresa", "idUsuarioRegistro" })
        },
        new[]
        {
            Unique("UX_ComercialUsuarioCap_Empresa_Id", "idEmpresa", "id"),
            Unique("UX_ComercialUsuarioCap_Empresa_IdentityKey", "idEmpresa", "identityKey"),
            Unique("UX_ComercialUsuarioCap_Empresa_Usuario_Capacidad", "idEmpresa", "idUsuario", "Capacidad")
        },
        new[]
        {
            new SchemaCheckContract("CK_ComercialUsuarioCap_Capacidad", "CHECK (Capacidad IN (1))"),
            new SchemaCheckContract("CK_ComercialUsuarioCap_Vigencia", "CHECK (VigenteHastaUtc IS NULL OR VigenteHastaUtc >= VigenteDesdeUtc)")
        },
        new[]
        {
            UniqueIndex("UX_ComercialUsuarioCap_Empresa_Id", "idEmpresa", "id"),
            UniqueIndex("UX_ComercialUsuarioCap_Empresa_IdentityKey", "idEmpresa", "identityKey"),
            UniqueIndex("UX_ComercialUsuarioCap_Empresa_Usuario_Capacidad", "idEmpresa", "idUsuario", "Capacidad"),
            Index("IX_ComercialUsuarioCap_Empresa_Capacidad_Activo", new[] { "idEmpresa", "Capacidad", "Activo", "idUsuario" }, new[] { "VigenteDesdeUtc", "VigenteHastaUtc" }),
            Index("IX_ComercialUsuarioCap_Empresa_Usuario_Activo", new[] { "idEmpresa", "idUsuario", "Activo" }, new[] { "Capacidad", "VigenteDesdeUtc", "VigenteHastaUtc" })
        });

    private static SchemaColumnContract Col(string name, string type, bool nullable, int? max = null, byte? precision = null, int? scale = null, string? def = null)
        => new(name, type, max, precision, scale, nullable, def, false, false, null);
    private static SchemaForeignKeyContract Fk(string name, string[] columns)
        => new(name, columns, "dbo", "Usuarios", new[] { "idEmpresa", "id" });
    private static SchemaUniqueContract Unique(string name, params string[] columns) => new(name, columns, null);
    private static SchemaIndexContract UniqueIndex(string name, params string[] columns)
        => new(name, true, false, columns.Select(x => new SchemaIndexColumnContract(x, false)).ToArray(), Array.Empty<string>(), null);
    private static SchemaIndexContract Index(string name, string[] columns, string[] includes)
        => new(name, false, false, columns.Select(x => new SchemaIndexColumnContract(x, false)).ToArray(), includes, null);
}
