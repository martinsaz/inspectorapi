using System.Data;
using System.Data.SqlClient;
using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

public sealed record ComercialSucursalAjusteItem(Guid IdSucursal,string Sucursal,int? DiasParaDevolver,int CajasActivas,DateTime? ActualizadoEn);
public sealed record ComercialCajaItem(Guid Id,Guid IdSucursal,string Sucursal,string Codigo,string Nombre,bool Activo,DateTime FechaActualizacion);
public sealed record ComercialMotivoDevolucionAdminItem(Guid Id,string Codigo,string Nombre,bool TipoDefecto,bool Activo,DateTime FechaActualizacion);
public sealed record ComercialFormaPagoAdminItem(Guid Id,string Clave,string Nombre,ComercialFormaPagoFamilia Familia,bool RequiereReferencia,bool PermiteCambio,bool Activo,Guid IdSucursal,bool DisponibleSucursal,string? ClaveFiscal,string? MetodoFiscal,DateTime FechaActualizacion);

/// <summary>Administración V3 tenant-safe de ajustes PV y formas de pago.</summary>
public sealed class ComercialAdministrationService
{
    private readonly ITenantSqlConnectionFactory _connections;
    private readonly TenantDatabaseDescriptor _tenant;

    public ComercialAdministrationService(ITenantSqlConnectionFactory connections,TenantDatabaseDescriptor tenant)
    { _connections=connections;_tenant=tenant; }

