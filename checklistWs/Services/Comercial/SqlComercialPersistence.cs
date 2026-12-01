using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

internal interface ISqlComercialTransaction
{
    SqlConnection Connection { get; }
    SqlTransaction Transaction { get; }
}

public sealed class SqlComercialTransactionFactory : IComercialTransactionFactory
{
    private readonly ITenantSqlConnectionFactory _connections;
    public SqlComercialTransactionFactory(ITenantSqlConnectionFactory connections) => _connections = connections;

    public Task<IComercialTransaction> BeginSerializableAsync(CancellationToken cancellationToken = default)
        => Task.FromException<IComercialTransaction>(new ComercialDomainException("COMERCIAL_TENANT_CONTEXT_REQUIRED"));

    public async Task<IComercialTransaction> BeginSerializableAsync(TenantDatabaseDescriptor tenant, CancellationToken cancellationToken = default)
    {
        if (tenant == null || tenant.IdEmpresa == Guid.Empty) throw new ComercialDomainException("COMERCIAL_TENANT_CONTEXT_REQUIRED");
        SqlConnection connection = _connections.CreateConnection(tenant);
        await connection.OpenAsync(cancellationToken);
        SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        return new SqlComercialTransaction(connection, transaction);
    }

    private sealed class SqlComercialTransaction : IComercialTransaction, ISqlComercialTransaction
    {
        private bool _completed;
        public SqlComercialTransaction(SqlConnection connection, SqlTransaction transaction) { Connection = connection; Transaction = transaction; }
        public SqlConnection Connection { get; }
        public SqlTransaction Transaction { get; }
        public async Task CommitAsync(CancellationToken cancellationToken = default) { await Transaction.CommitAsync(cancellationToken); _completed = true; }
        public async Task RollbackAsync(CancellationToken cancellationToken = default) { if (!_completed) await Transaction.RollbackAsync(cancellationToken); _completed = true; }
        public async ValueTask DisposeAsync()
        {
            if (!_completed) { try { await Transaction.RollbackAsync(); } catch { } }
            await Transaction.DisposeAsync();
            await Connection.DisposeAsync();
        }
    }
}

public sealed class SqlComercialInventoryWriter : IComercialInventoryWriter
{
    private readonly IInventarioScopeLedgerService _ledger;
    private readonly ComercialInventoryV1Adapter _adapter;
    public SqlComercialInventoryWriter(IInventarioScopeLedgerService ledger, ComercialInventoryV1Adapter adapter) { _ledger = ledger; _adapter = adapter; }

    public Task ApplyAsync(ComercialEfectoInventario effect, IComercialTransaction transaction, CancellationToken cancellationToken = default)
        => Task.FromException(new ComercialDomainException("COMERCIAL_INVENTORY_ORIGIN_REQUIRED"));

    public async Task ApplyAsync(ComercialEfectoInventario effect, Guid originId, Guid authenticatedUserId, IComercialTransaction transaction, CancellationToken cancellationToken = default)
    {
        ISqlComercialTransaction sql = RequireSql(transaction);
        await _ledger.ApplyMovementAsync(sql.Connection, sql.Transaction,
            _adapter.Map(effect, originId, null, authenticatedUserId), cancellationToken);
    }

    private static ISqlComercialTransaction RequireSql(IComercialTransaction transaction)
        => transaction as ISqlComercialTransaction ?? throw new ComercialDomainException("COMERCIAL_SQL_TRANSACTION_REQUIRED");
}

