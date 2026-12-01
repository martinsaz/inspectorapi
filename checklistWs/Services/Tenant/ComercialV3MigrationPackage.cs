namespace checklistWs.Services.Tenant;

/// <summary>Migración oficial y aditiva Comercial V2→V3.</summary>
public static class ComercialV3MigrationPackage
{
    public static SchemaMigrationPackage Create(
        ISchemaManifestProvider? manifests = null,
        ISchemaContractSqlGenerator? sqlGenerator = null)
    {
        manifests ??= new SchemaManifestProvider();
        sqlGenerator ??= new SchemaProvisionSqlGenerator();
        SchemaMigrationPackage v2Package = ComercialV2MigrationPackage.Create(manifests, sqlGenerator);
        SchemaContract source = ComercialV2SchemaContractFactory.GetV2Contract();
        SchemaContract target = ComercialV3SchemaContractFactory.GetV3Contract();
        SchemaManifest targetManifest = manifests.CreateManifest(target);
        string sql = BuildSql(sqlGenerator);
        SchemaMigrationDefinition v3 = new(
            ComercialV3SchemaContractFactory.MigrationId,
            ComercialSchemaContractFactory.BaselineId,
            ComercialSchemaContractFactory.Scope,
            ComercialV2SchemaContractFactory.Version,
            ComercialV3SchemaContractFactory.Version,
            2,
            new[]
            {
                "dbo.ComercialCajas",
                "dbo.ComercialFormasPagoSucursales",
                "dbo.ComercialFormasPago.idUsuarioCreacion",
                "dbo.ComercialFormasPago.idUsuarioActualizacion",
                "dbo.ComercialSucursalesConfiguracion.idUsuarioCreacion",
                "dbo.ComercialSucursalesConfiguracion.idUsuarioActualizacion",
                "dbo.VentasPagos.ClaveFiscalSnapshot",
                "dbo.VentasPagos.MetodoFiscalSnapshot",
                "dbo.PedidosClientes.idCaja",
                "dbo.Ventas.idCaja",
                "dbo.Devoluciones.idCaja"
            },
            BuildPreconditions(source),
            new[]
            {
                "NO_BUSINESS_ROW_BACKFILL",
                "NO_CASH_REGISTER_OR_BRANCH_PAYMENT_SEED",
                "PRESERVE_HISTORICAL_CAJA_CODIGO",
                "PRESERVE_HISTORICAL_ID_CAJA_NULL",
                "NO_HISTORICAL_ACTOR_OR_FISCAL_SNAPSHOT_RECONSTRUCTION",
                "NO_USER_ROLE_PERMISSION_OR_LOGIN_MUTATION",
                "USUARIOS_AND_SUCURSALES_TENANT_KEYS_MUST_BE_CERTIFIED"
            },
            SchemaMigrationHash.Sha256(sql),
            targetManifest.ManifestHash,
            "SingleTransaction",
            "High",
            true,
            TimeSpan.FromMinutes(3),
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
                ComercialV3SchemaContractFactory.Version,
                targetManifest.ManifestHash,
                new[]
                {
                    ComercialV2SchemaContractFactory.MigrationId,
                    ComercialV3SchemaContractFactory.MigrationId
                }),
            v2Package.Migrations.Concat(new[] { v3 }).ToArray());
    }

    public static string BuildSql(ISchemaContractSqlGenerator? generator = null)
    {
        generator ??= new SchemaProvisionSqlGenerator();
        SchemaContract additions = new(
            ComercialSchemaContractFactory.Scope,
            ComercialV3SchemaContractFactory.Version,
            "Comercial",
            new[]
            {
                ComercialV3SchemaContractFactory.GetCashRegisterTable(),
                ComercialV3SchemaContractFactory.GetBranchPaymentMethodTable()
            },
            new[] { "COM-V2-01R V3 ADDITIONS" },
            new DateTime(2026, 10, 20, 0, 0, 0, DateTimeKind.Utc));

        return $@"SET XACT_ABORT ON;
SET NOCOUNT ON;

IF OBJECT_ID(N'dbo.ComercialCajas', N'U') IS NOT NULL
 OR OBJECT_ID(N'dbo.ComercialFormasPagoSucursales', N'U') IS NOT NULL
 OR COL_LENGTH(N'dbo.ComercialFormasPago', N'idUsuarioCreacion') IS NOT NULL
 OR COL_LENGTH(N'dbo.ComercialFormasPago', N'idUsuarioActualizacion') IS NOT NULL
 OR COL_LENGTH(N'dbo.ComercialSucursalesConfiguracion', N'idUsuarioCreacion') IS NOT NULL
 OR COL_LENGTH(N'dbo.ComercialSucursalesConfiguracion', N'idUsuarioActualizacion') IS NOT NULL
 OR COL_LENGTH(N'dbo.VentasPagos', N'ClaveFiscalSnapshot') IS NOT NULL
 OR COL_LENGTH(N'dbo.VentasPagos', N'MetodoFiscalSnapshot') IS NOT NULL
 OR COL_LENGTH(N'dbo.PedidosClientes', N'idCaja') IS NOT NULL
 OR COL_LENGTH(N'dbo.Ventas', N'idCaja') IS NOT NULL
 OR COL_LENGTH(N'dbo.Devoluciones', N'idCaja') IS NOT NULL
    THROW 51200, 'COMERCIAL_V3_TARGET_NOT_EMPTY_OR_PARTIAL', 1;

IF NOT {AsistenciaV1MigrationPackage.HasTenantCandidateKey("Usuarios")}
 OR NOT {AsistenciaV1MigrationPackage.HasTenantCandidateKey("Sucursales")}
    THROW 51201, 'COMERCIAL_V3_EXTERNAL_TENANT_KEY_MISSING', 1;

{string.Join(Environment.NewLine + Environment.NewLine, generator.CreateProvisioningCommands(additions))}

EXEC sys.sp_executesql N'ALTER TABLE dbo.ComercialFormasPago ADD
    idUsuarioCreacion UNIQUEIDENTIFIER NULL,
    idUsuarioActualizacion UNIQUEIDENTIFIER NULL;
ALTER TABLE dbo.ComercialSucursalesConfiguracion ADD
    idUsuarioCreacion UNIQUEIDENTIFIER NULL,
    idUsuarioActualizacion UNIQUEIDENTIFIER NULL;
ALTER TABLE dbo.VentasPagos ADD
    ClaveFiscalSnapshot NVARCHAR(10) NULL,
    MetodoFiscalSnapshot NVARCHAR(10) NULL;
ALTER TABLE dbo.PedidosClientes ADD idCaja UNIQUEIDENTIFIER NULL;
ALTER TABLE dbo.Ventas ADD idCaja UNIQUEIDENTIFIER NULL;
ALTER TABLE dbo.Devoluciones ADD idCaja UNIQUEIDENTIFIER NULL;';

-- SQL Server compila referencias a columnas antes de ejecutar ALTER ADD en el
-- mismo batch. Esta fase separada mantiene todo dentro de SingleTransaction.
EXEC sys.sp_executesql N'ALTER TABLE dbo.ComercialFormasPago WITH CHECK ADD CONSTRAINT FK_ComercialFormasPago_UsuarioCreacion_EmpresaId
    FOREIGN KEY(idEmpresa,idUsuarioCreacion) REFERENCES dbo.Usuarios(idEmpresa,id);
ALTER TABLE dbo.ComercialFormasPago WITH CHECK ADD CONSTRAINT FK_ComercialFormasPago_UsuarioActualizacion_EmpresaId
    FOREIGN KEY(idEmpresa,idUsuarioActualizacion) REFERENCES dbo.Usuarios(idEmpresa,id);

ALTER TABLE dbo.ComercialSucursalesConfiguracion WITH CHECK ADD CONSTRAINT FK_ComercialSucursalConfig_UsuarioCreacion_EmpresaId
    FOREIGN KEY(idEmpresa,idUsuarioCreacion) REFERENCES dbo.Usuarios(idEmpresa,id);
ALTER TABLE dbo.ComercialSucursalesConfiguracion WITH CHECK ADD CONSTRAINT FK_ComercialSucursalConfig_UsuarioActualizacion_EmpresaId
    FOREIGN KEY(idEmpresa,idUsuarioActualizacion) REFERENCES dbo.Usuarios(idEmpresa,id);

ALTER TABLE dbo.VentasPagos WITH CHECK ADD CONSTRAINT CK_VentaPagos_ClaveFiscalSnapshot
    CHECK (ClaveFiscalSnapshot IS NULL OR LEN(LTRIM(RTRIM(ClaveFiscalSnapshot))) > 0);
ALTER TABLE dbo.VentasPagos WITH CHECK ADD CONSTRAINT CK_VentaPagos_MetodoFiscalSnapshot
    CHECK (MetodoFiscalSnapshot IS NULL OR LEN(LTRIM(RTRIM(MetodoFiscalSnapshot))) > 0);

ALTER TABLE dbo.PedidosClientes WITH CHECK ADD CONSTRAINT FK_Pedidos_Caja_EmpresaSucursalId
    FOREIGN KEY(idEmpresa,idSucursal,idCaja) REFERENCES dbo.ComercialCajas(idEmpresa,idSucursal,id);
CREATE NONCLUSTERED INDEX IX_Pedidos_Empresa_Sucursal_Caja
    ON dbo.PedidosClientes(idEmpresa,idSucursal,idCaja);

ALTER TABLE dbo.Ventas WITH CHECK ADD CONSTRAINT FK_Ventas_Caja_EmpresaSucursalId
    FOREIGN KEY(idEmpresa,idSucursal,idCaja) REFERENCES dbo.ComercialCajas(idEmpresa,idSucursal,id);
CREATE NONCLUSTERED INDEX IX_Ventas_Empresa_Sucursal_Caja
    ON dbo.Ventas(idEmpresa,idSucursal,idCaja);

ALTER TABLE dbo.Devoluciones WITH CHECK ADD CONSTRAINT FK_Devoluciones_Caja_EmpresaSucursalId
    FOREIGN KEY(idEmpresa,idSucursalOperacion,idCaja) REFERENCES dbo.ComercialCajas(idEmpresa,idSucursal,id);
CREATE NONCLUSTERED INDEX IX_Devoluciones_Empresa_SucursalOperacion_Caja
    ON dbo.Devoluciones(idEmpresa,idSucursalOperacion,idCaja);';";
    }

    public static IReadOnlyCollection<string> BuildPreconditions(SchemaContract source)
    {
        string sourceExists = string.Join(" AND ", source.Tables.Select(table => $"OBJECT_ID(N'{table.FullName}',N'U') IS NOT NULL"));
        return new[]
        {
            $@"SELECT CASE WHEN {sourceExists}
AND OBJECT_ID(N'dbo.ComercialCajas',N'U') IS NULL
AND OBJECT_ID(N'dbo.ComercialFormasPagoSucursales',N'U') IS NULL
AND COL_LENGTH(N'dbo.ComercialFormasPago',N'idUsuarioCreacion') IS NULL
AND COL_LENGTH(N'dbo.ComercialFormasPago',N'idUsuarioActualizacion') IS NULL
AND COL_LENGTH(N'dbo.ComercialSucursalesConfiguracion',N'idUsuarioCreacion') IS NULL
AND COL_LENGTH(N'dbo.ComercialSucursalesConfiguracion',N'idUsuarioActualizacion') IS NULL
AND COL_LENGTH(N'dbo.VentasPagos',N'ClaveFiscalSnapshot') IS NULL
AND COL_LENGTH(N'dbo.VentasPagos',N'MetodoFiscalSnapshot') IS NULL
AND COL_LENGTH(N'dbo.PedidosClientes',N'idCaja') IS NULL
AND COL_LENGTH(N'dbo.Ventas',N'idCaja') IS NULL
AND COL_LENGTH(N'dbo.Devoluciones',N'idCaja') IS NULL THEN 1 ELSE 0 END;",
            $@"SELECT CASE WHEN {AsistenciaV1MigrationPackage.HasTenantCandidateKey("Usuarios")}
AND {AsistenciaV1MigrationPackage.HasTenantCandidateKey("Sucursales")} THEN 1 ELSE 0 END;"
        };
    }
}
