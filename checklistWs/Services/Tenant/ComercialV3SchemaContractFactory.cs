namespace checklistWs.Services.Tenant;

/// <summary>
/// Contrato Comercial V3 aprobado en COM-V2-01R. V1 y V2 permanecen
/// inmutables; V3 es estrictamente aditivo.
/// </summary>
public static class ComercialV3SchemaContractFactory
{
    public const int Version = 3;
    public const string MigrationId = "COM-M20261020-V2-V3-CAJAS-FORMAS-PAGO-PV";

    public static SchemaContract GetV3Contract()
    {
        SchemaContract v2 = ComercialV2SchemaContractFactory.GetV2Contract();
        IReadOnlyCollection<SchemaTableContract> tables = v2.Tables
            .Select(ExtendTable)
            .Concat(new[] { GetCashRegisterTable(), GetBranchPaymentMethodTable() })
            .ToArray();
        return new SchemaContract(
            v2.Scope,
            Version,
            v2.Product,
            tables,
            v2.Sources.Concat(new[] { "COM-V2-01R Comercial V3 frozen contract" }).ToArray(),
            new DateTime(2026, 10, 20, 0, 0, 0, DateTimeKind.Utc));
    }

    public static SchemaTableContract GetCashRegisterTable() => new(
        "dbo",
        "ComercialCajas",
        new[]
        {
            Col("id", "UNIQUEIDENTIFIER", false, def: "(NEWID())"),
            Col("idEmpresa", "UNIQUEIDENTIFIER", false),
            Col("identityKey", "UNIQUEIDENTIFIER", false, def: "(NEWID())"),
            Col("idSucursal", "UNIQUEIDENTIFIER", false),
            Col("Codigo", "NVARCHAR(40)", false, max: 40),
            Col("Nombre", "NVARCHAR(100)", false, max: 100),
            Col("Activo", "BIT", false, def: "((1))"),
            Col("FechaCreacion", "DATETIME2(0)", false, scale: 0),
            Col("FechaActualizacion", "DATETIME2(0)", false, scale: 0),
            Col("idUsuarioCreacion", "UNIQUEIDENTIFIER", true),
            Col("idUsuarioActualizacion", "UNIQUEIDENTIFIER", true)
        },
        new SchemaPrimaryKeyContract("PK_ComercialCajas", new[] { "id" }, true),
        new[]
        {
            Fk("FK_ComercialCajas_Sucursal_EmpresaId", new[] { "idEmpresa", "idSucursal" }, "Sucursales"),
            Fk("FK_ComercialCajas_UsuarioCreacion_EmpresaId", new[] { "idEmpresa", "idUsuarioCreacion" }, "Usuarios"),
            Fk("FK_ComercialCajas_UsuarioActualizacion_EmpresaId", new[] { "idEmpresa", "idUsuarioActualizacion" }, "Usuarios")
        },
        new[]
        {
            Unique("UX_ComercialCajas_Empresa_Id", "idEmpresa", "id"),
            Unique("UX_ComercialCajas_Empresa_IdentityKey", "idEmpresa", "identityKey"),
            Unique("UX_ComercialCajas_Empresa_Sucursal_Id", "idEmpresa", "idSucursal", "id"),
            Unique("UX_ComercialCajas_Empresa_Sucursal_Codigo", "idEmpresa", "idSucursal", "Codigo")
        },
        new[]
        {
            new SchemaCheckContract("CK_ComercialCajas_Codigo", "CHECK (LEN(LTRIM(RTRIM(Codigo))) > 0)"),
            new SchemaCheckContract("CK_ComercialCajas_Nombre", "CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)")
        },
        new[]
        {
            UniqueIndex("UX_ComercialCajas_Empresa_Id", "idEmpresa", "id"),
            UniqueIndex("UX_ComercialCajas_Empresa_IdentityKey", "idEmpresa", "identityKey"),
            UniqueIndex("UX_ComercialCajas_Empresa_Sucursal_Id", "idEmpresa", "idSucursal", "id"),
            UniqueIndex("UX_ComercialCajas_Empresa_Sucursal_Codigo", "idEmpresa", "idSucursal", "Codigo"),
            Index("IX_ComercialCajas_Empresa_Sucursal_Activo_Nombre", "idEmpresa", "idSucursal", "Activo", "Nombre")
        });