    public async Task<ComercialPagedResult<ComercialSucursalAjusteItem>> GetBranchSettingsAsync(Guid idEmpresa,string search,int page,int pageSize,CancellationToken ct)
    {
        ValidateTenant(idEmpresa);(page,pageSize)=Normalize(page,pageSize);string term=(search??string.Empty).Trim();
        const string filtered=@"FROM dbo.Sucursales s
LEFT JOIN dbo.ComercialSucursalesConfiguracion cfg ON cfg.idEmpresa=s.idEmpresa AND cfg.idSucursal=s.id
WHERE s.idEmpresa=@E AND ISNULL(s.borrado,0)=0 AND (@Q=N'' OR s.Nombre LIKE @Like)";
        await using SqlConnection c=await OpenAsync(ct);int total;
        using(SqlCommand count=new("SELECT COUNT(1) "+filtered,c)){Search(count,idEmpresa,term);total=Convert.ToInt32(await count.ExecuteScalarAsync(ct));}
        List<ComercialSucursalAjusteItem> items=new();
        using SqlCommand q=new(@"SELECT s.id,s.Nombre,cfg.DiasParaDevolver,
(SELECT COUNT(1) FROM dbo.ComercialCajas caja WHERE caja.idEmpresa=s.idEmpresa AND caja.idSucursal=s.id AND caja.Activo=1),cfg.FechaActualizacion "+filtered+@"
ORDER BY s.Nombre OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY",c);
        Search(q,idEmpresa,term);Page(q,page,pageSize);using SqlDataReader r=await q.ExecuteReaderAsync(ct);
        while(await r.ReadAsync(ct))items.Add(new(r.GetGuid(0),r.GetString(1),r.IsDBNull(2)?null:r.GetInt32(2),r.GetInt32(3),r.IsDBNull(4)?null:r.GetDateTime(4)));
        return new(items,page,pageSize,total);
    }

    public async Task<ComercialPagedResult<ComercialCajaItem>> GetCashRegistersAsync(Guid idEmpresa,Guid idSucursal,string search,int page,int pageSize,CancellationToken ct)
    {
        ValidateTenant(idEmpresa);EnsureGuid(idSucursal,"SUCURSAL_REQUERIDA");(page,pageSize)=Normalize(page,pageSize);string term=(search??string.Empty).Trim();
        const string filtered=@"FROM dbo.ComercialCajas caja INNER JOIN dbo.Sucursales s ON s.idEmpresa=caja.idEmpresa AND s.id=caja.idSucursal
WHERE caja.idEmpresa=@E AND caja.idSucursal=@S AND (@Q=N'' OR caja.Codigo LIKE @Like OR caja.Nombre LIKE @Like)";
        await using SqlConnection c=await OpenAsync(ct);int total;
        using(SqlCommand count=new("SELECT COUNT(1) "+filtered,c)){Search(count,idEmpresa,term);Add(count,"@S",SqlDbType.UniqueIdentifier,idSucursal);total=Convert.ToInt32(await count.ExecuteScalarAsync(ct));}
        List<ComercialCajaItem> items=new();using SqlCommand q=new("SELECT caja.id,caja.idSucursal,s.Nombre,caja.Codigo,caja.Nombre,caja.Activo,caja.FechaActualizacion "+filtered+" ORDER BY caja.Nombre OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY",c);
        Search(q,idEmpresa,term);Add(q,"@S",SqlDbType.UniqueIdentifier,idSucursal);Page(q,page,pageSize);using SqlDataReader r=await q.ExecuteReaderAsync(ct);
        while(await r.ReadAsync(ct))items.Add(new(r.GetGuid(0),r.GetGuid(1),r.GetString(2),r.GetString(3),r.GetString(4),r.GetBoolean(5),r.GetDateTime(6)));
        return new(items,page,pageSize,total);
    }

    public async Task<Guid> SaveCashRegisterAsync(Guid idEmpresa,Guid actor,ComercialCajaAdminApiRequest request,DateTimeOffset now,CancellationToken ct)
    {
        ValidateTenant(idEmpresa);EnsureGuid(actor,"ACTOR_REQUERIDO");EnsureGuid(request.IdSucursal,"SUCURSAL_REQUERIDA");
        string code=Required(request.Codigo,40,"CAJA_CODIGO_REQUERIDO"),name=Required(request.Nombre,100,"CAJA_NOMBRE_REQUERIDO");
        await using SqlConnection c=await OpenAsync(ct);using SqlTransaction tx=c.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            await EnsureBranchAsync(c,tx,idEmpresa,request.IdSucursal,ct);Guid id=request.Id.GetValueOrDefault();
            if(id==Guid.Empty)
            {
                id=Guid.NewGuid();using SqlCommand insert=new(@"INSERT dbo.ComercialCajas(id,idEmpresa,identityKey,idSucursal,Codigo,Nombre,Activo,FechaCreacion,FechaActualizacion,idUsuarioCreacion,idUsuarioActualizacion)
VALUES(@Id,@E,NEWID(),@S,@Code,@Name,@Active,@Now,@Now,@Actor,@Actor)",c,tx);BindCash(insert,idEmpresa,id,request.IdSucursal,code,name,request.Activo,actor,now);await insert.ExecuteNonQueryAsync(ct);
            }
            else
            {
                using SqlCommand update=new(@"UPDATE dbo.ComercialCajas WITH(UPDLOCK,HOLDLOCK) SET Codigo=@Code,Nombre=@Name,Activo=@Active,FechaActualizacion=@Now,idUsuarioActualizacion=@Actor
WHERE idEmpresa=@E AND idSucursal=@S AND id=@Id",c,tx);BindCash(update,idEmpresa,id,request.IdSucursal,code,name,request.Activo,actor,now);
                if(await update.ExecuteNonQueryAsync(ct)!=1)throw new ComercialDomainException("CAJA_NO_ENCONTRADA");
            }
            tx.Commit();return id;
        }
        catch(SqlException ex) when(ex.Number is 2601 or 2627){try{tx.Rollback();}catch{}throw new ComercialDomainException("CAJA_CODIGO_DUPLICADO");}
        catch{try{tx.Rollback();}catch{}throw;}
    }

    public async Task<ComercialPagedResult<ComercialMotivoDevolucionAdminItem>> GetReturnReasonsAsync(Guid idEmpresa,string search,int page,int pageSize,CancellationToken ct)
    {
        ValidateTenant(idEmpresa);(page,pageSize)=Normalize(page,pageSize);string term=(search??string.Empty).Trim();
        const string filtered=@"FROM dbo.ComercialMotivosDevolucion WHERE idEmpresa=@E AND (@Q=N'' OR Codigo LIKE @Like OR Nombre LIKE @Like)";
        await using SqlConnection c=await OpenAsync(ct);int total;
        using(SqlCommand count=new("SELECT COUNT(1) "+filtered,c)){Search(count,idEmpresa,term);total=Convert.ToInt32(await count.ExecuteScalarAsync(ct));}
        List<ComercialMotivoDevolucionAdminItem> items=new();
        using SqlCommand q=new("SELECT id,Codigo,Nombre,TipoDefecto,Activo,FechaActualizacion "+filtered+" ORDER BY Nombre OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY",c);
        Search(q,idEmpresa,term);Page(q,page,pageSize);using SqlDataReader r=await q.ExecuteReaderAsync(ct);
        while(await r.ReadAsync(ct))items.Add(new(r.GetGuid(0),r.GetString(1),r.GetString(2),r.GetBoolean(3),r.GetBoolean(4),r.GetDateTime(5)));
        return new(items,page,pageSize,total);
    }

    public async Task<Guid> SaveReturnReasonAsync(Guid idEmpresa,Guid actor,ComercialMotivoDevolucionAdminApiRequest request,DateTimeOffset now,CancellationToken ct)
    {
        ValidateTenant(idEmpresa);EnsureGuid(actor,"ACTOR_REQUERIDO");
        string code=Required(request.Codigo,40,"MOTIVO_DEVOLUCION_CODIGO_REQUERIDO"),name=Required(request.Nombre,160,"MOTIVO_DEVOLUCION_NOMBRE_REQUERIDO");
        await using SqlConnection c=await OpenAsync(ct);using SqlTransaction tx=c.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            Guid id=request.Id.GetValueOrDefault();
            if(id==Guid.Empty)
            {
                id=Guid.NewGuid();using SqlCommand insert=new(@"INSERT dbo.ComercialMotivosDevolucion(id,idEmpresa,identityKey,Codigo,Nombre,TipoDefecto,Activo,FechaCreacion,FechaActualizacion,idUsuarioCreacion,idUsuarioActualizacion)
VALUES(@Id,@E,NEWID(),@Code,@Name,@Defect,@Active,@Now,@Now,@Actor,@Actor)",c,tx);BindReason(insert,idEmpresa,id,code,name,request.TipoDefecto,request.Activo,actor,now);await insert.ExecuteNonQueryAsync(ct);
            }
            else
            {
                using SqlCommand update=new(@"UPDATE dbo.ComercialMotivosDevolucion WITH(UPDLOCK,HOLDLOCK) SET Codigo=@Code,Nombre=@Name,TipoDefecto=@Defect,Activo=@Active,FechaActualizacion=@Now,idUsuarioActualizacion=@Actor
WHERE idEmpresa=@E AND id=@Id",c,tx);BindReason(update,idEmpresa,id,code,name,request.TipoDefecto,request.Activo,actor,now);
                if(await update.ExecuteNonQueryAsync(ct)!=1)throw new ComercialDomainException("MOTIVO_DEVOLUCION_NO_ENCONTRADO");
            }
            tx.Commit();return id;
        }
        catch(SqlException ex) when(ex.Number is 2601 or 2627){try{tx.Rollback();}catch{}throw new ComercialDomainException("MOTIVO_DEVOLUCION_CODIGO_DUPLICADO");}
        catch{try{tx.Rollback();}catch{}throw;}
    }

    public async Task<ComercialPagedResult<ComercialFormaPagoAdminItem>> GetPaymentMethodsAsync(Guid idEmpresa,Guid idSucursal,string search,int page,int pageSize,CancellationToken ct)
    {
        ValidateTenant(idEmpresa);EnsureGuid(idSucursal,"SUCURSAL_REQUERIDA");(page,pageSize)=Normalize(page,pageSize);string term=(search??string.Empty).Trim();
        const string filtered=@"FROM dbo.ComercialFormasPago fp LEFT JOIN dbo.ComercialFormasPagoSucursales rel ON rel.idEmpresa=fp.idEmpresa AND rel.idFormaPago=fp.id AND rel.idSucursal=@S
WHERE fp.idEmpresa=@E AND (@Q=N'' OR fp.Clave LIKE @Like OR fp.Nombre LIKE @Like)";
        await using SqlConnection c=await OpenAsync(ct);int total;using(SqlCommand count=new("SELECT COUNT(1) "+filtered,c)){Search(count,idEmpresa,term);Add(count,"@S",SqlDbType.UniqueIdentifier,idSucursal);total=Convert.ToInt32(await count.ExecuteScalarAsync(ct));}
        List<ComercialFormaPagoAdminItem> items=new();using SqlCommand q=new("SELECT fp.id,fp.Clave,fp.Nombre,fp.Familia,fp.RequiereReferencia,fp.PermiteCambio,fp.Activo,ISNULL(rel.Disponible,0),rel.ClaveFiscal,rel.MetodoFiscal,fp.FechaActualizacion "+filtered+" ORDER BY fp.Nombre OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY",c);
        Search(q,idEmpresa,term);Add(q,"@S",SqlDbType.UniqueIdentifier,idSucursal);Page(q,page,pageSize);using SqlDataReader r=await q.ExecuteReaderAsync(ct);
        while(await r.ReadAsync(ct))items.Add(new(r.GetGuid(0),r.GetString(1),r.GetString(2),(ComercialFormaPagoFamilia)r.GetByte(3),r.GetBoolean(4),r.GetBoolean(5),r.GetBoolean(6),idSucursal,r.GetBoolean(7),r.IsDBNull(8)?null:r.GetString(8),r.IsDBNull(9)?null:r.GetString(9),r.GetDateTime(10)));
        return new(items,page,pageSize,total);
    }

    public async Task<Guid> SavePaymentMethodAsync(Guid idEmpresa,Guid actor,ComercialFormaPagoAdminApiRequest request,DateTimeOffset now,CancellationToken ct)
    {
        ValidateTenant(idEmpresa);EnsureGuid(actor,"ACTOR_REQUERIDO");EnsureGuid(request.IdSucursal,"SUCURSAL_REQUERIDA");
        if(!Enum.IsDefined(typeof(ComercialFormaPagoFamilia),request.Familia))throw new ComercialDomainException("FORMA_PAGO_FAMILIA_INVALIDA");
        string key=Required(request.Clave,30,"FORMA_PAGO_CLAVE_REQUERIDA"),name=Required(request.Nombre,160,"FORMA_PAGO_NOMBRE_REQUERIDO");
        string? fiscal=Optional(request.ClaveFiscal,10,"FORMA_PAGO_CLAVE_FISCAL_INVALIDA"),method=Optional(request.MetodoFiscal,10,"FORMA_PAGO_METODO_FISCAL_INVALIDO");
        await using SqlConnection c=await OpenAsync(ct);using SqlTransaction tx=c.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            await EnsureBranchAsync(c,tx,idEmpresa,request.IdSucursal,ct);Guid id=request.Id.GetValueOrDefault();
            if(id==Guid.Empty)
            {
                id=Guid.NewGuid();using SqlCommand insert=new(@"INSERT dbo.ComercialFormasPago(id,idEmpresa,identityKey,Clave,Nombre,Familia,ClaveFiscal,MetodoFiscal,RequiereReferencia,PermiteCambio,Activo,ConfiguracionJson,FechaCreacion,FechaActualizacion,idUsuarioCreacion,idUsuarioActualizacion)
VALUES(@Id,@E,NEWID(),@Key,@Name,@Family,@Fiscal,@Method,@Reference,@Change,@Active,NULL,@Now,@Now,@Actor,@Actor)",c,tx);BindPayment(insert,idEmpresa,id,key,name,request,fiscal,method,actor,now);await insert.ExecuteNonQueryAsync(ct);
            }
            else
            {
                using SqlCommand update=new(@"UPDATE dbo.ComercialFormasPago WITH(UPDLOCK,HOLDLOCK) SET Clave=@Key,Nombre=@Name,Familia=@Family,ClaveFiscal=@Fiscal,MetodoFiscal=@Method,RequiereReferencia=@Reference,PermiteCambio=@Change,Activo=@Active,FechaActualizacion=@Now,idUsuarioActualizacion=@Actor WHERE idEmpresa=@E AND id=@Id",c,tx);BindPayment(update,idEmpresa,id,key,name,request,fiscal,method,actor,now);
                if(await update.ExecuteNonQueryAsync(ct)!=1)throw new ComercialDomainException("FORMA_PAGO_NO_ENCONTRADA");
            }
            using SqlCommand relation=new(@"UPDATE dbo.ComercialFormasPagoSucursales WITH(UPDLOCK,HOLDLOCK) SET Disponible=@Available,ClaveFiscal=@Fiscal,MetodoFiscal=@Method,FechaActualizacion=@Now,idUsuarioActualizacion=@Actor WHERE idEmpresa=@E AND idSucursal=@S AND idFormaPago=@Id;
IF @@ROWCOUNT=0 INSERT dbo.ComercialFormasPagoSucursales(id,idEmpresa,identityKey,idSucursal,idFormaPago,Disponible,ClaveFiscal,MetodoFiscal,idUsuarioCreacion,idUsuarioActualizacion,FechaCreacion,FechaActualizacion) VALUES(NEWID(),@E,NEWID(),@S,@Id,@Available,@Fiscal,@Method,@Actor,@Actor,@Now,@Now);",c,tx);
            Add(relation,"@E",SqlDbType.UniqueIdentifier,idEmpresa);Add(relation,"@S",SqlDbType.UniqueIdentifier,request.IdSucursal);Add(relation,"@Id",SqlDbType.UniqueIdentifier,id);Add(relation,"@Available",SqlDbType.Bit,request.DisponibleSucursal);Add(relation,"@Fiscal",SqlDbType.NVarChar,(object?)fiscal??DBNull.Value);Add(relation,"@Method",SqlDbType.NVarChar,(object?)method??DBNull.Value);Add(relation,"@Actor",SqlDbType.UniqueIdentifier,actor);Add(relation,"@Now",SqlDbType.DateTime2,now.UtcDateTime);await relation.ExecuteNonQueryAsync(ct);
            tx.Commit();return id;
        }
        catch(SqlException ex) when(ex.Number is 2601 or 2627){try{tx.Rollback();}catch{}throw new ComercialDomainException("FORMA_PAGO_CLAVE_DUPLICADA");}
        catch{try{tx.Rollback();}catch{}throw;}
    }

    private void ValidateTenant(Guid idEmpresa){if(idEmpresa==Guid.Empty||idEmpresa!=_tenant.IdEmpresa)throw new ComercialDomainException("COMERCIAL_TENANT_MISMATCH");}
    private async Task<SqlConnection> OpenAsync(CancellationToken ct){SqlConnection c=_connections.CreateConnection(_tenant);await c.OpenAsync(ct);return c;}
    private static async Task EnsureBranchAsync(SqlConnection c,SqlTransaction tx,Guid company,Guid branch,CancellationToken ct){using SqlCommand q=new("SELECT COUNT_BIG(*) FROM dbo.Sucursales WITH(UPDLOCK,HOLDLOCK) WHERE idEmpresa=@E AND id=@S AND ISNULL(borrado,0)=0",c,tx);Add(q,"@E",SqlDbType.UniqueIdentifier,company);Add(q,"@S",SqlDbType.UniqueIdentifier,branch);if(Convert.ToInt64(await q.ExecuteScalarAsync(ct))!=1)throw new ComercialDomainException("SUCURSAL_NO_ENCONTRADA");}
    private static void BindPayment(SqlCommand q,Guid company,Guid id,string key,string name,ComercialFormaPagoAdminApiRequest request,string? fiscal,string? method,Guid actor,DateTimeOffset now){Add(q,"@E",SqlDbType.UniqueIdentifier,company);Add(q,"@Id",SqlDbType.UniqueIdentifier,id);Add(q,"@Key",SqlDbType.NVarChar,key);Add(q,"@Name",SqlDbType.NVarChar,name);Add(q,"@Family",SqlDbType.TinyInt,request.Familia);Add(q,"@Fiscal",SqlDbType.NVarChar,(object?)fiscal??DBNull.Value);Add(q,"@Method",SqlDbType.NVarChar,(object?)method??DBNull.Value);Add(q,"@Reference",SqlDbType.Bit,request.RequiereReferencia);Add(q,"@Change",SqlDbType.Bit,request.PermiteCambio);Add(q,"@Active",SqlDbType.Bit,request.Activo);Add(q,"@Actor",SqlDbType.UniqueIdentifier,actor);Add(q,"@Now",SqlDbType.DateTime2,now.UtcDateTime);}
    private static void BindCash(SqlCommand q,Guid company,Guid id,Guid branch,string code,string name,bool active,Guid actor,DateTimeOffset now){Add(q,"@E",SqlDbType.UniqueIdentifier,company);Add(q,"@Id",SqlDbType.UniqueIdentifier,id);Add(q,"@S",SqlDbType.UniqueIdentifier,branch);Add(q,"@Code",SqlDbType.NVarChar,code);Add(q,"@Name",SqlDbType.NVarChar,name);Add(q,"@Active",SqlDbType.Bit,active);Add(q,"@Actor",SqlDbType.UniqueIdentifier,actor);Add(q,"@Now",SqlDbType.DateTime2,now.UtcDateTime);}
    private static void BindReason(SqlCommand q,Guid company,Guid id,string code,string name,bool defect,bool active,Guid actor,DateTimeOffset now){Add(q,"@E",SqlDbType.UniqueIdentifier,company);Add(q,"@Id",SqlDbType.UniqueIdentifier,id);Add(q,"@Code",SqlDbType.NVarChar,code);Add(q,"@Name",SqlDbType.NVarChar,name);Add(q,"@Defect",SqlDbType.Bit,defect);Add(q,"@Active",SqlDbType.Bit,active);Add(q,"@Actor",SqlDbType.UniqueIdentifier,actor);Add(q,"@Now",SqlDbType.DateTime2,now.UtcDateTime);}
    private static string Required(string? value,int max,string code){string result=(value??string.Empty).Trim();if(result.Length==0||result.Length>max)throw new ComercialDomainException(code);return result;}
    private static string? Optional(string? value,int max,string code){string? result=string.IsNullOrWhiteSpace(value)?null:value.Trim();if(result?.Length>max)throw new ComercialDomainException(code);return result;}
    private static void EnsureGuid(Guid id,string code){if(id==Guid.Empty)throw new ComercialDomainException(code);}
    private static (int,int) Normalize(int page,int size)=>(Math.Max(1,page),Math.Clamp(size,1,50));
    private static void Search(SqlCommand q,Guid company,string term){Add(q,"@E",SqlDbType.UniqueIdentifier,company);Add(q,"@Q",SqlDbType.NVarChar,term);Add(q,"@Like",SqlDbType.NVarChar,$"%{term}%");}
    private static void Page(SqlCommand q,int page,int size){Add(q,"@Skip",SqlDbType.Int,(page-1)*size);Add(q,"@Take",SqlDbType.Int,size);}
    private static void Add(SqlCommand q,string name,SqlDbType type,object value)=>q.Parameters.Add(name,type).Value=value;
}
