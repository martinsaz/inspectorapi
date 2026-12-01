using System.Data.SqlClient;

namespace checklistWs.Services.Tenant
{
    public sealed class SchemaProvisionExecutor : ISchemaProvisionExecutor
    {
        private readonly ITenantSqlConnectionFactory _connectionFactory;
        private readonly ISchemaContractSqlGenerator _sqlGenerator;

        public SchemaProvisionExecutor(
            ITenantSqlConnectionFactory connectionFactory,
            ISchemaContractSqlGenerator sqlGenerator)
        {
            _connectionFactory = connectionFactory;
            _sqlGenerator = sqlGenerator;
        }

        public async Task<SchemaProvisionExecutionResult> ProvisionAsync(
            TenantDatabaseDescriptor descriptor,
            DatabaseIdentity identity,
            SchemaContract contract,
            SchemaManifest manifest,
            CancellationToken cancellationToken = default)
        {
            using SqlConnection connection = _connectionFactory.CreateConnection(descriptor);
            await connection.OpenAsync(cancellationToken);
            using (SqlCommand xactAbort = new SqlCommand("SET XACT_ABORT ON;", connection))
            {
                await xactAbort.ExecuteNonQueryAsync(cancellationToken);
            }
            using SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                IReadOnlyCollection<string> preconditions = Array.Empty<string>();
                IReadOnlyCollection<string> provisioningCommands;
                if (string.Equals(contract.Scope, DatabaseScopes.Comercial, StringComparison.OrdinalIgnoreCase))
                {
                    if (contract.ContractVersion != ProductosServiciosSchemaContractProvider.ComercialLatestVersion)
                    {
                        throw new InvalidOperationException("COMERCIAL_EMPTY_PROVISION_TARGET_MUST_BE_LATEST");
                    }

                    string expectedManifest = new SchemaManifestProvider()
                        .CreateManifest(ComercialV3SchemaContractFactory.GetV3Contract())
                        .ManifestHash;
                    if (!string.Equals(expectedManifest, manifest.ManifestHash, StringComparison.Ordinal))
                    {
                        throw new InvalidOperationException("COMERCIAL_V3_PROVISION_MANIFEST_MISMATCH");
                    }

                    preconditions = ComercialV1MigrationPackage.BuildSqlPreconditions(contract);
                    provisioningCommands = new[] { ComercialV1MigrationPackage.BuildSql(contract, _sqlGenerator) };
                }
                else if (string.Equals(contract.Scope, DatabaseScopes.Asistencia, StringComparison.OrdinalIgnoreCase))
                {
                    SchemaMigrationDefinition asistenciaV1=AsistenciaV1MigrationPackage
                        .Create(new SchemaManifestProvider(),_sqlGenerator).Migrations.Single();
                    if(!string.Equals(asistenciaV1.TargetManifestHash,manifest.ManifestHash,StringComparison.Ordinal))
                        throw new InvalidOperationException("ASISTENCIA_V1_PROVISION_MANIFEST_MISMATCH");
                    preconditions=asistenciaV1.Preconditions;
                    provisioningCommands=new[]{asistenciaV1.UpSql};
                }
                else
                {
                    provisioningCommands = _sqlGenerator.CreateProvisioningCommands(contract);
                }

                foreach (string precondition in preconditions)
                {
                    using SqlCommand command = new SqlCommand(precondition, connection, transaction);
                    command.CommandTimeout = 60;
                    object? result = await command.ExecuteScalarAsync(cancellationToken);
                    if (result != null && result != DBNull.Value && Convert.ToInt32(result) == 0)
                    {
                        throw new InvalidOperationException("PROVISION_PRECONDITION_FAILED");
                    }
                }

                foreach (string sql in provisioningCommands)
                {
                    using SqlCommand command = new SqlCommand(sql, connection, transaction);
                    command.CommandTimeout = 60;
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }

                SchemaContractValidationResult validation = await SchemaContractPhysicalValidator.ValidateOpenConnectionAsync(
                    connection,
                    contract,
                    cancellationToken,
                    transaction);

                if (!validation.IsValid)
                {
                    transaction.Rollback();
                    return new SchemaProvisionExecutionResult
                    {
                        Succeeded = false,
                        ReasonCode = "PROVISION_VALIDATION_FAILED",
                        Discrepancies = validation.Discrepancies.ToArray()
                    };
                }

                transaction.Commit();
                return new SchemaProvisionExecutionResult
                {
                    Succeeded = true,
                    ReasonCode = "PROVISION_VALIDATED",
                    TablesCreated = contract.Tables.Count,
                    ColumnsCreated = contract.Tables.Sum(table => table.Columns.Count),
                    IndexesCreated = contract.Tables.Sum(table => table.Indexes.Count),
                    ForeignKeysCreated = contract.Tables.Sum(table => table.ForeignKeys.Count),
                    ChecksCreated = contract.Tables.Sum(table => table.CheckConstraints.Count),
                    Evidence = new[] { $"Schema {contract.Scope} V{contract.ContractVersion} creado y validado antes de confirmar State." }
                };
            }
            catch
            {
                try
                {
                    transaction.Rollback();
                }
                catch (InvalidOperationException)
                {
                }

                throw;
            }
        }
    }
}
