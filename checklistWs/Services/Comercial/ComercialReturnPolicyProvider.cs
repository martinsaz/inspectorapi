using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

public interface IComercialReturnPolicyProvider
{
    Task<int> GetDaysAsync(TenantDatabaseDescriptor tenant,Guid idSucursal,CancellationToken cancellationToken=default);
}

/// <summary>
/// Doble de prueba fail-closed. Producción usa SqlComercialReturnPolicyProvider;
/// ninguna implementación aplica un fallback global o un número inventado.
/// </summary>
public sealed class UnconfiguredComercialReturnPolicyProvider : IComercialReturnPolicyProvider
{
    public Task<int> GetDaysAsync(TenantDatabaseDescriptor tenant,Guid idSucursal,CancellationToken cancellationToken=default)
        => Task.FromException<int>(new ComercialDomainException("POLITICA_DEVOLUCION_SUCURSAL_NO_RECUPERADA"));
}

public sealed class SqlComercialReturnPolicyProvider : IComercialReturnPolicyProvider
{
    private readonly ITenantSqlConnectionFactory _connections;
    public SqlComercialReturnPolicyProvider(ITenantSqlConnectionFactory connections)=>_connections=connections;
    public async Task<int> GetDaysAsync(TenantDatabaseDescriptor tenant,Guid idSucursal,CancellationToken cancellationToken=default)
    {
        if(idSucursal==Guid.Empty||tenant.IdEmpresa==Guid.Empty)throw new ComercialDomainException("SUCURSAL_REQUERIDA");
        await using System.Data.SqlClient.SqlConnection connection=_connections.CreateConnection(tenant);await connection.OpenAsync(cancellationToken);
        using System.Data.SqlClient.SqlCommand command=new("SELECT DiasParaDevolver FROM dbo.ComercialSucursalesConfiguracion WHERE idEmpresa=@E AND idSucursal=@S",connection);
        command.Parameters.Add("@E",System.Data.SqlDbType.UniqueIdentifier).Value=tenant.IdEmpresa;command.Parameters.Add("@S",System.Data.SqlDbType.UniqueIdentifier).Value=idSucursal;
        object? value=await command.ExecuteScalarAsync(cancellationToken);
        if(value==null||value==DBNull.Value)throw new ComercialDomainException("POLITICA_DEVOLUCION_SUCURSAL_NO_CONFIGURADA");
        int days=Convert.ToInt32(value);if(days<0)throw new ComercialDomainException("POLITICA_DEVOLUCION_INVALIDA");return days;
    }
}