    public static SchemaTableContract GetBranchPaymentMethodTable() => new(
        "dbo",
        "ComercialFormasPagoSucursales",
        new[]
        {
            Col("id", "UNIQUEIDENTIFIER", false, def: "(NEWID())"),
            Col("idEmpresa", "UNIQUEIDENTIFIER", false),
            Col("identityKey", "UNIQUEIDENTIFIER", false, def: "(NEWID())"),
            Col("idSucursal", "UNIQUEIDENTIFIER", false),
            Col("idFormaPago", "UNIQUEIDENTIFIER", false),
            Col("Disponible", "BIT", false, def: "((0))"),
            Col("ClaveFiscal", "NVARCHAR(10)", true, max: 10),
            Col("MetodoFiscal", "NVARCHAR(10)", true, max: 10),
            Col("idUsuarioCreacion", "UNIQUEIDENTIFIER", true),
            Col("idUsuarioActualizacion", "UNIQUEIDENTIFIER", true),
            Col("FechaCreacion", "DATETIME2(0)", false, scale: 0),
            Col("FechaActualizacion", "DATETIME2(0)", false, scale: 0)
        },
        new SchemaPrimaryKeyContract("PK_ComercialFormasPagoSucursales", new[] { "id" }, true),
        new[]
        {
            Fk("FK_ComercialFormaPagoSucursal_Sucursal_EmpresaId", new[] { "idEmpresa", "idSucursal" }, "Sucursales"),
            Fk("FK_ComercialFormaPagoSucursal_Forma_EmpresaId", new[] { "idEmpresa", "idFormaPago" }, "ComercialFormasPago"),
            Fk("FK_ComercialFormaPagoSucursal_UsuarioCreacion_EmpresaId", new[] { "idEmpresa", "idUsuarioCreacion" }, "Usuarios"),
            Fk("FK_ComercialFormaPagoSucursal_UsuarioActualizacion_EmpresaId", new[] { "idEmpresa", "idUsuarioActualizacion" }, "Usuarios")
        },
        new[]
        {
            Unique("UX_ComercialFormaPagoSucursal_Empresa_Id", "idEmpresa", "id"),
            Unique("UX_ComercialFormaPagoSucursal_Empresa_IdentityKey", "idEmpresa", "identityKey"),
            Unique("UX_ComercialFormaPagoSucursal_Empresa_Sucursal_Forma", "idEmpresa", "idSucursal", "idFormaPago")
        },
        new[]
        {
            new SchemaCheckContract("CK_ComercialFormaPagoSucursal_ClaveFiscal", "CHECK (ClaveFiscal IS NULL OR LEN(LTRIM(RTRIM(ClaveFiscal))) > 0)"),
            new SchemaCheckContract("CK_ComercialFormaPagoSucursal_MetodoFiscal", "CHECK (MetodoFiscal IS NULL OR LEN(LTRIM(RTRIM(MetodoFiscal))) > 0)")
        },
        new[]
        {
            UniqueIndex("UX_ComercialFormaPagoSucursal_Empresa_Id", "idEmpresa", "id"),
            UniqueIndex("UX_ComercialFormaPagoSucursal_Empresa_IdentityKey", "idEmpresa", "identityKey"),
            UniqueIndex("UX_ComercialFormaPagoSucursal_Empresa_Sucursal_Forma", "idEmpresa", "idSucursal", "idFormaPago"),
            Index("IX_ComercialFormaPagoSucursal_Empresa_Sucursal_Disponible", "idEmpresa", "idSucursal", "Disponible", "idFormaPago")
        });