public sealed class SqlComercialStore : IComercialStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<Guid?> FindOperationAsync(Guid idEmpresa, string operationType, string operationKey, IComercialTransaction transaction, CancellationToken cancellationToken = default)
    {
        ISqlComercialTransaction sql = RequireSql(transaction);
        using SqlCommand command = Command(sql, @"SELECT TOP (1) idEntidadResultado FROM dbo.ComercialOperaciones WITH (UPDLOCK, HOLDLOCK) WHERE idEmpresa=@IdEmpresa AND TipoOperacion=@Tipo AND OperationKey=@Key AND Estado=2");
        Add(command, "@IdEmpresa", SqlDbType.UniqueIdentifier, idEmpresa);
        AddText(command, "@Tipo", 40, operationType);
        AddText(command, "@Key", 120, operationKey);
        object? value = await command.ExecuteScalarAsync(cancellationToken);
        return value == null || value == DBNull.Value ? null : (Guid)value;
    }

    public async Task<Guid?> FindOperationAsync(Guid idEmpresa, string operationType, string operationKey, string payloadHash, IComercialTransaction transaction, CancellationToken cancellationToken = default)
    {
        ISqlComercialTransaction sql=RequireSql(transaction);
        using SqlCommand command=Command(sql,"SELECT TOP(1) idEntidadResultado,PayloadHash FROM dbo.ComercialOperaciones WITH (UPDLOCK,HOLDLOCK) WHERE idEmpresa=@E AND TipoOperacion=@T AND OperationKey=@K AND Estado=2");
        Add(command,"@E",SqlDbType.UniqueIdentifier,idEmpresa);AddText(command,"@T",40,operationType);AddText(command,"@K",120,operationKey);
        using SqlDataReader reader=await command.ExecuteReaderAsync(cancellationToken);if(!await reader.ReadAsync(cancellationToken))return null;
        if(!string.Equals(reader.GetString(1),payloadHash,StringComparison.Ordinal))throw new ComercialDomainException("IDEMPOTENCY_CONFLICT");
        return reader.GetGuid(0);
    }

    public async Task<Guid> InsertPedidoAsync(PedidoPlan plan, IComercialTransaction transaction, CancellationToken cancellationToken = default)
    {
        ISqlComercialTransaction sql = RequireSql(transaction);
        Guid id = Guid.NewGuid();
        ComercialPrecioSnapshot price = CommonPrice(plan.Lineas);
        using (SqlCommand command = Command(sql, @"
INSERT dbo.PedidosClientes (id,idEmpresa,identityKey,Folio,Estado,idCliente,idSucursal,idCotizacionOrigen,idVendedor,VendedorNombreSnapshot,idCajero,CajeroNombreSnapshot,idCaja,CajaCodigo,ListaPrecioNivel,idListaPrecio,Observaciones,Subtotal,DescuentoTotal,Total,OperationKey,FechaCreacion,FechaActualizacion)
VALUES (@Id,@IdEmpresa,NEWID(),@Folio,1,@Cliente,@Sucursal,@Cotizacion,@Vendedor,@VendedorNombre,@Cajero,@CajeroNombre,@IdCaja,@Caja,@Nivel,@Lista,N'',@Subtotal,@Descuento,@Total,@Key,SYSUTCDATETIME(),SYSUTCDATETIME())"))
        {
            AddHeader(command, id, plan.IdEmpresa, plan.OperationKey, "PED", plan.Contexto, price);
            Add(command, "@Cliente", SqlDbType.UniqueIdentifier, plan.IdCliente);
            Add(command, "@Sucursal", SqlDbType.UniqueIdentifier, plan.IdSucursal);
            AddNullable(command, "@Cotizacion", SqlDbType.UniqueIdentifier, plan.IdCotizacion);
            AddMoney(command, "@Subtotal", plan.Subtotal); AddMoney(command, "@Descuento", plan.DescuentoTotal); AddMoney(command, "@Total", plan.Total);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        await InsertLinesAsync(sql, "PedidosClientesDetalle", "idPedido", id, plan.IdEmpresa, plan.Lineas, true, cancellationToken);
        return id;
    }

    public async Task<PedidoSnapshot?> GetPedidoAsync(Guid idEmpresa, Guid idPedido, IComercialTransaction transaction, CancellationToken cancellationToken = default)
    {
        ISqlComercialTransaction sql = RequireSql(transaction);
        Guid cliente; Guid sucursal; PedidoClienteEstado estado;
        using (SqlCommand header = Command(sql, "SELECT idCliente,idSucursal,Estado FROM dbo.PedidosClientes WITH (UPDLOCK,HOLDLOCK) WHERE idEmpresa=@E AND id=@Id"))
        {
            Add(header, "@E", SqlDbType.UniqueIdentifier, idEmpresa); Add(header, "@Id", SqlDbType.UniqueIdentifier, idPedido);
            using SqlDataReader reader = await header.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken)) return null;
            cliente = reader.GetGuid(0); sucursal = reader.GetGuid(1); estado = (PedidoClienteEstado)reader.GetByte(2);
        }
        List<PedidoLineaSnapshot> lines = new();
        using (SqlCommand detail = Command(sql, "SELECT id,Estado,Cantidad,CantidadBaseSnapshot,DescuentoPctSnapshot,PrecioUnitarioSnapshot,TotalSnapshot,Lp08Snapshot FROM dbo.PedidosClientesDetalle WHERE idEmpresa=@E AND idPedido=@Id ORDER BY NumeroPartida"))
        {
            Add(detail, "@E", SqlDbType.UniqueIdentifier, idEmpresa); Add(detail, "@Id", SqlDbType.UniqueIdentifier, idPedido);
            using SqlDataReader reader = await detail.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken)) lines.Add(new PedidoLineaSnapshot(reader.GetGuid(0), (PedidoClienteEstado)reader.GetByte(1), ReadLine(reader, 2)));
        }
        return new PedidoSnapshot(idPedido, idEmpresa, cliente, sucursal, estado, lines);
    }

    public async Task CancelPedidoAsync(Guid idEmpresa, Guid idPedido, IComercialTransaction transaction, CancellationToken cancellationToken = default)
    {
        ISqlComercialTransaction sql = RequireSql(transaction);
        using SqlCommand command = Command(sql, "UPDATE dbo.PedidosClientes SET Estado=4,FechaCancelado=SYSUTCDATETIME(),FechaActualizacion=SYSUTCDATETIME() WHERE idEmpresa=@E AND id=@Id AND Estado IN (1,2); UPDATE dbo.PedidosClientesDetalle SET Estado=4 WHERE idEmpresa=@E AND idPedido=@Id AND Estado IN (1,2)");
        Add(command, "@E", SqlDbType.UniqueIdentifier, idEmpresa); Add(command, "@Id", SqlDbType.UniqueIdentifier, idPedido);
        if (await command.ExecuteNonQueryAsync(cancellationToken) == 0) throw new ComercialDomainException("PEDIDO_TRANSICION_CONCURRENTE");
    }

    public Task<Guid> InsertVentaAsync(VentaPlan plan, IComercialTransaction transaction, CancellationToken cancellationToken = default)
        => Task.FromException<Guid>(new ComercialDomainException("COBRO_PLAN_REQUIRED"));

    public async Task<Guid> InsertVentaAsync(VentaPlan plan, ComercialCobroPlan cobro, IComercialTransaction transaction, CancellationToken cancellationToken = default)
    {
        ISqlComercialTransaction sql = RequireSql(transaction);
        if (plan.Contexto == null) throw new ComercialDomainException("VENTA_CONTEXTO_REQUERIDO");
        Guid id = Guid.NewGuid(); ComercialPrecioSnapshot price = CommonPrice(plan.Lineas);
        using (SqlCommand command = Command(sql, @"
INSERT dbo.Ventas (id,idEmpresa,identityKey,Folio,Estado,idSucursal,idCliente,idVendedor,VendedorNombreSnapshot,idCajero,CajeroNombreSnapshot,idCaja,CajaCodigo,RequiereFactura,ListaPrecioNivel,idListaPrecio,Subtotal,DescuentoTotal,Total,TotalPagado,Cambio,OperationKey,FechaVenta,FechaCreacion)
VALUES (@Id,@IdEmpresa,NEWID(),@Folio,1,@Sucursal,@Cliente,@Vendedor,@VendedorNombre,@Cajero,@CajeroNombre,@IdCaja,@Caja,0,@Nivel,@Lista,@Subtotal,@Descuento,@Total,@Pagado,@Cambio,@Key,SYSUTCDATETIME(),SYSUTCDATETIME())"))
        {
            AddHeader(command, id, plan.IdEmpresa, plan.OperationKey, "VTA", plan.Contexto, price);
            Add(command, "@Sucursal", SqlDbType.UniqueIdentifier, plan.IdSucursal); AddNullable(command, "@Cliente", SqlDbType.UniqueIdentifier, plan.IdCliente);
            AddMoney(command, "@Subtotal", plan.Subtotal); AddMoney(command, "@Descuento", plan.DescuentoTotal); AddMoney(command, "@Total", plan.Total);
            AddMoney(command, "@Pagado", cobro.TotalCubierto); AddMoney(command, "@Cambio", cobro.Cambio);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        await InsertLinesAsync(sql, "VentasDetalle", "idVenta", id, plan.IdEmpresa, plan.Lineas, false, cancellationToken);
        foreach (ComercialPagoCommand payment in cobro.Pagos)
        {
            using SqlCommand pay = Command(sql, "INSERT dbo.VentasPagos (id,idEmpresa,idVenta,idFormaPago,ClaveSnapshot,FamiliaSnapshot,ClaveFiscalSnapshot,MetodoFiscalSnapshot,Monto,Referencia,FechaCreacion) VALUES (NEWID(),@E,@V,@F,@C,@Fa,@CF,@MF,@M,@R,SYSUTCDATETIME())");
            Add(pay,"@E",SqlDbType.UniqueIdentifier,plan.IdEmpresa); Add(pay,"@V",SqlDbType.UniqueIdentifier,id); Add(pay,"@F",SqlDbType.UniqueIdentifier,payment.IdFormaPago);
            AddText(pay,"@C",30,payment.Clave); Add(pay,"@Fa",SqlDbType.TinyInt,(byte)payment.Familia); AddNullable(pay,"@CF",SqlDbType.NVarChar,payment.ClaveFiscal);AddNullable(pay,"@MF",SqlDbType.NVarChar,payment.MetodoFiscal); AddMoney(pay,"@M",payment.Monto); AddText(pay,"@R",120,payment.Referencia);
            await pay.ExecuteNonQueryAsync(cancellationToken);
        }
        foreach (VentaPedidoAplicacion app in plan.AplicacionesPedido)
        {
            using SqlCommand link = Command(sql, "INSERT dbo.VentasPedidosAplicaciones (id,idEmpresa,idVenta,idPedido,idPedidoDetalle,CantidadAplicada,FechaCreacion) VALUES (NEWID(),@E,@V,@P,@D,@C,SYSUTCDATETIME())");
            Add(link,"@E",SqlDbType.UniqueIdentifier,plan.IdEmpresa); Add(link,"@V",SqlDbType.UniqueIdentifier,id); Add(link,"@P",SqlDbType.UniqueIdentifier,app.IdPedido); Add(link,"@D",SqlDbType.UniqueIdentifier,app.IdPedidoDetalle); AddDecimal(link,"@C",app.CantidadAplicada);
            await link.ExecuteNonQueryAsync(cancellationToken);
        }
        foreach (ComercialDocumentoAplicacionCommand applied in cobro.Documentos)
        {
            using SqlCommand doc = Command(sql, "UPDATE dbo.ComercialDocumentos SET Estado=2,ImporteDisponible=0,FechaConsumo=SYSUTCDATETIME() WHERE idEmpresa=@E AND id=@D AND Estado=1 AND ImporteDisponible=ImporteOriginal; IF @@ROWCOUNT<>1 THROW 51000,'DOCUMENTO_NO_DISPONIBLE',1; INSERT dbo.ComercialDocumentosMovimientos (id,idEmpresa,idDocumento,TipoMovimiento,idVenta,Monto,CorrelationId,FechaCreacion) VALUES (NEWID(),@E,@D,1,@V,@M,NEWID(),SYSUTCDATETIME())");
            Add(doc,"@E",SqlDbType.UniqueIdentifier,plan.IdEmpresa); Add(doc,"@D",SqlDbType.UniqueIdentifier,applied.Documento.Id); Add(doc,"@V",SqlDbType.UniqueIdentifier,id); AddMoney(doc,"@M",applied.Documento.ImporteDisponible);
            await doc.ExecuteNonQueryAsync(cancellationToken);
        }
        return id;
    }

    public async Task ApplyPedidoLinesAsync(Guid idEmpresa, Guid idPedido, IReadOnlyList<Guid> ids, Guid idVenta, IComercialTransaction transaction, CancellationToken cancellationToken = default)
    {
        ISqlComercialTransaction sql = RequireSql(transaction);
        foreach (Guid detailId in ids)
        {
            using SqlCommand command = Command(sql, "UPDATE dbo.PedidosClientesDetalle SET Estado=3,CantidadSurtida=Cantidad WHERE idEmpresa=@E AND idPedido=@P AND id=@D AND Estado IN (1,2); IF @@ROWCOUNT<>1 THROW 51000,'PEDIDO_PARTIDA_NO_SURTIBLE',1");
            Add(command,"@E",SqlDbType.UniqueIdentifier,idEmpresa); Add(command,"@P",SqlDbType.UniqueIdentifier,idPedido); Add(command,"@D",SqlDbType.UniqueIdentifier,detailId);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        using SqlCommand header = Command(sql, "UPDATE dbo.PedidosClientes SET Estado=3,FechaSurtido=SYSUTCDATETIME(),FechaActualizacion=SYSUTCDATETIME() WHERE idEmpresa=@E AND id=@P AND NOT EXISTS (SELECT 1 FROM dbo.PedidosClientesDetalle WHERE idEmpresa=@E AND idPedido=@P AND Estado<>3)");
        Add(header,"@E",SqlDbType.UniqueIdentifier,idEmpresa); Add(header,"@P",SqlDbType.UniqueIdentifier,idPedido); await header.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<Guid> InsertDevolucionAsync(DevolucionPlan plan, IComercialTransaction transaction, CancellationToken cancellationToken = default)
    {
        ISqlComercialTransaction sql = RequireSql(transaction); Guid id = Guid.NewGuid(); Guid note = Guid.NewGuid();
        using (SqlCommand document = Command(sql, "INSERT dbo.ComercialDocumentos (id,idEmpresa,identityKey,Folio,Tipo,Estado,idSucursalEmision,idCliente,idDevolucionOrigen,ImporteOriginal,ImporteDisponible,FechaEmision,FechaCreacion) SELECT @N,@E,NEWID(),@F,1,1,@S,v.idCliente,NULL,@T,@T,SYSUTCDATETIME(),SYSUTCDATETIME() FROM dbo.Ventas v WHERE v.idEmpresa=@E AND v.id=@V"))
        {
            Add(document,"@N",SqlDbType.UniqueIdentifier,note); Add(document,"@E",SqlDbType.UniqueIdentifier,plan.IdEmpresa); AddText(document,"@F",40,Folio("NC",note,40)); Add(document,"@S",SqlDbType.UniqueIdentifier,plan.IdSucursalOperacion); AddMoney(document,"@T",plan.Total); Add(document,"@V",SqlDbType.UniqueIdentifier,plan.IdVenta);
            if (await document.ExecuteNonQueryAsync(cancellationToken) != 1) throw new ComercialDomainException("VENTA_NO_ENCONTRADA");
        }
        using (SqlCommand command = Command(sql, "INSERT dbo.Devoluciones (id,idEmpresa,identityKey,Folio,idVenta,idSucursalVenta,idSucursalOperacion,idNotaCredito,Estado,idVendedor,VendedorNombreSnapshot,idCajero,CajeroNombreSnapshot,idCaja,CajaCodigo,Total,OperationKey,FechaDevolucion,FechaCreacion) VALUES (@Id,@E,NEWID(),@F,@V,@SV,@SO,@N,1,@Vend,N'',@Caja,N'',@IdCaja,@CajaCodigo,@T,@K,SYSUTCDATETIME(),SYSUTCDATETIME()); UPDATE dbo.ComercialDocumentos SET idDevolucionOrigen=@Id WHERE idEmpresa=@E AND id=@N"))
        {
            Add(command,"@Id",SqlDbType.UniqueIdentifier,id); Add(command,"@E",SqlDbType.UniqueIdentifier,plan.IdEmpresa); AddText(command,"@F",30,Folio("DEV",id,30)); Add(command,"@V",SqlDbType.UniqueIdentifier,plan.IdVenta); Add(command,"@SV",SqlDbType.UniqueIdentifier,plan.IdSucursalVenta); Add(command,"@SO",SqlDbType.UniqueIdentifier,plan.IdSucursalOperacion); Add(command,"@N",SqlDbType.UniqueIdentifier,note); Add(command,"@Vend",SqlDbType.UniqueIdentifier,plan.IdVendedor); Add(command,"@Caja",SqlDbType.UniqueIdentifier,plan.IdCajero);Add(command,"@IdCaja",SqlDbType.UniqueIdentifier,plan.IdCaja); AddText(command,"@CajaCodigo",40,plan.CajaCodigo); AddMoney(command,"@T",plan.Total); AddText(command,"@K",120,plan.OperationKey);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        foreach (DevolucionLineaPlan line in plan.Lineas)
        {
            using SqlCommand detail = Command(sql, "INSERT dbo.DevolucionesDetalle (id,idEmpresa,idDevolucion,idVentaDetalle,idMotivoDevolucion,MotivoCodigoSnapshot,MotivoNombreSnapshot,CantidadSnapshot,CantidadBaseSnapshot,Importe,Observaciones,FechaCreacion) VALUES (NEWID(),@E,@D,@VD,@M,@MC,@MN,@C,@CB,@I,@O,SYSUTCDATETIME())");
            Add(detail,"@E",SqlDbType.UniqueIdentifier,plan.IdEmpresa); Add(detail,"@D",SqlDbType.UniqueIdentifier,id); Add(detail,"@VD",SqlDbType.UniqueIdentifier,line.IdVentaDetalle); Add(detail,"@M",SqlDbType.UniqueIdentifier,line.IdMotivoDevolucion); AddText(detail,"@MC",40,line.MotivoCodigoSnapshot); AddText(detail,"@MN",160,line.MotivoNombreSnapshot); AddDecimal(detail,"@C",line.Cantidad); AddNullableDecimal(detail,"@CB",line.CantidadBaseInventario); AddMoney(detail,"@I",line.Importe); AddText(detail,"@O",500,line.Observaciones);
            await detail.ExecuteNonQueryAsync(cancellationToken);
        }
        return id;
    }

    public async Task RecordOperationAsync(Guid idEmpresa, string operationType, string operationKey, Guid entityId, IComercialTransaction transaction, CancellationToken cancellationToken = default)
    {
        ISqlComercialTransaction sql = RequireSql(transaction);
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{idEmpresa:N}|{operationType}|{operationKey}"))).ToLowerInvariant();
        using SqlCommand command = Command(sql, "INSERT dbo.ComercialOperaciones (id,idEmpresa,TipoOperacion,OperationKey,PayloadHash,idEntidadResultado,Estado,FechaCreacion,FechaActualizacion) VALUES (NEWID(),@E,@T,@K,@H,@R,2,SYSUTCDATETIME(),SYSUTCDATETIME())");
        Add(command,"@E",SqlDbType.UniqueIdentifier,idEmpresa); AddText(command,"@T",40,operationType); AddText(command,"@K",120,operationKey); AddText(command,"@H",64,hash); Add(command,"@R",SqlDbType.UniqueIdentifier,entityId); await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task RecordOperationAsync(Guid idEmpresa,string operationType,string operationKey,string payloadHash,Guid entityId,IComercialTransaction transaction,CancellationToken cancellationToken=default)
    {
        ISqlComercialTransaction sql=RequireSql(transaction);using SqlCommand command=Command(sql,@"INSERT dbo.ComercialOperaciones (id,idEmpresa,TipoOperacion,OperationKey,PayloadHash,Estado,idEntidadResultado,FechaCreacion,FechaActualizacion) VALUES (NEWID(),@E,@T,@K,@H,2,@R,SYSUTCDATETIME(),SYSUTCDATETIME())");
        Add(command,"@E",SqlDbType.UniqueIdentifier,idEmpresa);AddText(command,"@T",40,operationType);AddText(command,"@K",120,operationKey);AddText(command,"@H",64,payloadHash);Add(command,"@R",SqlDbType.UniqueIdentifier,entityId);await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task InsertLinesAsync(ISqlComercialTransaction sql, string table, string parentColumn, Guid parentId, Guid tenant, IReadOnlyList<ComercialLineaPlan> lines, bool order, CancellationToken cancellationToken)
    {
        if (table is not ("PedidosClientesDetalle" or "VentasDetalle")) throw new ComercialDomainException("COMERCIAL_TABLE_INVALID");
        for (int index = 0; index < lines.Count; index++)
        {
            ComercialLineaPlan line = lines[index]; ComercialIdentidad identity = line.Precio.Identidad;
            string extraColumns = order ? ",Estado,CantidadSurtida" : ",SinDevolucion";
            string extraValues = order ? ",1,0" : ",0";
            using SqlCommand command = Command(sql, $"INSERT dbo.{table} (id,idEmpresa,{parentColumn},NumeroPartida,TipoIdentidad,idProductoServicio,idVariante,idPresentacionVenta,CodigoSnapshot,NombreSnapshot,UnidadSnapshot,Cantidad,EquivalenciaBaseSnapshot,CantidadBaseSnapshot,PrecioUnitarioSnapshot,DescuentoPctSnapshot,TotalSnapshot,Lp08Snapshot,FechaCreacion{extraColumns}) VALUES (NEWID(),@E,@P,@N,@TI,@PS,@Var,@Pres,N'',N'',N'',@C,@Eq,@CB,@PU,@DP,@T,@LP,SYSUTCDATETIME(){extraValues})");
            Add(command,"@E",SqlDbType.UniqueIdentifier,tenant); Add(command,"@P",SqlDbType.UniqueIdentifier,parentId); Add(command,"@N",SqlDbType.Int,index+1); Add(command,"@TI",SqlDbType.TinyInt,(byte)identity.TipoIdentidad); Add(command,"@PS",SqlDbType.UniqueIdentifier,identity.IdProductoServicio); AddNullable(command,"@Var",SqlDbType.UniqueIdentifier,identity.IdVariante); AddNullable(command,"@Pres",SqlDbType.UniqueIdentifier,identity.IdPresentacionVenta); AddDecimal(command,"@C",line.Cantidad); AddNullableDecimal(command,"@Eq",identity.EquivalenciaBase); AddNullableDecimal(command,"@CB",line.CantidadBaseInventario); AddMoney(command,"@PU",line.Precio.PrecioFinal); AddDecimal(command,"@DP",line.DescuentoAdicionalPct,9,2); AddMoney(command,"@T",line.Total); Add(command,"@LP",SqlDbType.NVarChar,JsonSerializer.Serialize(line.Precio,JsonOptions));
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    private static ComercialLineaPlan ReadLine(SqlDataReader r, int offset)
    {
        decimal quantity=r.GetDecimal(offset), baseQty=r.IsDBNull(offset+1)?0:r.GetDecimal(offset+1), discount=r.GetDecimal(offset+2), unit=r.GetDecimal(offset+3), total=r.GetDecimal(offset+4);
        ComercialPrecioSnapshot price = JsonSerializer.Deserialize<ComercialPrecioSnapshot>(r.GetString(offset+5),JsonOptions) ?? throw new ComercialDomainException("LP08_SNAPSHOT_INVALID");
        return new ComercialLineaPlan(price,quantity,r.IsDBNull(offset+1)?null:baseQty,discount,quantity*unit,(quantity*unit)-total,total);
    }
    private static ComercialPrecioSnapshot CommonPrice(IReadOnlyList<ComercialLineaPlan> lines)
    {
        ComercialPrecioSnapshot first = lines.FirstOrDefault()?.Precio ?? throw new ComercialDomainException("COMERCIAL_SIN_PARTIDAS");
        if (lines.Any(x => x.Precio.IdListaPrecio != first.IdListaPrecio || x.Precio.ListaEfectiva != first.ListaEfectiva)) throw new ComercialDomainException("COMERCIAL_LISTA_PRECIO_MIXTA");
        return first;
    }
    private static void AddHeader(SqlCommand c, Guid id, Guid tenant, string key, string prefix, ComercialOperacionContexto ctx, ComercialPrecioSnapshot price)
    { Add(c,"@Id",SqlDbType.UniqueIdentifier,id); Add(c,"@IdEmpresa",SqlDbType.UniqueIdentifier,tenant); AddText(c,"@Folio",30,Folio(prefix,id,30)); Add(c,"@Vendedor",SqlDbType.UniqueIdentifier,ctx.IdVendedor); AddText(c,"@VendedorNombre",160,ctx.VendedorNombreSnapshot); Add(c,"@Cajero",SqlDbType.UniqueIdentifier,ctx.IdCajero); AddText(c,"@CajeroNombre",160,ctx.CajeroNombreSnapshot);Add(c,"@IdCaja",SqlDbType.UniqueIdentifier,ctx.IdCaja); AddText(c,"@Caja",40,ctx.CajaCodigo); Add(c,"@Nivel",SqlDbType.TinyInt,(byte)price.ListaEfectiva); Add(c,"@Lista",SqlDbType.UniqueIdentifier,price.IdListaPrecio); AddText(c,"@Key",120,key); }
    private static string Folio(string prefix, Guid id, int maxLength) => $"{prefix}-{id:N}"[..Math.Min(prefix.Length+1+32,maxLength)];
    private static ISqlComercialTransaction RequireSql(IComercialTransaction transaction) => transaction as ISqlComercialTransaction ?? throw new ComercialDomainException("COMERCIAL_SQL_TRANSACTION_REQUIRED");
    private static SqlCommand Command(ISqlComercialTransaction sql,string text)=>new(text,sql.Connection,sql.Transaction);
    private static void Add(SqlCommand c,string n,SqlDbType t,object v){SqlParameter p=c.Parameters.Add(n,t);p.Value=v;}
    private static void AddText(SqlCommand c,string n,int size,string? v){SqlParameter p=c.Parameters.Add(n,SqlDbType.NVarChar,size);p.Value=(v??string.Empty).Trim();}
    private static void AddNullable(SqlCommand c,string n,SqlDbType t,object? v){SqlParameter p=c.Parameters.Add(n,t);p.Value=v??DBNull.Value;}
    private static void AddMoney(SqlCommand c,string n,decimal v){SqlParameter p=c.Parameters.Add(n,SqlDbType.Decimal);p.Precision=18;p.Scale=2;p.Value=v;}
    private static void AddDecimal(SqlCommand c,string n,decimal v,byte precision=28,byte scale=12){SqlParameter p=c.Parameters.Add(n,SqlDbType.Decimal);p.Precision=precision;p.Scale=scale;p.Value=v;}
    private static void AddNullableDecimal(SqlCommand c,string n,decimal? v){SqlParameter p=c.Parameters.Add(n,SqlDbType.Decimal);p.Precision=28;p.Scale=12;p.Value=v.HasValue?v.Value:DBNull.Value;}
}

public sealed class SqlComercialQueryRepository : IComercialQueryRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly ITenantSqlConnectionFactory _connections;
    private readonly TenantDatabaseDescriptor _tenant;
    public SqlComercialQueryRepository(ITenantSqlConnectionFactory connections, TenantDatabaseDescriptor tenant)
    {
        _connections = connections;
        _tenant = tenant;
    }

    public async Task<IReadOnlyList<ComercialFormaPagoOption>> GetPaymentMethodsAsync(Guid idEmpresa, Guid idSucursal, CancellationToken cancellationToken = default)
    {
        ValidateTenant(idEmpresa);
        List<ComercialFormaPagoOption> result = new();
        await using SqlConnection connection = _connections.CreateConnection(_tenant);
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = new(@"SELECT fp.id,fp.Clave,fp.Nombre,fp.Familia,fp.Activo,fp.RequiereReferencia
FROM dbo.ComercialFormasPago fp
INNER JOIN dbo.ComercialFormasPagoSucursales rel ON rel.idEmpresa=fp.idEmpresa AND rel.idFormaPago=fp.id
WHERE fp.idEmpresa=@E AND fp.Activo=1 AND rel.idSucursal=@S AND rel.Disponible=1
ORDER BY fp.Nombre", connection);
        command.Parameters.Add("@E", SqlDbType.UniqueIdentifier).Value = idEmpresa;
        command.Parameters.Add("@S", SqlDbType.UniqueIdentifier).Value = idSucursal;
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            result.Add(new ComercialFormaPagoOption(reader.GetGuid(0),reader.GetString(1),reader.GetString(2),(ComercialFormaPagoFamilia)reader.GetByte(3),reader.GetBoolean(4),reader.GetBoolean(5)));
        return result;
    }

    public async Task<IReadOnlyList<ComercialMotivoDevolucionOption>> GetReturnReasonsAsync(Guid idEmpresa, CancellationToken cancellationToken = default)
    {
        ValidateTenant(idEmpresa);
        List<ComercialMotivoDevolucionOption> result = new();
        await using SqlConnection connection = _connections.CreateConnection(_tenant);
        await connection.OpenAsync(cancellationToken);
        using SqlCommand command = new("SELECT id,Codigo,Nombre,Activo FROM dbo.ComercialMotivosDevolucion WHERE idEmpresa=@E AND Activo=1 ORDER BY Nombre", connection);
        command.Parameters.Add("@E", SqlDbType.UniqueIdentifier).Value = idEmpresa;
        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) result.Add(new(reader.GetGuid(0),reader.GetString(1),reader.GetString(2),reader.GetBoolean(3)));
        return result;
    }

    public async Task<PedidoSnapshot?> GetOrderAsync(Guid idEmpresa, Guid idPedido, CancellationToken cancellationToken = default)
    {
        ValidateTenant(idEmpresa);
        SqlComercialTransactionFactory factory = new(_connections);
        await using IComercialTransaction transaction = await factory.BeginSerializableAsync(_tenant, cancellationToken);
        try
        {
            PedidoSnapshot? result = await new SqlComercialStore().GetPedidoAsync(idEmpresa,idPedido,transaction,cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch { await transaction.RollbackAsync(cancellationToken); throw; }
    }

    public async Task<VentaSnapshot?> GetSaleAsync(Guid idEmpresa, Guid idVenta, CancellationToken cancellationToken = default)
    {
        ValidateTenant(idEmpresa);
        await using SqlConnection connection = _connections.CreateConnection(_tenant);
        await connection.OpenAsync(cancellationToken);
        Guid branch; bool cancelled; DateTime date;
        using (SqlCommand header = new("SELECT idSucursal,Estado,FechaVenta FROM dbo.Ventas WHERE idEmpresa=@E AND id=@V", connection))
        {
            header.Parameters.Add("@E",SqlDbType.UniqueIdentifier).Value=idEmpresa; header.Parameters.Add("@V",SqlDbType.UniqueIdentifier).Value=idVenta;
            using SqlDataReader reader=await header.ExecuteReaderAsync(cancellationToken); if(!await reader.ReadAsync(cancellationToken))return null;
            branch=reader.GetGuid(0);cancelled=reader.GetByte(1)==2;date=reader.GetDateTime(2);
        }
        List<VentaLineaSnapshot> lines=new();
        using (SqlCommand detail = new(@"SELECT d.id,d.Cantidad,d.CantidadBaseSnapshot,d.DescuentoPctSnapshot,d.PrecioUnitarioSnapshot,d.TotalSnapshot,d.Lp08Snapshot,d.SinDevolucion,ISNULL(x.Devuelta,0)
FROM dbo.VentasDetalle d LEFT JOIN (SELECT idEmpresa,idVentaDetalle,SUM(CantidadSnapshot) Devuelta FROM dbo.DevolucionesDetalle GROUP BY idEmpresa,idVentaDetalle) x ON x.idEmpresa=d.idEmpresa AND x.idVentaDetalle=d.id
WHERE d.idEmpresa=@E AND d.idVenta=@V ORDER BY d.NumeroPartida", connection))
        {
            detail.Parameters.Add("@E",SqlDbType.UniqueIdentifier).Value=idEmpresa;detail.Parameters.Add("@V",SqlDbType.UniqueIdentifier).Value=idVenta;
            using SqlDataReader reader=await detail.ExecuteReaderAsync(cancellationToken);
            while(await reader.ReadAsync(cancellationToken))
            {
                ComercialPrecioSnapshot price=JsonSerializer.Deserialize<ComercialPrecioSnapshot>(reader.GetString(6),JsonOptions)??throw new ComercialDomainException("LP08_SNAPSHOT_INVALID");
                decimal quantity=reader.GetDecimal(1), unit=reader.GetDecimal(4), total=reader.GetDecimal(5);
                ComercialLineaPlan line=new(price,quantity,reader.IsDBNull(2)?null:reader.GetDecimal(2),reader.GetDecimal(3),quantity*unit,(quantity*unit)-total,total);
                lines.Add(new VentaLineaSnapshot(reader.GetGuid(0),line,reader.GetDecimal(8),reader.GetBoolean(7)));
            }
        }
        return new VentaSnapshot(idVenta,idEmpresa,branch,cancelled,date,lines);
    }

    public async Task<ComercialPagedResult<ComercialPedidoListItem>> GetOrdersAsync(Guid idEmpresa,string search,int page,int pageSize,CancellationToken cancellationToken=default)
    {
        ValidateTenant(idEmpresa);(page,pageSize)=Page(page,pageSize);string term=(search??"").Trim();
        await using SqlConnection connection=_connections.CreateConnection(_tenant);await connection.OpenAsync(cancellationToken);
        const string from=@" FROM dbo.PedidosClientes p INNER JOIN dbo.Clientes c ON c.idEmpresa=p.idEmpresa AND c.id=p.idCliente INNER JOIN dbo.Sucursales s ON s.idEmpresa=p.idEmpresa AND s.id=p.idSucursal WHERE p.idEmpresa=@E AND (@Q=N'' OR p.Folio LIKE @Like OR c.Nombre LIKE @Like)";
        int total=await CountAsync(connection,"SELECT COUNT(1)"+from,idEmpresa,term,cancellationToken);List<ComercialPedidoListItem> items=new();
        using SqlCommand command=new("SELECT p.id,p.Folio,c.Nombre,s.Nombre,p.Estado,p.Total,p.FechaCreacion"+from+" ORDER BY p.FechaCreacion DESC OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY",connection);
        AddPage(command,idEmpresa,term,page,pageSize);using SqlDataReader reader=await command.ExecuteReaderAsync(cancellationToken);
        while(await reader.ReadAsync(cancellationToken))items.Add(new(reader.GetGuid(0),reader.GetString(1),reader.GetString(2),reader.GetString(3),(PedidoClienteEstado)reader.GetByte(4),reader.GetDecimal(5),reader.GetDateTime(6)));
        return new(items,page,pageSize,total);
    }

    public async Task<ComercialPagedResult<ComercialVentaListItem>> FindSalesAsync(Guid idEmpresa,string search,int page,int pageSize,CancellationToken cancellationToken=default)
    {
        ValidateTenant(idEmpresa);(page,pageSize)=Page(page,pageSize);string term=(search??"").Trim();
        await using SqlConnection connection=_connections.CreateConnection(_tenant);await connection.OpenAsync(cancellationToken);
        const string from=@" FROM dbo.Ventas v LEFT JOIN dbo.Clientes c ON c.idEmpresa=v.idEmpresa AND c.id=v.idCliente INNER JOIN dbo.Sucursales s ON s.idEmpresa=v.idEmpresa AND s.id=v.idSucursal WHERE v.idEmpresa=@E AND (@Q=N'' OR v.Folio LIKE @Like OR ISNULL(c.Nombre,N'') LIKE @Like)";
        int total=await CountAsync(connection,"SELECT COUNT(1)"+from,idEmpresa,term,cancellationToken);List<ComercialVentaListItem> items=new();
        using SqlCommand command=new("SELECT v.id,v.Folio,ISNULL(c.Nombre,N'Público general'),s.Nombre,v.Total,v.FechaVenta,v.Estado"+from+" ORDER BY v.FechaVenta DESC OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY",connection);
        AddPage(command,idEmpresa,term,page,pageSize);using SqlDataReader reader=await command.ExecuteReaderAsync(cancellationToken);
        while(await reader.ReadAsync(cancellationToken))items.Add(new(reader.GetGuid(0),reader.GetString(1),reader.GetString(2),reader.GetString(3),reader.GetDecimal(4),reader.GetDateTime(5),reader.GetByte(6)==2));
        return new(items,page,pageSize,total);
    }

    private static (int Page,int Size) Page(int page,int size)=>(Math.Max(1,page),Math.Clamp(size,1,50));
    private static void AddPage(SqlCommand command,Guid tenant,string term,int page,int size){command.Parameters.Add("@E",SqlDbType.UniqueIdentifier).Value=tenant;command.Parameters.Add("@Q",SqlDbType.NVarChar,160).Value=term;command.Parameters.Add("@Like",SqlDbType.NVarChar,164).Value=$"%{term}%";command.Parameters.Add("@Skip",SqlDbType.Int).Value=(page-1)*size;command.Parameters.Add("@Take",SqlDbType.Int).Value=size;}
    private static async Task<int> CountAsync(SqlConnection connection,string sql,Guid tenant,string term,CancellationToken ct){using SqlCommand command=new(sql,connection);command.Parameters.Add("@E",SqlDbType.UniqueIdentifier).Value=tenant;command.Parameters.Add("@Q",SqlDbType.NVarChar,160).Value=term;command.Parameters.Add("@Like",SqlDbType.NVarChar,164).Value=$"%{term}%";return Convert.ToInt32(await command.ExecuteScalarAsync(ct));}

    private void ValidateTenant(Guid idEmpresa)
    {
        if(idEmpresa==Guid.Empty||_tenant.IdEmpresa!=idEmpresa)throw new ComercialDomainException("COMERCIAL_TENANT_MISMATCH");
    }
}
