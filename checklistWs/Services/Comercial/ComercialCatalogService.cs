using System.Data;
using System.Data.SqlClient;
using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

public sealed class ComercialCatalogService
{
    private readonly ITenantSqlConnectionFactory _connections;
    private readonly TenantDatabaseDescriptor _tenant;
    private readonly IComercialLp08Adapter _lp08;

    public ComercialCatalogService(ITenantSqlConnectionFactory connections,TenantDatabaseDescriptor tenant)
    {
        _connections=connections;_tenant=tenant;
        IListaPreciosService prices=new ListaPreciosService(new SqlListaPreciosRepository(connections,tenant));
        _lp08=new ComercialLp08Adapter(new ComercialLp08Source(prices));
    }

    public Task<ComercialPagedResult<ComercialCatalogOption>> ClientsAsync(string search,int page,int pageSize,CancellationToken ct)
        => SimpleAsync(@"SELECT id AS Id,N'' AS Codigo,Nombre AS Nombre FROM dbo.Clientes WHERE idEmpresa=@E AND Activo=1 AND (@Q=N'' OR Nombre LIKE @Like OR ISNULL(Telefono,N'') LIKE @Like OR ISNULL(Correo,N'') LIKE @Like OR ISNULL(Empresa,N'') LIKE @Like)",search,page,pageSize,ct);

    public Task<ComercialPagedResult<ComercialCatalogOption>> BranchesAsync(string search,int page,int pageSize,CancellationToken ct)
        => SimpleAsync(@"SELECT id AS Id,N'' AS Codigo,Nombre AS Nombre FROM dbo.Sucursales WHERE idEmpresa=@E AND ISNULL(borrado,0)=0 AND (@Q=N'' OR Nombre LIKE @Like)",search,page,pageSize,ct);