    private static SchemaTableContract ExtendTable(SchemaTableContract table) => table.Name switch
    {
        "ComercialFormasPago" => Add(
            table,
            columns: ActorColumns(),
            foreignKeys: ActorForeignKeys("ComercialFormasPago")),
        "ComercialSucursalesConfiguracion" => Add(
            table,
            columns: ActorColumns(),
            foreignKeys: ActorForeignKeys("ComercialSucursalConfig")),
        "VentasPagos" => Add(
            table,
            columns: new[]
            {
                Col("ClaveFiscalSnapshot", "NVARCHAR(10)", true, max: 10),
                Col("MetodoFiscalSnapshot", "NVARCHAR(10)", true, max: 10)
            },
            checks: new[]
            {
                new SchemaCheckContract("CK_VentaPagos_ClaveFiscalSnapshot", "CHECK (ClaveFiscalSnapshot IS NULL OR LEN(LTRIM(RTRIM(ClaveFiscalSnapshot))) > 0)"),
                new SchemaCheckContract("CK_VentaPagos_MetodoFiscalSnapshot", "CHECK (MetodoFiscalSnapshot IS NULL OR LEN(LTRIM(RTRIM(MetodoFiscalSnapshot))) > 0)")
            }),
        "PedidosClientes" => AddCashRegisterReference(table, "idSucursal", "FK_Pedidos_Caja_EmpresaSucursalId", "IX_Pedidos_Empresa_Sucursal_Caja"),
        "Ventas" => AddCashRegisterReference(table, "idSucursal", "FK_Ventas_Caja_EmpresaSucursalId", "IX_Ventas_Empresa_Sucursal_Caja"),
        "Devoluciones" => AddCashRegisterReference(table, "idSucursalOperacion", "FK_Devoluciones_Caja_EmpresaSucursalId", "IX_Devoluciones_Empresa_SucursalOperacion_Caja"),
        _ => table
    };

    private static SchemaTableContract AddCashRegisterReference(
        SchemaTableContract table,
        string branchColumn,
        string foreignKeyName,
        string indexName) => Add(
            table,
            columns: new[] { Col("idCaja", "UNIQUEIDENTIFIER", true) },
            foreignKeys: new[]
            {
                new SchemaForeignKeyContract(
                    foreignKeyName,
                    new[] { "idEmpresa", branchColumn, "idCaja" },
                    "dbo",
                    "ComercialCajas",
                    new[] { "idEmpresa", "idSucursal", "id" })
            },
            indexes: new[] { Index(indexName, "idEmpresa", branchColumn, "idCaja") });

    private static SchemaTableContract Add(
        SchemaTableContract table,
        IReadOnlyCollection<SchemaColumnContract>? columns = null,
        IReadOnlyCollection<SchemaForeignKeyContract>? foreignKeys = null,
        IReadOnlyCollection<SchemaCheckContract>? checks = null,
        IReadOnlyCollection<SchemaIndexContract>? indexes = null) => table with
    {
        Columns = table.Columns.Concat(columns ?? Array.Empty<SchemaColumnContract>()).ToArray(),
        ForeignKeys = table.ForeignKeys.Concat(foreignKeys ?? Array.Empty<SchemaForeignKeyContract>()).ToArray(),
        CheckConstraints = table.CheckConstraints.Concat(checks ?? Array.Empty<SchemaCheckContract>()).ToArray(),
        Indexes = table.Indexes.Concat(indexes ?? Array.Empty<SchemaIndexContract>()).ToArray()
    };

    private static IReadOnlyCollection<SchemaColumnContract> ActorColumns() => new[]
    {
        Col("idUsuarioCreacion", "UNIQUEIDENTIFIER", true),
        Col("idUsuarioActualizacion", "UNIQUEIDENTIFIER", true)
    };

    private static IReadOnlyCollection<SchemaForeignKeyContract> ActorForeignKeys(string prefix) => new[]
    {
        Fk($"FK_{prefix}_UsuarioCreacion_EmpresaId", new[] { "idEmpresa", "idUsuarioCreacion" }, "Usuarios"),
        Fk($"FK_{prefix}_UsuarioActualizacion_EmpresaId", new[] { "idEmpresa", "idUsuarioActualizacion" }, "Usuarios")
    };

    private static SchemaColumnContract Col(
        string name,
        string type,
        bool nullable,
        int? max = null,
        byte? precision = null,
        int? scale = null,
        string? def = null) => new(name, type, max, precision, scale, nullable, def, false, false, null);

    private static SchemaForeignKeyContract Fk(string name, string[] columns, string table) =>
        new(name, columns, "dbo", table, new[] { "idEmpresa", "id" });

    private static SchemaUniqueContract Unique(string name, params string[] columns) => new(name, columns, null);

    private static SchemaIndexContract UniqueIndex(string name, params string[] columns) =>
        new(name, true, false, columns.Select(column => new SchemaIndexColumnContract(column, false)).ToArray(), Array.Empty<string>(), null);

    private static SchemaIndexContract Index(string name, params string[] columns) =>
        new(name, false, false, columns.Select(column => new SchemaIndexColumnContract(column, false)).ToArray(), Array.Empty<string>(), null);
}
