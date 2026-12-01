using checklistWs.Services.Tenant;
using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialV3SchemaContractTests
{
    [Fact]
    public void V3_IsExactlyAdditiveOverV2_AndPreservesHistoricalManifests()
    {
        SchemaManifestProvider manifests = new();
        SchemaContract v1 = ComercialSchemaContractFactory.GetV1Contract();
        SchemaContract v2 = ComercialV2SchemaContractFactory.GetV2Contract();
        string v1Hash = manifests.CreateManifest(v1).ManifestHash;
        string v2Hash = manifests.CreateManifest(v2).ManifestHash;
        SchemaContract v3 = ComercialV3SchemaContractFactory.GetV3Contract();

        Assert.Equal(18, v3.Tables.Count);
        Assert.Equal(v1Hash, manifests.CreateManifest(ComercialSchemaContractFactory.GetV1Contract()).ManifestHash);
        Assert.Equal(v2Hash, manifests.CreateManifest(ComercialV2SchemaContractFactory.GetV2Contract()).ManifestHash);
        Assert.Equal(v2.Tables.Select(table => table.Name), v3.Tables.Take(v2.Tables.Count).Select(table => table.Name));
        Assert.Equal(new[] { "ComercialCajas", "ComercialFormasPagoSucursales" }, v3.Tables.Skip(16).Select(table => table.Name));
    }

    [Fact]
    public void CashRegisters_AreTenantAndBranchSafe_WithoutUnapprovedOperations()
    {
        SchemaTableContract table = ComercialV3SchemaContractFactory.GetCashRegisterTable();
        Assert.Equal(new[]
        {
            "id", "idEmpresa", "identityKey", "idSucursal", "Codigo", "Nombre", "Activo",
            "FechaCreacion", "FechaActualizacion", "idUsuarioCreacion", "idUsuarioActualizacion"
        }, table.Columns.Select(column => column.Name));
        Assert.Contains(table.ForeignKeys, foreignKey =>
            foreignKey.Columns.SequenceEqual(new[] { "idEmpresa", "idSucursal" }) &&
            foreignKey.ReferencedTable == "Sucursales" &&
            foreignKey.ReferencedColumns.SequenceEqual(new[] { "idEmpresa", "id" }));
        Assert.Contains(table.ForeignKeys, foreignKey =>
            foreignKey.Columns.SequenceEqual(new[] { "idEmpresa", "idUsuarioCreacion" }) && foreignKey.ReferencedTable == "Usuarios");
        Assert.Contains(table.ForeignKeys, foreignKey =>
            foreignKey.Columns.SequenceEqual(new[] { "idEmpresa", "idUsuarioActualizacion" }) && foreignKey.ReferencedTable == "Usuarios");
        Assert.Contains(table.UniqueConstraints, unique =>
            unique.Columns.SequenceEqual(new[] { "idEmpresa", "id" }));
        Assert.Contains(table.UniqueConstraints, unique =>
            unique.Columns.SequenceEqual(new[] { "idEmpresa", "identityKey" }));
        Assert.Contains(table.UniqueConstraints, unique =>
            unique.Columns.SequenceEqual(new[] { "idEmpresa", "idSucursal", "id" }));
        Assert.Contains(table.UniqueConstraints, unique =>
            unique.Columns.SequenceEqual(new[] { "idEmpresa", "idSucursal", "Codigo" }) && unique.FilterDefinition == null);
        Assert.Contains(table.CheckConstraints, check => check.Name == "CK_ComercialCajas_Codigo");
        Assert.Contains(table.CheckConstraints, check => check.Name == "CK_ComercialCajas_Nombre");
        Assert.Contains(table.Indexes, index =>
            index.KeyColumns.Select(column => column.Name)
                .SequenceEqual(new[] { "idEmpresa", "idSucursal", "Activo", "Nombre" }));
        Assert.DoesNotContain(table.Columns, column => new[] { "Turno", "FondoInicial", "Abierta", "Numero" }.Contains(column.Name));
    }

    [Theory]
    [InlineData("PedidosClientes", "idSucursal")]
    [InlineData("Ventas", "idSucursal")]
    [InlineData("Devoluciones", "idSucursalOperacion")]
    public void OperationalDocuments_UseNullableCashRegisterWithTenantAndBranchForeignKey(string tableName, string branchColumn)
    {
        SchemaTableContract table = ComercialV3SchemaContractFactory.GetV3Contract().Tables.Single(item => item.Name == tableName);
        Assert.Contains(table.Columns, column => column.Name == "idCaja" && column.IsNullable);
        Assert.Contains(table.Columns, column => column.Name == "CajaCodigo" && !column.IsNullable);
        Assert.Contains(table.ForeignKeys, foreignKey =>
            foreignKey.ReferencedTable == "ComercialCajas" &&
            foreignKey.Columns.SequenceEqual(new[] { "idEmpresa", branchColumn, "idCaja" }) &&
            foreignKey.ReferencedColumns.SequenceEqual(new[] { "idEmpresa", "idSucursal", "id" }));
        Assert.Contains(table.Indexes, index =>
            index.KeyColumns.Select(column => column.Name).SequenceEqual(new[] { "idEmpresa", branchColumn, "idCaja" }));
    }

    [Fact]
    public void BranchPaymentMethods_AreExplicitFailClosedAndTenantSafe()
    {
        SchemaTableContract table = ComercialV3SchemaContractFactory.GetBranchPaymentMethodTable();
        Assert.Equal(new[]
        {
            "id", "idEmpresa", "identityKey", "idSucursal", "idFormaPago", "Disponible",
            "ClaveFiscal", "MetodoFiscal", "idUsuarioCreacion", "idUsuarioActualizacion",
            "FechaCreacion", "FechaActualizacion"
        }, table.Columns.Select(column => column.Name));
        Assert.Contains(table.Columns, column => column.Name == "Disponible" && column.DefaultDefinition == "((0))");
        Assert.Contains(table.Columns, column => column.Name == "ClaveFiscal" && column.IsNullable);
        Assert.Contains(table.Columns, column => column.Name == "MetodoFiscal" && column.IsNullable);
        Assert.Contains(table.UniqueConstraints, unique =>
            unique.Columns.SequenceEqual(new[] { "idEmpresa", "idSucursal", "idFormaPago" }));
        Assert.Contains(table.UniqueConstraints, unique =>
            unique.Columns.SequenceEqual(new[] { "idEmpresa", "id" }));
        Assert.Contains(table.UniqueConstraints, unique =>
            unique.Columns.SequenceEqual(new[] { "idEmpresa", "identityKey" }));
        Assert.Contains(table.ForeignKeys, foreignKey =>
            foreignKey.Columns.SequenceEqual(new[] { "idEmpresa", "idSucursal" }) && foreignKey.ReferencedTable == "Sucursales");
        Assert.Contains(table.ForeignKeys, foreignKey =>
            foreignKey.Columns.SequenceEqual(new[] { "idEmpresa", "idFormaPago" }) && foreignKey.ReferencedTable == "ComercialFormasPago");
        Assert.Contains(table.ForeignKeys, foreignKey =>
            foreignKey.Columns.SequenceEqual(new[] { "idEmpresa", "idUsuarioCreacion" }) && foreignKey.ReferencedTable == "Usuarios");
        Assert.Contains(table.ForeignKeys, foreignKey =>
            foreignKey.Columns.SequenceEqual(new[] { "idEmpresa", "idUsuarioActualizacion" }) && foreignKey.ReferencedTable == "Usuarios");
        Assert.Contains(table.CheckConstraints, check => check.Name == "CK_ComercialFormaPagoSucursal_ClaveFiscal");
        Assert.Contains(table.CheckConstraints, check => check.Name == "CK_ComercialFormaPagoSucursal_MetodoFiscal");
        string migrationSql = ComercialV3MigrationPackage.Create(new SchemaManifestProvider())
            .Migrations.Single(item => item.MigrationId == ComercialV3SchemaContractFactory.MigrationId).UpSql;
        Assert.DoesNotContain("idSucursal = -1", migrationSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("VALUES (-1", migrationSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Fallback", migrationSql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ApprovedExtensions_ArePresentAndPvFutureFieldsRemainExcluded()
    {
        SchemaContract contract = ComercialV3SchemaContractFactory.GetV3Contract();
        foreach (string tableName in new[] { "ComercialFormasPago", "ComercialSucursalesConfiguracion" })
        {
            SchemaTableContract table = contract.Tables.Single(item => item.Name == tableName);
            Assert.Contains(table.Columns, column => column.Name == "idUsuarioCreacion" && column.IsNullable);
            Assert.Contains(table.Columns, column => column.Name == "idUsuarioActualizacion" && column.IsNullable);
            Assert.Contains(table.ForeignKeys, foreignKey =>
                foreignKey.Columns.SequenceEqual(new[] { "idEmpresa", "idUsuarioCreacion" }) &&
                foreignKey.ReferencedTable == "Usuarios");
            Assert.Contains(table.ForeignKeys, foreignKey =>
                foreignKey.Columns.SequenceEqual(new[] { "idEmpresa", "idUsuarioActualizacion" }) &&
                foreignKey.ReferencedTable == "Usuarios");
        }

        SchemaTableContract payments = contract.Tables.Single(item => item.Name == "VentasPagos");
        Assert.Contains(payments.Columns, column => column.Name == "ClaveFiscalSnapshot" && column.IsNullable);
        Assert.Contains(payments.Columns, column => column.Name == "MetodoFiscalSnapshot" && column.IsNullable);
        Assert.Contains(payments.CheckConstraints, check => check.Name == "CK_VentaPagos_ClaveFiscalSnapshot");
        Assert.Contains(payments.CheckConstraints, check => check.Name == "CK_VentaPagos_MetodoFiscalSnapshot");

        SchemaTableContract config = contract.Tables.Single(item => item.Name == "ComercialSucursalesConfiguracion");
        Assert.Contains(config.Columns, column => column.Name == "DiasParaDevolver");
        Assert.DoesNotContain(config.Columns, column => new[]
        {
            "DiasValidezNotaCredito", "DiasValidezValeCambio", "PorcentajeMinimoApartado",
            "DiasValidezApartado", "ModoTicket", "TicketVentaApertura", "MostrarPrevioCobro",
            "UsarCurvasMayoreo", "ModoEtiquetaPdf"
        }.Contains(column.Name));
    }

    [Fact]
    public void V3Migration_IsOfficialHashedTransactionalAndContainsNoBusinessDml()
    {
        SchemaManifestProvider manifests = new();
        SchemaMigrationPackage package = ComercialV3MigrationPackage.Create(manifests);
        SchemaMigrationDefinition migration = package.Migrations.Single(item => item.MigrationId == ComercialV3SchemaContractFactory.MigrationId);

        Assert.Equal(2, migration.FromVersion);
        Assert.Equal(3, migration.ToVersion);
        Assert.Equal(2, migration.Order);
        Assert.Equal("SingleTransaction", migration.TransactionMode);
        Assert.True(migration.AutoApplicable);
        Assert.Equal(SchemaMigrationHash.Sha256(migration.UpSql), migration.SqlHash);
        Assert.Equal(manifests.CreateManifest(ComercialV3SchemaContractFactory.GetV3Contract()).ManifestHash, migration.TargetManifestHash);
        Assert.Equal(manifests.CreateManifest(ComercialV2SchemaContractFactory.GetV2Contract()).ManifestHash, Assert.Single(migration.Dependencies));
        Assert.Contains("SET XACT_ABORT ON", migration.UpSql);
        Assert.Contains("EXEC sys.sp_executesql", migration.UpSql);
        Assert.Contains("COMERCIAL_V3_TARGET_NOT_EMPTY_OR_PARTIAL", migration.UpSql);
        Assert.Contains("FOREIGN KEY(idEmpresa,idSucursal,idCaja)", migration.UpSql);
        Assert.Contains("FOREIGN KEY(idEmpresa,idSucursalOperacion,idCaja)", migration.UpSql);
        Assert.DoesNotContain("INSERT INTO", migration.UpSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("UPDATE ", migration.UpSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DELETE FROM", migration.UpSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("GRANT ", migration.UpSql, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("FechaCreacionUtc", migration.UpSql, StringComparison.Ordinal);
        Assert.DoesNotContain("FechaActualizacionUtc", migration.UpSql, StringComparison.Ordinal);
    }

    [Fact]
    public void ConfigurationConsumer_UsesCanonicalContractDates()
    {
        string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../checklistWs"));
        string source = File.ReadAllText(Path.Combine(root, "Services", "Comercial", "ComercialConfigurationService.cs"));
        Assert.Contains("FechaCreacion,FechaActualizacion", source, StringComparison.Ordinal);
        Assert.Contains("FechaActualizacion=@Now", source, StringComparison.Ordinal);
        Assert.DoesNotContain("FechaCreacionUtc", source, StringComparison.Ordinal);
        Assert.DoesNotContain("FechaActualizacionUtc", source, StringComparison.Ordinal);
    }
}