    public async Task<ComercialPagedResult<ComercialIdentityCatalogOption>> IdentitiesAsync(string search,int level,int page,int pageSize,CancellationToken ct)
    {
        (page,pageSize)=Normalize(page,pageSize);if(level<1||level>10)throw new ComercialDomainException("LISTA_PRECIO_NIVEL_INVALIDO");
        const string cte=@"WITH Opciones AS (
 SELECT CAST(CASE WHEN ps.Tipo=2 THEN 2 ELSE 1 END AS tinyint) TipoIdentidad,ps.id IdProductoServicio,CAST(NULL AS uniqueidentifier) IdVariante,CAST(NULL AS uniqueidentifier) IdPresentacionVenta,ISNULL(ps.Codigo,N'') Codigo,ps.Nombre,CAST(CASE WHEN ps.Tipo=2 THEN 1 ELSE ISNULL(um.PermiteDecimales,0) END AS bit) Decimales
 FROM dbo.ProductosServicios ps LEFT JOIN dbo.ProductosServiciosUnidadesMedida um ON um.idEmpresa=ps.idEmpresa AND um.id=ps.idUnidadMedida WHERE ps.idEmpresa=@E AND ps.Activo=1
 UNION ALL
 SELECT CAST(3 AS tinyint),ps.id,v.id,NULL,ISNULL(NULLIF(v.Sku,N''),ISNULL(ps.Codigo,N'')),CONCAT(ps.Nombre,N' · ',v.Nombre),CAST(ISNULL(um.PermiteDecimales,0) AS bit)
 FROM dbo.ProductosServiciosVariantes v INNER JOIN dbo.ProductosServicios ps ON ps.idEmpresa=v.idEmpresa AND ps.id=v.idProductoServicio LEFT JOIN dbo.ProductosServiciosUnidadesMedida um ON um.idEmpresa=ps.idEmpresa AND um.id=ps.idUnidadMedida WHERE v.idEmpresa=@E AND ps.Tipo=1 AND ps.Activo=1 AND v.Activo=1
 UNION ALL
 SELECT CAST(4 AS tinyint),ps.id,NULL,pv.id,ISNULL(ps.Codigo,N''),CONCAT(ps.Nombre,N' · ',pv.Nombre),CAST(ISNULL(um.PermiteDecimales,0) AS bit)
 FROM dbo.ProductosServiciosPresentacionesVenta pv INNER JOIN dbo.ProductosServicios ps ON ps.idEmpresa=pv.idEmpresa AND ps.id=pv.idProductoServicio LEFT JOIN dbo.ProductosServiciosUnidadesMedida um ON um.idEmpresa=ps.idEmpresa AND um.id=ps.idUnidadMedida WHERE pv.idEmpresa=@E AND ps.Tipo=1 AND ps.Activo=1 AND pv.Activo=1
), Filtradas AS (SELECT * FROM Opciones WHERE @Q=N'' OR Codigo LIKE @Like OR Nombre LIKE @Like) ";
        string term=(search??"").Trim();await using SqlConnection connection=_connections.CreateConnection(_tenant);await connection.OpenAsync(ct);
        int total;using(SqlCommand count=new(cte+"SELECT COUNT(1) FROM Filtradas",connection)){AddSearch(count,term);total=Convert.ToInt32(await count.ExecuteScalarAsync(ct));}
        List<ComercialIdentityCatalogOption> items=new();using(SqlCommand command=new(cte+"SELECT TipoIdentidad,IdProductoServicio,IdVariante,IdPresentacionVenta,Codigo,Nombre,Decimales FROM Filtradas ORDER BY Nombre,TipoIdentidad OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY",connection))
        {
            AddSearch(command,term);command.Parameters.Add("@Skip",SqlDbType.Int).Value=(page-1)*pageSize;command.Parameters.Add("@Take",SqlDbType.Int).Value=pageSize;
            using SqlDataReader reader=await command.ExecuteReaderAsync(ct);List<(byte Type,Guid Product,Guid? Variant,Guid? Presentation,string Code,string Name,bool Decimals)> raw=new();
            while(await reader.ReadAsync(ct))raw.Add((reader.GetByte(0),reader.GetGuid(1),reader.IsDBNull(2)?null:reader.GetGuid(2),reader.IsDBNull(3)?null:reader.GetGuid(3),reader.GetString(4),reader.GetString(5),reader.GetBoolean(6)));
            foreach(var item in raw)
            {
                ComercialIdentidad identity=new(ComercialLp08Mapping.Identity(item.Type),item.Product,item.Type==2?(byte)2:(byte)1,item.Variant,item.Presentation,null,false);
                ComercialPrecioSnapshot price=await _lp08.ResolverAsync(_tenant.IdEmpresa,level,identity,ct);
                items.Add(new(item.Type,item.Product,item.Variant,item.Presentation,item.Code,item.Name,item.Decimals,price.PrecioFinal,price.ListaEfectiva,price.IdListaPrecio));
            }
        }
        return new(items,page,pageSize,total);
    }

    private async Task<ComercialPagedResult<ComercialCatalogOption>> SimpleAsync(string baseSql,string search,int page,int pageSize,CancellationToken ct)
    {
        (page,pageSize)=Normalize(page,pageSize);string term=(search??"").Trim();await using SqlConnection connection=_connections.CreateConnection(_tenant);await connection.OpenAsync(ct);
        int total;using(SqlCommand count=new($"SELECT COUNT(1) FROM ({baseSql}) q",connection)){AddSearch(count,term);total=Convert.ToInt32(await count.ExecuteScalarAsync(ct));}
        List<ComercialCatalogOption> items=new();using(SqlCommand command=new(baseSql+" ORDER BY Nombre OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY",connection)){AddSearch(command,term);command.Parameters.Add("@Skip",SqlDbType.Int).Value=(page-1)*pageSize;command.Parameters.Add("@Take",SqlDbType.Int).Value=pageSize;using SqlDataReader reader=await command.ExecuteReaderAsync(ct);while(await reader.ReadAsync(ct))items.Add(new(reader.GetGuid(0),reader.GetString(1),reader.GetString(2)));}
        return new(items,page,pageSize,total);
    }
    private static (int,int) Normalize(int page,int size)=>(Math.Max(1,page),Math.Clamp(size,1,50));
    private void AddSearch(SqlCommand command,string term){command.Parameters.Add("@E",SqlDbType.UniqueIdentifier).Value=_tenant.IdEmpresa;command.Parameters.Add("@Q",SqlDbType.NVarChar,150).Value=term;command.Parameters.Add("@Like",SqlDbType.NVarChar,154).Value=$"%{term}%";}
}
