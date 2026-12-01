using System.Data;
using System.Data.SqlClient;
using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

public sealed record ComercialReturnPolicyConfiguration(Guid IdSucursal,int? DiasParaDevolver,bool Configurada);

/// <summary>
/// Configuración comercial explícita por sucursal. No aporta valores por defecto
/// ni habilita operaciones cuando la política está vacía.
/// </summary>
public sealed class ComercialConfigurationService
{
    private readonly ITenantSqlConnectionFactory _connections;
    private readonly TenantDatabaseDescriptor _tenant;

    public ComercialConfigurationService(ITenantSqlConnectionFactory connections,TenantDatabaseDescriptor tenant)
    {
        _connections=connections;_tenant=tenant;
    }

    public async Task<ComercialReturnPolicyConfiguration> GetReturnPolicyAsync(Guid idEmpresa,Guid idSucursal,CancellationToken ct=default)
    {
        EnsureContext(idEmpresa,idSucursal);
        await using SqlConnection connection=_connections.CreateConnection(_tenant);await connection.OpenAsync(ct);
        await EnsureBranchAsync(connection,null,idEmpresa,idSucursal,false,ct);
        using SqlCommand command=new("SELECT DiasParaDevolver FROM dbo.ComercialSucursalesConfiguracion WHERE idEmpresa=@Empresa AND idSucursal=@Sucursal",connection);
        Add(command,"@Empresa",SqlDbType.UniqueIdentifier,idEmpresa);Add(command,"@Sucursal",SqlDbType.UniqueIdentifier,idSucursal);
        object? value=await command.ExecuteScalarAsync(ct);
        int? days=value==null||value==DBNull.Value?null:Convert.ToInt32(value);
        return new(idSucursal,days,days.HasValue);
    }

    public async Task SetReturnPolicyAsync(Guid idEmpresa,Guid idSucursal,int? diasParaDevolver,Guid actor,DateTimeOffset utcNow,CancellationToken ct=default)
    {
        EnsureContext(idEmpresa,idSucursal);
        if(actor==Guid.Empty)throw new ComercialDomainException("ACTOR_REQUERIDO");
        if(diasParaDevolver<0)throw new ComercialDomainException("POLITICA_DEVOLUCION_INVALIDA");
        await using SqlConnection connection=_connections.CreateConnection(_tenant);await connection.OpenAsync(ct);
        using SqlTransaction tx=connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            await EnsureBranchAsync(connection,tx,idEmpresa,idSucursal,true,ct);
            using SqlCommand update=new(@"UPDATE dbo.ComercialSucursalesConfiguracion WITH(UPDLOCK,HOLDLOCK)
SET DiasParaDevolver=@Dias,FechaActualizacion=@Now,idUsuarioActualizacion=@Actor
WHERE idEmpresa=@Empresa AND idSucursal=@Sucursal;",connection,tx);
            Bind(update,idEmpresa,idSucursal,diasParaDevolver,actor,utcNow);int changed=await update.ExecuteNonQueryAsync(ct);
            if(changed==0)
            {
                using SqlCommand insert=new(@"INSERT dbo.ComercialSucursalesConfiguracion(id,idEmpresa,identityKey,idSucursal,DiasParaDevolver,FechaCreacion,FechaActualizacion,idUsuarioCreacion,idUsuarioActualizacion)
VALUES(NEWID(),@Empresa,NEWID(),@Sucursal,@Dias,@Now,@Now,@Actor,@Actor);",connection,tx);
                Bind(insert,idEmpresa,idSucursal,diasParaDevolver,actor,utcNow);await insert.ExecuteNonQueryAsync(ct);
            }
            tx.Commit();
        }
        catch{try{tx.Rollback();}catch{}throw;}
    }

    private void EnsureContext(Guid idEmpresa,Guid idSucursal)
    {
        if(idEmpresa==Guid.Empty||idEmpresa!=_tenant.IdEmpresa)throw new ComercialDomainException("COMERCIAL_TENANT_MISMATCH");
        if(idSucursal==Guid.Empty)throw new ComercialDomainException("SUCURSAL_REQUERIDA");
    }

    private static async Task EnsureBranchAsync(SqlConnection connection,SqlTransaction? tx,Guid idEmpresa,Guid idSucursal,bool lockRow,CancellationToken ct)
    {
        string hint=lockRow?" WITH(UPDLOCK,HOLDLOCK)":string.Empty;
        using SqlCommand command=new($"SELECT COUNT_BIG(*) FROM dbo.Sucursales{hint} WHERE idEmpresa=@Empresa AND id=@Sucursal AND ISNULL(borrado,0)=0",connection,tx);
        Add(command,"@Empresa",SqlDbType.UniqueIdentifier,idEmpresa);Add(command,"@Sucursal",SqlDbType.UniqueIdentifier,idSucursal);
        if(Convert.ToInt64(await command.ExecuteScalarAsync(ct))!=1)throw new ComercialDomainException("SUCURSAL_NO_ENCONTRADA");
    }

    private static void Bind(SqlCommand command,Guid company,Guid branch,int? days,Guid actor,DateTimeOffset now)
    {
        Add(command,"@Empresa",SqlDbType.UniqueIdentifier,company);Add(command,"@Sucursal",SqlDbType.UniqueIdentifier,branch);
        Add(command,"@Dias",SqlDbType.Int,days.HasValue?days.Value:DBNull.Value);Add(command,"@Actor",SqlDbType.UniqueIdentifier,actor);Add(command,"@Now",SqlDbType.DateTime2,now.UtcDateTime);
    }

    private static void Add(SqlCommand command,string name,SqlDbType type,object value)=>command.Parameters.Add(name,type).Value=value;
}
