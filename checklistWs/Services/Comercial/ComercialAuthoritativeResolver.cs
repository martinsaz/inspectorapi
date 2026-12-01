using System.Data;
using System.Data.SqlClient;
using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

public sealed class ComercialAuthoritativeResolver
{
    private const byte CotizacionAutorizada = 3;
    private readonly ITenantSqlConnectionFactory _connections;
    private readonly TenantDatabaseDescriptor _tenant;
    private readonly IComercialLp08Adapter _lp08;
    public ComercialAuthoritativeResolver(ITenantSqlConnectionFactory connections, TenantDatabaseDescriptor tenant)
    {
        _connections = connections; _tenant = tenant;
        IListaPreciosService prices = new ListaPreciosService(new SqlListaPreciosRepository(connections, tenant));
        _lp08 = new ComercialLp08Adapter(new ComercialLp08Source(prices));
    }

    public async Task<Guid> ResolveActorAsync(string signedUserId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(signedUserId)) throw new ComercialDomainException("CAJERO_NO_AUTENTICADO");
        await using SqlConnection c = await OpenAsync(ct);
        using SqlCommand q = new(@"SELECT TOP(2) id FROM dbo.Usuarios WHERE idEmpresa=@E AND borrado=0 AND (Estado=1 OR Estatus=1) AND (idFirebase=@U OR CONVERT(nvarchar(36),id)=@U) ORDER BY fechaAlta DESC", c);
        Add(q,"@E",SqlDbType.UniqueIdentifier,_tenant.IdEmpresa); AddText(q,"@U",200,signedUserId);
        using SqlDataReader reader=await q.ExecuteReaderAsync(ct);
        if(!await reader.ReadAsync(ct))throw new ComercialDomainException("CAJERO_NO_ENCONTRADO");
        Guid id=reader.GetGuid(0);
        if(await reader.ReadAsync(ct))throw new ComercialDomainException("CAJERO_IDENTIDAD_AMBIGUA");
        return id!=Guid.Empty?id:throw new ComercialDomainException("CAJERO_NO_ENCONTRADO");
    }

    public async Task<ComercialOperacionContexto> ResolveContextAsync(Guid branchId,Guid sellerId, Guid cashierId, Guid cashRegisterId, CancellationToken ct)
    {
        if (branchId==Guid.Empty||cashRegisterId==Guid.Empty) throw new ComercialDomainException("CAJA_REQUERIDA");
        await using SqlConnection c=await OpenAsync(ct);
        string seller=await UserNameAsync(c,sellerId,ct); string cashier=await UserNameAsync(c,cashierId,ct);
        using SqlCommand q=new("SELECT Codigo FROM dbo.ComercialCajas WHERE idEmpresa=@E AND idSucursal=@S AND id=@Id AND Activo=1",c);
        Add(q,"@E",SqlDbType.UniqueIdentifier,_tenant.IdEmpresa);Add(q,"@S",SqlDbType.UniqueIdentifier,branchId);Add(q,"@Id",SqlDbType.UniqueIdentifier,cashRegisterId);
        object? value=await q.ExecuteScalarAsync(ct);
        string cashBox=value as string??throw new ComercialDomainException("CAJA_NO_DISPONIBLE");
        return new(sellerId,seller,cashierId,cashier,cashBox.Trim()){IdCaja=cashRegisterId};
    }

    public async Task ValidateBranchClientAsync(Guid branchId, Guid? clientId, bool clientRequired, CancellationToken ct)
    {
        if(branchId==Guid.Empty)throw new ComercialDomainException("SUCURSAL_REQUERIDA");
        if(clientRequired && (!clientId.HasValue||clientId==Guid.Empty))throw new ComercialDomainException("CLIENTE_REQUERIDO");
        await using SqlConnection c=await OpenAsync(ct);
        if(!await ExistsAsync(c,"dbo.Sucursales",branchId,ct))throw new ComercialDomainException("SUCURSAL_NO_ENCONTRADA");
        if(clientId.HasValue&&clientId!=Guid.Empty&&!await ExistsAsync(c,"dbo.Clientes",clientId.Value,ct,"Activo=1"))throw new ComercialDomainException("CLIENTE_NO_ENCONTRADO");
    }

    public async Task<ComercialCotizacionConversionSnapshot> ResolveAuthorizedQuoteAsync(
        Guid quoteId,
        Guid clientId,
        Guid branchId,
        IReadOnlyList<ComercialLineaApiRequest>? clientLines,
        CancellationToken ct)
    {
        if (quoteId == Guid.Empty) throw new ComercialDomainException("COTIZACION_REQUERIDA");
        await using SqlConnection c=await OpenAsync(ct);
        ComercialCotizacionConversionHeader header;
        using (SqlCommand q=new("SELECT idEmpresa,Estado,idCliente,idSucursal FROM dbo.Cotizaciones WHERE idEmpresa=@E AND id=@Id AND Activo=1 AND FechaArchivado IS NULL",c))
        {
            Add(q,"@E",SqlDbType.UniqueIdentifier,_tenant.IdEmpresa);Add(q,"@Id",SqlDbType.UniqueIdentifier,quoteId);
            using SqlDataReader r=await q.ExecuteReaderAsync(ct);
            if(!await r.ReadAsync(ct))throw new ComercialDomainException("COTIZACION_NO_ENCONTRADA");
            header=new(r.GetGuid(0),r.GetByte(1),r.GetGuid(2),r.IsDBNull(3)?null:r.GetGuid(3));
        }
        ValidateQuoteConversion(header,_tenant.IdEmpresa,clientId,branchId,clientLines?.Count??0);

        List<ComercialLineaCommand> lines=new();
        using (SqlCommand q=new(@"SELECT
p.TipoIdentidad,p.idProductoServicio,p.idVariante,p.idPresentacionVenta,p.Cantidad,p.DescuentoPct,p.PrecioUnitario,
p.idListaPrecio,p.ListaPrecioNivel,p.PrecioBase,p.PrecioLista,p.DescuentoListaPct,p.SubtotalAntesRedondeo,
p.RedondeoModo,p.OrigenPrecio,p.ReglaVersion,p.FechaResolucionUtc,p.CorrelationId,
ps.Tipo,ps.CausaInventario,
CASE WHEN p.TipoIdentidad=3 THEN v.idProductoServicio WHEN p.TipoIdentidad=4 THEN pv.idProductoServicio ELSE ps.id END,
CASE WHEN p.TipoIdentidad=3 THEN v.Activo WHEN p.TipoIdentidad=4 THEN pv.Activo ELSE ps.Activo END,
CASE WHEN p.TipoIdentidad=4 THEN pv.EquivalenciaBase ELSE NULL END
FROM dbo.CotizacionesPartidas p
INNER JOIN dbo.ProductosServicios ps ON ps.idEmpresa=p.idEmpresa AND ps.id=p.idProductoServicio
LEFT JOIN dbo.ProductosServiciosVariantes v ON v.idEmpresa=p.idEmpresa AND v.id=p.idVariante
LEFT JOIN dbo.ProductosServiciosPresentacionesVenta pv ON pv.idEmpresa=p.idEmpresa AND pv.id=p.idPresentacionVenta
WHERE p.idEmpresa=@E AND p.idCotizacion=@Id AND p.Activo=1 AND p.FechaArchivado IS NULL
ORDER BY p.NumeroPartida",c))
        {
            Add(q,"@E",SqlDbType.UniqueIdentifier,_tenant.IdEmpresa);Add(q,"@Id",SqlDbType.UniqueIdentifier,quoteId);
            using SqlDataReader r=await q.ExecuteReaderAsync(ct);
            while(await r.ReadAsync(ct))lines.Add(ReadQuoteLine(r));
        }
        if(lines.Count==0)throw new ComercialDomainException("COTIZACION_SIN_PARTIDAS");
        return new(header.Estado,lines);
    }

    public async Task<ComercialCotizacionPedidoOption> GetAuthorizedQuoteForOrderAsync(Guid quoteId,CancellationToken ct)
    {
        if(quoteId==Guid.Empty)throw new ComercialDomainException("COTIZACION_REQUERIDA");
        await using SqlConnection c=await OpenAsync(ct);
        using SqlCommand q=new(@"SELECT c.id,c.Folio,c.idCliente,ISNULL(cl.Nombre,N''),c.idSucursal,ISNULL(s.Nombre,N''),c.Total,c.Estado
FROM dbo.Cotizaciones c
INNER JOIN dbo.Clientes cl ON cl.idEmpresa=c.idEmpresa AND cl.id=c.idCliente
INNER JOIN dbo.Sucursales s ON s.idEmpresa=c.idEmpresa AND s.id=c.idSucursal
WHERE c.idEmpresa=@E AND c.id=@Id AND c.Activo=1 AND c.FechaArchivado IS NULL",c);
        Add(q,"@E",SqlDbType.UniqueIdentifier,_tenant.IdEmpresa);Add(q,"@Id",SqlDbType.UniqueIdentifier,quoteId);
        using SqlDataReader r=await q.ExecuteReaderAsync(ct);if(!await r.ReadAsync(ct))throw new ComercialDomainException("COTIZACION_NO_ENCONTRADA");
        if(r.GetByte(7)!=CotizacionAutorizada)throw new ComercialDomainException("COTIZACION_NO_AUTORIZADA");
        return new(r.GetGuid(0),r.GetString(1),r.GetGuid(2),r.GetString(3),r.GetGuid(4),r.GetString(5),r.GetDecimal(6));
    }

    public static void ValidateQuoteConversion(
        ComercialCotizacionConversionHeader header,
        Guid expectedTenant,
        Guid expectedClient,
        Guid expectedBranch,
        int suppliedLineCount)
    {
        if(suppliedLineCount!=0)throw new ComercialDomainException("COTIZACION_PARTIDAS_CLIENTE_NO_PERMITIDAS");
        if(header.IdEmpresa!=expectedTenant)throw new ComercialDomainException("COTIZACION_TENANT_MISMATCH");
        if(header.Estado!=CotizacionAutorizada)throw new ComercialDomainException("COTIZACION_NO_AUTORIZADA");
        if(header.IdCliente!=expectedClient)throw new ComercialDomainException("COTIZACION_CLIENTE_MISMATCH");
        if(!header.IdSucursal.HasValue||header.IdSucursal.Value!=expectedBranch)throw new ComercialDomainException("COTIZACION_SUCURSAL_MISMATCH");
    }

    public async Task<IReadOnlyList<ComercialLineaCommand>> ResolveLinesAsync(IReadOnlyList<ComercialLineaApiRequest>? lines, CancellationToken ct)
    {
        if(lines==null||lines.Count==0)throw new ComercialDomainException("PARTIDAS_REQUERIDAS");
        List<ComercialLineaCommand> result=new(lines.Count);
        foreach(ComercialLineaApiRequest line in lines)
        {
            if(line.Cantidad<=0||line.DescuentoAdicionalPct<0||line.DescuentoAdicionalPct>100)throw new ComercialDomainException("PARTIDA_CANTIDAD_DESCUENTO_INVALIDO");
            ComercialIdentidad identity=await ResolveIdentityAsync(line,ct);
            ComercialPrecioSnapshot price=await _lp08.ResolverAsync(_tenant.IdEmpresa,line.ListaPrecioNivel,identity,ct);
            result.Add(new(price,line.Cantidad,line.DescuentoAdicionalPct));
        }
        return result;
    }

    public async Task<IReadOnlyList<ComercialPagoCommand>> ResolvePaymentsAsync(Guid branchId,IReadOnlyList<ComercialPagoApiRequest>? payments,CancellationToken ct)
    {
        List<ComercialPagoCommand> result=new(); await using SqlConnection c=await OpenAsync(ct);
        foreach(ComercialPagoApiRequest p in payments??Array.Empty<ComercialPagoApiRequest>())
        {
            using SqlCommand q=new(@"SELECT fp.Clave,fp.Familia,fp.RequiereReferencia,rel.ClaveFiscal,rel.MetodoFiscal
FROM dbo.ComercialFormasPago fp
INNER JOIN dbo.ComercialFormasPagoSucursales rel ON rel.idEmpresa=fp.idEmpresa AND rel.idFormaPago=fp.id
WHERE fp.idEmpresa=@E AND fp.id=@Id AND fp.Activo=1 AND rel.idSucursal=@S AND rel.Disponible=1",c);
            Add(q,"@E",SqlDbType.UniqueIdentifier,_tenant.IdEmpresa);Add(q,"@Id",SqlDbType.UniqueIdentifier,p.IdFormaPago);Add(q,"@S",SqlDbType.UniqueIdentifier,branchId);
            using SqlDataReader r=await q.ExecuteReaderAsync(ct);if(!await r.ReadAsync(ct))throw new ComercialDomainException("FORMA_PAGO_NO_ENCONTRADA");
            string key=r.GetString(0);var family=(ComercialFormaPagoFamilia)r.GetByte(1);bool reference=r.GetBoolean(2);
            if(reference&&string.IsNullOrWhiteSpace(p.Referencia))throw new ComercialDomainException("PAGO_REFERENCIA_REQUERIDA");
            result.Add(new(p.IdFormaPago,key,family,p.Monto,p.Referencia?.Trim()??"",r.IsDBNull(3)?null:r.GetString(3),r.IsDBNull(4)?null:r.GetString(4)));
        }
        return result;
    }

    public async Task<IReadOnlyList<ComercialDocumentoAplicacionCommand>> ResolveDocumentsAsync(IReadOnlyList<ComercialDocumentoApiRequest>? documents,CancellationToken ct)
    {
        List<ComercialDocumentoAplicacionCommand> result=new();await using SqlConnection c=await OpenAsync(ct);
        foreach(ComercialDocumentoApiRequest d in documents??Array.Empty<ComercialDocumentoApiRequest>())
        {
            using SqlCommand q=new("SELECT Tipo,Estado,Folio,ImporteOriginal,ImporteDisponible FROM dbo.ComercialDocumentos WHERE idEmpresa=@E AND id=@Id",c);
            Add(q,"@E",SqlDbType.UniqueIdentifier,_tenant.IdEmpresa);Add(q,"@Id",SqlDbType.UniqueIdentifier,d.IdDocumento);
            using SqlDataReader r=await q.ExecuteReaderAsync(ct);if(!await r.ReadAsync(ct))throw new ComercialDomainException("DOCUMENTO_NO_ENCONTRADO");
            var snapshot=new ComercialDocumentoSnapshot(d.IdDocumento,(ComercialDocumentoTipo)r.GetByte(0),(ComercialDocumentoEstado)r.GetByte(1),r.GetString(2),r.GetDecimal(3),r.GetDecimal(4));
            result.Add(new(snapshot,snapshot.ImporteDisponible));
        }
        return result;
    }

    public async Task<ComercialMotivoDevolucionOption> ResolveReasonAsync(Guid id,CancellationToken ct)
    {
        await using SqlConnection c=await OpenAsync(ct);using SqlCommand q=new("SELECT Codigo,Nombre,Activo FROM dbo.ComercialMotivosDevolucion WHERE idEmpresa=@E AND id=@Id",c);
        Add(q,"@E",SqlDbType.UniqueIdentifier,_tenant.IdEmpresa);Add(q,"@Id",SqlDbType.UniqueIdentifier,id);
        using SqlDataReader r=await q.ExecuteReaderAsync(ct);if(!await r.ReadAsync(ct)||!r.GetBoolean(2))throw new ComercialDomainException("MOTIVO_DEVOLUCION_NO_ENCONTRADO");
        return new(id,r.GetString(0),r.GetString(1),true);
    }

    private async Task<ComercialIdentidad> ResolveIdentityAsync(ComercialLineaApiRequest line,CancellationToken ct)
    {
        ComercialTipoIdentidad type=ComercialLp08Mapping.Identity(line.TipoIdentidad);
        await using SqlConnection c=await OpenAsync(ct);
        using SqlCommand q=new(@"SELECT ps.Tipo,ps.CausaInventario,
CASE WHEN @TI=3 THEN v.idProductoServicio WHEN @TI=4 THEN pv.idProductoServicio ELSE ps.id END ChildProduct,
CASE WHEN @TI=3 THEN v.Activo WHEN @TI=4 THEN pv.Activo ELSE ps.Activo END ChildActive,
CASE WHEN @TI=4 THEN pv.EquivalenciaBase ELSE NULL END Equivalencia
FROM dbo.ProductosServicios ps
LEFT JOIN dbo.ProductosServiciosVariantes v ON v.idEmpresa=ps.idEmpresa AND v.id=@Var
LEFT JOIN dbo.ProductosServiciosPresentacionesVenta pv ON pv.idEmpresa=ps.idEmpresa AND pv.id=@Pres
WHERE ps.idEmpresa=@E AND ps.id=@PS AND ps.Activo=1",c);
        Add(q,"@E",SqlDbType.UniqueIdentifier,_tenant.IdEmpresa);Add(q,"@PS",SqlDbType.UniqueIdentifier,line.IdProductoServicio);Add(q,"@TI",SqlDbType.TinyInt,line.TipoIdentidad);
        AddNullable(q,"@Var",SqlDbType.UniqueIdentifier,line.IdVariante);AddNullable(q,"@Pres",SqlDbType.UniqueIdentifier,line.IdPresentacionVenta);
        using SqlDataReader r=await q.ExecuteReaderAsync(ct);if(!await r.ReadAsync(ct))throw new ComercialDomainException("IDENTIDAD_NO_ENCONTRADA");
        if(r.IsDBNull(2)||r.IsDBNull(3))throw new ComercialDomainException("IDENTIDAD_NO_ENCONTRADA");
        byte productType=r.GetByte(0);bool inventory=r.GetBoolean(1);Guid child=r.GetGuid(2);bool active=r.GetBoolean(3);decimal? eq=r.IsDBNull(4)?null:r.GetDecimal(4);
        if(!active||child!=line.IdProductoServicio)throw new ComercialDomainException("IDENTIDAD_TENANT_PRODUCTO_MISMATCH");
        bool shape=type switch{ComercialTipoIdentidad.Producto=>productType==1&&!line.IdVariante.HasValue&&!line.IdPresentacionVenta.HasValue,ComercialTipoIdentidad.Servicio=>productType==2&&!line.IdVariante.HasValue&&!line.IdPresentacionVenta.HasValue,ComercialTipoIdentidad.Variante=>line.IdVariante.HasValue&&!line.IdPresentacionVenta.HasValue,ComercialTipoIdentidad.PresentacionVenta=>line.IdPresentacionVenta.HasValue&&!line.IdVariante.HasValue,_=>false};
        if(!shape)throw new ComercialDomainException("IDENTIDAD_FORMA_INVALIDA");
        return new(type,line.IdProductoServicio,productType,line.IdVariante,line.IdPresentacionVenta,eq,inventory);
    }

    private ComercialLineaCommand ReadQuoteLine(SqlDataReader r)
    {
        for(int index=0;index<=22;index++)
            if(index is not (2 or 3 or 10 or 11 or 22) && r.IsDBNull(index))
                throw new ComercialDomainException("COTIZACION_SNAPSHOT_INCOMPLETO");
        ComercialTipoIdentidad type=ComercialLp08Mapping.Identity(r.GetByte(0));
        Guid product=r.GetGuid(1);Guid? variant=r.IsDBNull(2)?null:r.GetGuid(2);Guid? presentation=r.IsDBNull(3)?null:r.GetGuid(3);
        Guid child=r.GetGuid(20);bool childActive=r.GetBoolean(21);
        bool shape=type switch
        {
            ComercialTipoIdentidad.Producto=>r.GetByte(18)==1&&!variant.HasValue&&!presentation.HasValue,
            ComercialTipoIdentidad.Servicio=>r.GetByte(18)==2&&!variant.HasValue&&!presentation.HasValue,
            ComercialTipoIdentidad.Variante=>variant.HasValue&&!presentation.HasValue,
            ComercialTipoIdentidad.PresentacionVenta=>presentation.HasValue&&!variant.HasValue,
            _=>false
        };
        if(!shape||!childActive||child!=product)throw new ComercialDomainException("COTIZACION_IDENTIDAD_NO_VIGENTE");
        var identity=new ComercialIdentidad(type,product,r.GetByte(18),variant,presentation,r.IsDBNull(22)?null:r.GetDecimal(22),r.GetBoolean(19));
        var price=new ComercialPrecioSnapshot(
            _tenant.IdEmpresa,r.GetGuid(7),r.GetByte(8),r.GetByte(8),identity,r.GetDecimal(9),
            r.IsDBNull(10)?null:r.GetDecimal(10),r.IsDBNull(11)?null:r.GetDecimal(11),r.GetDecimal(12),r.GetByte(13),
            r.GetDecimal(6),r.GetString(14),r.GetString(15),r.GetDateTime(16),r.GetGuid(17));
        return new(price,r.GetDecimal(4),r.GetDecimal(5));
    }

    private async Task<string>UserNameAsync(SqlConnection c,Guid id,CancellationToken ct){using SqlCommand q=new("SELECT TOP(1) LTRIM(RTRIM(CONCAT(ISNULL(Nombre,''),' ',ISNULL(apellidoPaterno,''),' ',ISNULL(apellidoMaterno,'')))) FROM dbo.Usuarios WHERE idEmpresa=@E AND id=@Id AND borrado=0 AND (Estado=1 OR Estatus=1)",c);Add(q,"@E",SqlDbType.UniqueIdentifier,_tenant.IdEmpresa);Add(q,"@Id",SqlDbType.UniqueIdentifier,id);object? v=await q.ExecuteScalarAsync(ct);return v is string s&&!string.IsNullOrWhiteSpace(s)?s:throw new ComercialDomainException("USUARIO_NO_ENCONTRADO");}
    private async Task<bool>ExistsAsync(SqlConnection c,string table,Guid id,CancellationToken ct,string extra="1=1"){using SqlCommand q=new($"SELECT CASE WHEN EXISTS(SELECT 1 FROM {table} WHERE idEmpresa=@E AND id=@Id AND {extra}) THEN 1 ELSE 0 END",c);Add(q,"@E",SqlDbType.UniqueIdentifier,_tenant.IdEmpresa);Add(q,"@Id",SqlDbType.UniqueIdentifier,id);return Convert.ToInt32(await q.ExecuteScalarAsync(ct))==1;}
    private async Task<SqlConnection>OpenAsync(CancellationToken ct){SqlConnection c=_connections.CreateConnection(_tenant);await c.OpenAsync(ct);return c;}
    private static void Add(SqlCommand c,string n,SqlDbType t,object v)=>c.Parameters.Add(n,t).Value=v;
    private static void AddNullable(SqlCommand c,string n,SqlDbType t,object? v)=>c.Parameters.Add(n,t).Value=v??DBNull.Value;
    private static void AddText(SqlCommand c,string n,int size,string v)=>c.Parameters.Add(n,SqlDbType.NVarChar,size).Value=v.Trim();
}
