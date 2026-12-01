namespace checklistWs.Services.Tenant
{
    public sealed record ComercialTableProposal(string Name, IReadOnlyList<string> TenantForeignKeys);

    public sealed record ComercialManifestProposal(
        string Scope,
        int Version,
        string ProposalId,
        bool ApprovedForExecution,
        bool RegisteredForRuntime,
        IReadOnlyList<ComercialTableProposal> Tables,
        IReadOnlyList<string> Preconditions,
        IReadOnlyList<string> ExcludedCapabilities,
        string ManifestHash);

    /// <summary>
    /// Adaptador de compatibilidad para el expediente COM-VTA-01 inicial.
    /// La fuente canónica es ComercialSchemaContractFactory + SchemaManifestProvider.
    /// </summary>
    [Obsolete("Use ComercialSchemaContractFactory, ComercialV1MigrationPackage and ComercialSchemaPreflight.")]
    public static class ComercialV1ContractProposal
    {
        public const string Scope = ComercialSchemaContractFactory.Scope;
        public const int Version = ComercialSchemaContractFactory.Version;
        public const string ProposalId = "COM-VTA-01-V1-OFFICIAL-INERT-CANDIDATE";
        public const string SqlReviewFile = "checklistWs/Scripts/comercial-v1-proposal.sql";

        public static ComercialManifestProposal CreateManifest()
        {
            SchemaContract contract = ComercialSchemaContractFactory.GetV1Contract();
            SchemaManifest manifest = new SchemaManifestProvider().CreateManifest(contract);
            ComercialTableProposal[] tables = contract.Tables.Select(table => new ComercialTableProposal(
                table.Name,
                table.ForeignKeys.Select(fk => $"FK:{fk.ReferencedTable}({string.Join(',', fk.ReferencedColumns)})").ToArray())).ToArray();
            SchemaMigrationDefinition migration = ComercialV1MigrationPackage.Create().Migrations.Single();
            return new ComercialManifestProposal(
                Scope,
                Version,
                ProposalId,
                ApprovedForExecution: false,
                RegisteredForRuntime: false,
                tables,
                migration.DataPreconditions.ToArray(),
                new[]
                {
                    "RUNTIME_REGISTRATION",
                    "DATABASE_EXECUTION",
                    "PERMISSION_OR_ROLE_MUTATION",
                    "COTIZACIONES_ENUM_MUTATION",
                    "SERVICE_RETURN_POLICY",
                    "KIT_SALES_INTEGRATION"
                },
                manifest.ManifestHash);
        }

        public static string BuildCanonicalManifest() => new SchemaManifestProvider()
            .CreateManifest(ComercialSchemaContractFactory.GetV1Contract())
            .CanonicalJson;
    }
}
