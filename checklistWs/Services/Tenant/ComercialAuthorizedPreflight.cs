using System.Data;
using System.Data.SqlClient;

namespace checklistWs.Services.Tenant;

public sealed record ComercialAuthorizedPreflightResult(
    bool IdentityVerified, bool ContractCompatible, bool CandidateKeysReady, bool BootstrapPrerequisitesReady,
    string ReasonCode, string SanitizedIdentity, IReadOnlyList<string> Evidence,
    IReadOnlyList<string> Discrepancies);

public interface IComercialAuthorizedPreflight
{
    Task<ComercialAuthorizedPreflightResult> EvaluateAsync(
        TenantDatabaseDescriptor tenant,
        CancellationToken ct = default);
}

/// <summary>Preflight estrictamente read-only. No registra versión, baseline, DDL ni DML.</summary>
public sealed class ComercialAuthorizedPreflight : IComercialAuthorizedPreflight
{
    private readonly IDatabaseIdentityResolver _identity;
    private readonly ISchemaContractPhysicalValidator _validator;
    private readonly ITenantSqlConnectionFactory _connections;
    public ComercialAuthorizedPreflight(IDatabaseIdentityResolver identity,ISchemaContractPhysicalValidator validator,ITenantSqlConnectionFactory connections)
    {_identity=identity;_validator=validator;_connections=connections;}

    public async Task<ComercialAuthorizedPreflightResult> EvaluateAsync(TenantDatabaseDescriptor tenant,CancellationToken ct=default)
    {
        DatabaseIdentity identity=await _identity.ResolveAsync(tenant,ct);
        SchemaContractValidationResult schema=await _validator.ValidateAsync(tenant,ComercialSchemaContractFactory.GetV1Contract(),ct);
        List<string> missing=new();List<string> blockers=new();await using SqlConnection c=_connections.CreateConnection(tenant);await c.OpenAsync(ct);
        foreach(string table in new[]{"Clientes","Sucursales","Cotizaciones","ListaPreciosListas","InventarioMovimientos"})
        {
            using SqlCommand q=new(@"SELECT CASE WHEN EXISTS(
SELECT 1 FROM sys.indexes i
WHERE i.object_id=OBJECT_ID(N'dbo.'+@Table) AND i.is_unique=1 AND i.has_filter=0
AND 2=(SELECT COUNT(*) FROM sys.index_columns ic WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal>0)
AND EXISTS(SELECT 1 FROM sys.index_columns ic JOIN sys.columns x ON x.object_id=ic.object_id AND x.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal=1 AND x.name=N'idEmpresa')
AND EXISTS(SELECT 1 FROM sys.index_columns ic JOIN sys.columns x ON x.object_id=ic.object_id AND x.column_id=ic.column_id WHERE ic.object_id=i.object_id AND ic.index_id=i.index_id AND ic.key_ordinal=2 AND x.name=N'id')) THEN 1 ELSE 0 END",c);
            q.Parameters.Add("@Table",SqlDbType.NVarChar,128).Value=table;
            if(Convert.ToInt32(await q.ExecuteScalarAsync(ct))!=1)
            {
                string issue=$"CANDIDATE_KEY_MISSING dbo.{table}(idEmpresa,id)";missing.Add(issue);
                if(!string.Equals(table,"Clientes",StringComparison.OrdinalIgnoreCase))blockers.Add(issue);
            }
        }
        bool clientesMissing=missing.Any(item=>item.Contains("dbo.Clientes",StringComparison.OrdinalIgnoreCase));
        bool clientesProvisionable=clientesMissing&&missing.All(item=>item.Contains("dbo.Clientes",StringComparison.OrdinalIgnoreCase))&&
            await CanProvisionClientesTenantKeyAsync(c,ct);
        if(clientesMissing&&!clientesProvisionable)
            blockers.Add("CANDIDATE_KEY_NOT_PROVISIONABLE dbo.Clientes(idEmpresa,id)");
        bool keys=missing.Count==0;bool bootstrapReady=blockers.Count==0;
        string reason=schema.IsValid&&keys?"READY":bootstrapReady?"COMERCIAL_BOOTSTRAP_READY":"COMERCIAL_PREFLIGHT_BLOCKED";
        return new(true,schema.IsValid,keys,bootstrapReady,reason,identity.ToSanitizedString(),
            new[]{"database_identity_verified=true",$"commercial_v1_schema={(schema.IsValid?"compatible":"not_compatible")}",$"candidate_keys={(keys?"ready":clientesProvisionable?"clientes_provisionable":"missing")}",$"bootstrap_prerequisites={(bootstrapReady?"ready":"blocked")}"},schema.Discrepancies.Concat(blockers).ToArray());
    }

    private static async Task<bool> CanProvisionClientesTenantKeyAsync(SqlConnection connection,CancellationToken ct)
    {
        using SqlCommand q=new(@"SELECT CASE WHEN
OBJECT_ID(N'dbo.Clientes',N'U') IS NOT NULL
AND COL_LENGTH(N'dbo.Clientes',N'idEmpresa') IS NOT NULL
AND COL_LENGTH(N'dbo.Clientes',N'id') IS NOT NULL
AND NOT EXISTS(SELECT 1 FROM dbo.Clientes WHERE idEmpresa IS NULL OR id IS NULL)
AND NOT EXISTS(SELECT idEmpresa,id FROM dbo.Clientes GROUP BY idEmpresa,id HAVING COUNT_BIG(*)>1)
AND NOT EXISTS(SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID(N'dbo.Clientes',N'U') AND name=N'UX_Clientes_Empresa_Id')
THEN 1 ELSE 0 END",connection);
        return Convert.ToInt32(await q.ExecuteScalarAsync(ct))==1;
    }
}
