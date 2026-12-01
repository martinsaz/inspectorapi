namespace checklistWs.Services.Tenant;

/// <summary>
/// Contrato aditivo de asistencia CheckApp. La identidad laboral continúa siendo
/// dbo.Usuarios; este scope sólo conserva movimientos append-only de presencia.
/// </summary>
public static class AsistenciaSchemaContractFactory
{
    public const string Scope = "Asistencia";
    public const int Version = 1;
    public const string BaselineId = "ASIS-B20261019";

    public static SchemaContract GetV1Contract() => new(
        Scope,
        Version,
        "Asistencia",
        new[] { Movimientos() },
        new[]
        {
            "CheckApp Usuarios",
            "CheckApp Sucursales",
            "COM-VTA-08 capacidad comercial y asistencia"
        },
        new DateTime(2026, 10, 19, 0, 0, 0, DateTimeKind.Utc));

    private static SchemaTableContract Movimientos() => new(
        "dbo",
        "UsuariosAsistenciaMovimientos",
        new[]
        {
            Col("id", "UNIQUEIDENTIFIER", false, def: "(NEWID())"),
            Col("idEmpresa", "UNIQUEIDENTIFIER", false),
            Col("identityKey", "UNIQUEIDENTIFIER", false, def: "(NEWID())"),
            Col("idUsuario", "UNIQUEIDENTIFIER", false),
            Col("idSucursal", "UNIQUEIDENTIFIER", false),
            Col("TipoMovimiento", "TINYINT", false),
            Col("FechaHoraUtc", "DATETIME2(0)", false, scale: 0),
            Col("FechaNegocioLocal", "DATE", false),
            Col("Origen", "TINYINT", false),
            Col("idUsuarioRegistrador", "UNIQUEIDENTIFIER", false),
            Col("idUsuarioAutorizador", "UNIQUEIDENTIFIER", true),
            Col("OperationKey", "NVARCHAR(120)", false, max: 120),
            Col("FechaCreacionUtc", "DATETIME2(0)", false, scale: 0, def: "(SYSUTCDATETIME())")
        },
        new SchemaPrimaryKeyContract("PK_UsuariosAsistenciaMovimientos", new[] { "id" }, true),
        new[]
        {
            Fk("FK_UsuariosAsistencia_Usuario_EmpresaId", new[] { "idEmpresa", "idUsuario" }, "Usuarios"),
            Fk("FK_UsuariosAsistencia_Sucursal_EmpresaId", new[] { "idEmpresa", "idSucursal" }, "Sucursales"),
            Fk("FK_UsuariosAsistencia_Registrador_EmpresaId", new[] { "idEmpresa", "idUsuarioRegistrador" }, "Usuarios"),
            Fk("FK_UsuariosAsistencia_Autorizador_EmpresaId", new[] { "idEmpresa", "idUsuarioAutorizador" }, "Usuarios")
        },
        new[]
        {
            Unique("UX_UsuariosAsistencia_Empresa_Id", "idEmpresa", "id"),
            Unique("UX_UsuariosAsistencia_Empresa_IdentityKey", "idEmpresa", "identityKey"),
            Unique("UX_UsuariosAsistencia_Empresa_OperationKey", "idEmpresa", "OperationKey")
        },
        new[]
        {
            new SchemaCheckContract("CK_UsuariosAsistencia_Tipo", "CHECK (TipoMovimiento IN (1, 2))"),
            new SchemaCheckContract("CK_UsuariosAsistencia_Origen", "CHECK (Origen IN (1, 2))"),
            new SchemaCheckContract("CK_UsuariosAsistencia_OperationKey", "CHECK (LEN(LTRIM(RTRIM(OperationKey))) > 0)")
        },
        new[]
        {
            UniqueIndex("UX_UsuariosAsistencia_Empresa_Id", "idEmpresa", "id"),
            UniqueIndex("UX_UsuariosAsistencia_Empresa_IdentityKey", "idEmpresa", "identityKey"),
            UniqueIndex("UX_UsuariosAsistencia_Empresa_OperationKey", "idEmpresa", "OperationKey"),
            Index("IX_UsuariosAsistencia_Empresa_Usuario_Dia_Fecha",
                new[] { Key("idEmpresa"), Key("idUsuario"), Key("FechaNegocioLocal"), Key("FechaHoraUtc", true), Key("id", true) },
                new[] { "idSucursal", "TipoMovimiento" }),
            Index("IX_UsuariosAsistencia_Empresa_Sucursal_Dia_Fecha",
                new[] { Key("idEmpresa"), Key("idSucursal"), Key("FechaNegocioLocal"), Key("FechaHoraUtc", true), Key("idUsuario") },
                new[] { "TipoMovimiento" })
        });

    private static SchemaColumnContract Col(string name, string type, bool nullable, int? max = null, byte? precision = null, int? scale = null, string? def = null)
        => new(name, type, max, precision, scale, nullable, def, false, false, null);
    private static SchemaForeignKeyContract Fk(string name, string[] columns, string table)
        => new(name, columns, "dbo", table, new[] { "idEmpresa", "id" });
    private static SchemaUniqueContract Unique(string name, params string[] columns) => new(name, columns, null);
    private static SchemaIndexColumnContract Key(string name, bool descending = false) => new(name, descending);
    private static SchemaIndexContract UniqueIndex(string name, params string[] columns)
        => new(name, true, false, columns.Select(column => Key(column)).ToArray(), Array.Empty<string>(), null);
    private static SchemaIndexContract Index(string name, SchemaIndexColumnContract[] keys, string[] includes)
        => new(name, false, false, keys, includes, null);
}
