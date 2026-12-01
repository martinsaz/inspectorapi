using System.Data;
using System.Data.SqlClient;
using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

public sealed record ComercialPersonnelRow(
    Guid IdUsuario,
    string Nombre,
    Guid IdSucursal,
    bool UsuarioActivo,
    bool VendedorActivo,
    byte? UltimoMovimiento,
    DateTime? UltimoMovimientoUtc,
    DateOnly FechaNegocioLocal);

/// <summary>
/// Administración explícita de la capacidad VENDEDOR y bitácora append-only de
/// asistencia. No infiere capacidades desde roles/puestos ni crea asignaciones
/// durante una consulta.
/// </summary>
public sealed class ComercialPersonnelService
{
    private readonly ITenantSqlConnectionFactory _connections;
    private readonly TenantDatabaseDescriptor _tenant;
    private readonly TimeZoneInfo _businessTimeZone;

    public ComercialPersonnelService(ITenantSqlConnectionFactory connections,TenantDatabaseDescriptor tenant)
    {
        _connections=connections;_tenant=tenant;
        try{_businessTimeZone=TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City");}
        catch(TimeZoneNotFoundException){_businessTimeZone=TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time (Mexico)");}
    }

    public async Task<IReadOnlyList<ComercialPersonnelRow>> QueryAsync(Guid idEmpresa,Guid idSucursal,DateTimeOffset utcNow,CancellationToken ct=default)
    {
        EnsureTenant(idEmpresa);if(idSucursal==Guid.Empty)throw new ComercialDomainException("SUCURSAL_REQUERIDA");
        DateOnly day=BusinessDate(utcNow);
        const string sql=@"
SELECT u.id,LTRIM(RTRIM(CONCAT(ISNULL(u.Nombre,N''),N' ',ISNULL(u.apellidoPaterno,N''),N' ',ISNULL(u.apellidoMaterno,N'')))) Nombre,u.idSucursal,
 CONVERT(bit,CASE WHEN ISNULL(u.borrado,0)=0 AND (ISNULL(u.Estado,0)=1 OR ISNULL(u.Estatus,0)=1) THEN 1 ELSE 0 END) UsuarioActivo,
 CONVERT(bit,CASE WHEN cap.id IS NOT NULL AND cap.Activo=1 AND cap.VigenteDesdeUtc<=@Now AND (cap.VigenteHastaUtc IS NULL OR cap.VigenteHastaUtc>=@Now) THEN 1 ELSE 0 END) VendedorActivo,
 mov.TipoMovimiento,mov.FechaHoraUtc
FROM dbo.Usuarios u
LEFT JOIN dbo.ComercialUsuariosCapacidades cap ON cap.idEmpresa=u.idEmpresa AND cap.idUsuario=u.id AND cap.Capacidad=1
OUTER APPLY(SELECT TOP(1) a.TipoMovimiento,a.FechaHoraUtc FROM dbo.UsuariosAsistenciaMovimientos a
 WHERE a.idEmpresa=u.idEmpresa AND a.idUsuario=u.id AND a.FechaNegocioLocal=@Day ORDER BY a.FechaHoraUtc DESC,a.id DESC) mov
WHERE u.idEmpresa=@Empresa AND u.idSucursal=@Sucursal
ORDER BY u.Nombre,u.apellidoPaterno,u.apellidoMaterno,u.id;";
        await using SqlConnection c=_connections.CreateConnection(_tenant);await c.OpenAsync(ct);using SqlCommand q=new(sql,c);
        Add(q,"@Empresa",SqlDbType.UniqueIdentifier,idEmpresa);Add(q,"@Sucursal",SqlDbType.UniqueIdentifier,idSucursal);Add(q,"@Now",SqlDbType.DateTime2,utcNow.UtcDateTime);Add(q,"@Day",SqlDbType.Date,day.ToDateTime(TimeOnly.MinValue));
        List<ComercialPersonnelRow> rows=new();using SqlDataReader r=await q.ExecuteReaderAsync(ct);while(await r.ReadAsync(ct))rows.Add(new(r.GetGuid(0),r.GetString(1),r.GetGuid(2),r.GetBoolean(3),r.GetBoolean(4),r.IsDBNull(5)?null:r.GetByte(5),r.IsDBNull(6)?null:r.GetDateTime(6),day));return rows;
    }

    public async Task ConfigureSellerAsync(Guid idEmpresa,Guid idSucursal,Guid idUsuario,Guid actor,bool active,DateTimeOffset utcNow,CancellationToken ct=default)
    {
        EnsureTenant(idEmpresa);ValidateIds(idSucursal,idUsuario,actor);
        await using SqlConnection c=_connections.CreateConnection(_tenant);await c.OpenAsync(ct);using SqlTransaction tx=c.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            await EnsureActiveUserAsync(c,tx,idEmpresa,idSucursal,idUsuario,ct);
            const string update=@"UPDATE dbo.ComercialUsuariosCapacidades WITH(UPDLOCK,HOLDLOCK)
SET Activo=@Activo,VigenteDesdeUtc=CASE WHEN @Activo=1 AND Activo=0 THEN @Now ELSE VigenteDesdeUtc END,
 VigenteHastaUtc=CASE WHEN @Activo=1 THEN NULL ELSE @Now END,idUsuarioRegistro=@Actor,FechaActualizacionUtc=@Now
WHERE idEmpresa=@Empresa AND idUsuario=@Usuario AND Capacidad=1;";
            using SqlCommand q=new(update,c,tx);BindCommon(q,idEmpresa,idSucursal,idUsuario,actor,utcNow);Add(q,"@Activo",SqlDbType.Bit,active);int changed=await q.ExecuteNonQueryAsync(ct);
            if(changed==0&&active)
            {
                using SqlCommand insert=new(@"INSERT dbo.ComercialUsuariosCapacidades(id,idEmpresa,identityKey,idUsuario,Capacidad,Activo,VigenteDesdeUtc,VigenteHastaUtc,idUsuarioRegistro,FechaCreacionUtc,FechaActualizacionUtc)
VALUES(NEWID(),@Empresa,NEWID(),@Usuario,1,1,@Now,NULL,@Actor,@Now,@Now);",c,tx);BindCommon(insert,idEmpresa,idSucursal,idUsuario,actor,utcNow);await insert.ExecuteNonQueryAsync(ct);
            }
            tx.Commit();
        }
        catch{try{tx.Rollback();}catch{}throw;}
    }

    public async Task<Guid> RegisterAttendanceAsync(Guid idEmpresa,Guid idSucursal,Guid idUsuario,Guid actor,AsistenciaTipoMovimiento movement,string operationKey,DateTimeOffset utcNow,CancellationToken ct=default)
    {
        EnsureTenant(idEmpresa);ValidateIds(idSucursal,idUsuario,actor);string key=(operationKey??string.Empty).Trim();if(key.Length is 0 or >120)throw new ComercialDomainException("OPERATION_KEY_INVALIDA");
        DateOnly day=BusinessDate(utcNow);await using SqlConnection c=_connections.CreateConnection(_tenant);await c.OpenAsync(ct);using SqlTransaction tx=c.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            using(SqlCommand existing=new("SELECT id,idSucursal,idUsuario,TipoMovimiento FROM dbo.UsuariosAsistenciaMovimientos WITH(UPDLOCK,HOLDLOCK) WHERE idEmpresa=@Empresa AND OperationKey=@Key",c,tx))
            {
                Add(existing,"@Empresa",SqlDbType.UniqueIdentifier,idEmpresa);Add(existing,"@Key",SqlDbType.NVarChar,key,120);
                using SqlDataReader prior=await existing.ExecuteReaderAsync(ct);
                if(await prior.ReadAsync(ct))
                {
                    Guid existingId=prior.GetGuid(0);bool same=prior.GetGuid(1)==idSucursal&&prior.GetGuid(2)==idUsuario&&prior.GetByte(3)==(byte)movement;
                    await prior.CloseAsync();
                    if(!same)throw new ComercialDomainException("ASISTENCIA_OPERATION_KEY_CONFLICT");
                    tx.Commit();return existingId;
                }
            }
            await EnsureActiveUserAsync(c,tx,idEmpresa,idSucursal,idUsuario,ct);
            using(SqlCommand latest=new(@"SELECT TOP(1) TipoMovimiento FROM dbo.UsuariosAsistenciaMovimientos WITH(UPDLOCK,HOLDLOCK)
WHERE idEmpresa=@Empresa AND idUsuario=@Usuario AND FechaNegocioLocal=@Day ORDER BY FechaHoraUtc DESC,id DESC",c,tx)){Add(latest,"@Empresa",SqlDbType.UniqueIdentifier,idEmpresa);Add(latest,"@Usuario",SqlDbType.UniqueIdentifier,idUsuario);Add(latest,"@Day",SqlDbType.Date,day.ToDateTime(TimeOnly.MinValue));object? last=await latest.ExecuteScalarAsync(ct);if(last!=null&&Convert.ToByte(last)==(byte)movement)throw new ComercialDomainException("ASISTENCIA_MOVIMIENTO_CONSECUTIVO");}
            Guid id=Guid.NewGuid();using SqlCommand insert=new(@"INSERT dbo.UsuariosAsistenciaMovimientos(id,idEmpresa,identityKey,idUsuario,idSucursal,TipoMovimiento,FechaHoraUtc,FechaNegocioLocal,Origen,idUsuarioRegistrador,idUsuarioAutorizador,OperationKey,FechaCreacionUtc)
VALUES(@Id,@Empresa,NEWID(),@Usuario,@Sucursal,@Tipo,@Now,@Day,2,@Actor,NULL,@Key,@Now);",c,tx);BindCommon(insert,idEmpresa,idSucursal,idUsuario,actor,utcNow);Add(insert,"@Id",SqlDbType.UniqueIdentifier,id);Add(insert,"@Tipo",SqlDbType.TinyInt,(byte)movement);Add(insert,"@Day",SqlDbType.Date,day.ToDateTime(TimeOnly.MinValue));Add(insert,"@Key",SqlDbType.NVarChar,key,120);await insert.ExecuteNonQueryAsync(ct);tx.Commit();return id;
        }
        catch{try{tx.Rollback();}catch{}throw;}
    }

    private static async Task EnsureActiveUserAsync(SqlConnection c,SqlTransaction tx,Guid company,Guid branch,Guid user,CancellationToken ct)
    {using SqlCommand q=new(@"SELECT COUNT_BIG(*) FROM dbo.Usuarios WITH(UPDLOCK,HOLDLOCK) WHERE idEmpresa=@Empresa AND id=@Usuario AND idSucursal=@Sucursal AND ISNULL(borrado,0)=0 AND (ISNULL(Estado,0)=1 OR ISNULL(Estatus,0)=1)",c,tx);Add(q,"@Empresa",SqlDbType.UniqueIdentifier,company);Add(q,"@Usuario",SqlDbType.UniqueIdentifier,user);Add(q,"@Sucursal",SqlDbType.UniqueIdentifier,branch);if(Convert.ToInt64(await q.ExecuteScalarAsync(ct))!=1)throw new ComercialDomainException("VENDEDOR_USUARIO_NO_ELEGIBLE");}
    private void EnsureTenant(Guid idEmpresa){if(idEmpresa==Guid.Empty||idEmpresa!=_tenant.IdEmpresa)throw new ComercialDomainException("COMERCIAL_TENANT_MISMATCH");}
    private static void ValidateIds(Guid branch,Guid user,Guid actor){if(branch==Guid.Empty)throw new ComercialDomainException("SUCURSAL_REQUERIDA");if(user==Guid.Empty)throw new ComercialDomainException("USUARIO_REQUERIDO");if(actor==Guid.Empty)throw new ComercialDomainException("ACTOR_REQUERIDO");}
    private DateOnly BusinessDate(DateTimeOffset utcNow)=>DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utcNow,_businessTimeZone).DateTime);
    private static void BindCommon(SqlCommand q,Guid company,Guid branch,Guid user,Guid actor,DateTimeOffset now){Add(q,"@Empresa",SqlDbType.UniqueIdentifier,company);Add(q,"@Sucursal",SqlDbType.UniqueIdentifier,branch);Add(q,"@Usuario",SqlDbType.UniqueIdentifier,user);Add(q,"@Actor",SqlDbType.UniqueIdentifier,actor);Add(q,"@Now",SqlDbType.DateTime2,now.UtcDateTime);}
    private static void Add(SqlCommand q,string name,SqlDbType type,object value,int size=0){SqlParameter p=q.Parameters.Add(name,type);if(size>0)p.Size=size;p.Value=value;}
}
