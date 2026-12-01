using checklistWs.Models.Comercial;
using checklistWs.Services.Comercial;
using checklistWs.Services.Tenant;
using Microsoft.AspNetCore.Mvc;

namespace checklistWs.Controllers.Ventas;

[ApiController]
[Route("api/Comercial")]
public sealed class ComercialController : ControllerBase
{
    private readonly IConfiguration _configuration; private readonly ITenantDatabaseResolver _tenantResolver;
    private readonly ITenantSqlConnectionFactory _connections; private readonly IProductosServiciosAuthorizationService _authorization;
    private readonly IComercialCompatibilityGate _gate; private readonly IProductosServiciosCompatibilityGate _officialSchemaGate;
    private readonly IInventarioScopeLedgerService _ledger; private readonly IComercialReturnPolicyProvider _returnPolicy; private readonly ILogger<ComercialController> _logger;
    private readonly ComercialPaymentCapabilityRegistry _paymentCapabilities;
    public ComercialController(IConfiguration configuration,ITenantDatabaseResolver tenantResolver,ITenantSqlConnectionFactory connections,
        IProductosServiciosAuthorizationService authorization,IComercialCompatibilityGate gate,IProductosServiciosCompatibilityGate officialSchemaGate,IInventarioScopeLedgerService ledger,
        IComercialReturnPolicyProvider returnPolicy,ComercialPaymentCapabilityRegistry paymentCapabilities,ILogger<ComercialController> logger)
    {_configuration=configuration;_tenantResolver=tenantResolver;_connections=connections;_authorization=authorization;_gate=gate;_officialSchemaGate=officialSchemaGate;_ledger=ledger;_returnPolicy=returnPolicy;_paymentCapabilities=paymentCapabilities;_logger=logger;}

    [HttpGet("runtime/{flow}")]
    public async Task<IActionResult> Runtime(string flow)=>await ExecuteAsync(flow,false,ctx=>Task.FromResult<IActionResult>(Ok(new{ready=true,scope=DatabaseScopes.Comercial,version=ComercialV3SchemaContractFactory.Version,asistenciaVersion=AsistenciaSchemaContractFactory.Version})),null);

    [HttpGet("opciones/{flow}")]
    public async Task<IActionResult> Options(string flow,Guid? idSucursal=null)=>await ExecuteAsync(flow,false,async ctx=>
    {
        IComercialQueryRepository repo=new SqlComercialQueryRepository(_connections,ctx.Descriptor);
        object result=flow.ToLowerInvariant() switch
        {
            "nueva"=>await NewSaleOptionsAsync(ctx,repo,idSucursal),
            "devoluciones"=>new{motivos=await repo.GetReturnReasonsAsync(ctx.IdEmpresa,RequestAborted),cajas=await CashOptionsAsync(ctx,idSucursal)},
            "pedidos"=>new{cajas=await CashOptionsAsync(ctx,idSucursal)},
            _=>new{}
        };return Ok(result);
    },null);

    [HttpGet("catalogos/{flow}/{kind}")]
    public Task<IActionResult> Catalog(string flow,string kind,string search="",int page=1,int pageSize=20,int nivel=1,Guid? idSucursal=null)=>ExecuteAsync(flow,false,async ctx=>
    {
        ComercialCatalogService catalogs=new(_connections,ctx.Descriptor);object result=kind.ToLowerInvariant() switch
        {
            "clientes"=>await catalogs.ClientsAsync(search,page,pageSize,RequestAborted),
            "sucursales"=>await catalogs.BranchesAsync(search,page,pageSize,RequestAborted),
            "identidades"=>await catalogs.IdentitiesAsync(search,nivel,page,pageSize,RequestAborted),
            "vendedores"=>await SellerCatalogAsync(ctx,idSucursal,page,pageSize),
            _=>throw new ComercialDomainException("CATALOGO_COMERCIAL_INVALIDO")
        };return Ok(result);
    },null);

    [HttpPost("pedidos")]
    public async Task<IActionResult> CreateOrder([FromBody] ComercialPedidoApiRequest request)=>await ExecuteAsync("pedidos",true,async ctx=>
    {
        ComercialAuthoritativeResolver resolver=new(_connections,ctx.Descriptor);Guid cashier=await resolver.ResolveActorAsync(ctx.UserId,RequestAborted);
        await resolver.ValidateBranchClientAsync(request.IdSucursal,request.IdCliente,true,RequestAborted);
        await SellerProvider(ctx.Descriptor).EnsureEligibleAsync(ctx.IdEmpresa,request.IdSucursal,request.IdVendedor,DateTimeOffset.UtcNow,RequestAborted);
        ComercialOperacionContexto operation=await resolver.ResolveContextAsync(request.IdSucursal,request.IdVendedor,cashier,request.IdCaja,RequestAborted);
        byte quoteState=0;IReadOnlyList<ComercialLineaCommand> lines;
        if(request.IdCotizacion.HasValue)
        {
            ComercialCotizacionConversionSnapshot quote=await resolver.ResolveAuthorizedQuoteAsync(request.IdCotizacion.Value,request.IdCliente,request.IdSucursal,request.Lineas,RequestAborted);
            quoteState=quote.Estado;lines=quote.Lineas;
        }
        else lines=await resolver.ResolveLinesAsync(request.Lineas,RequestAborted);
        var command=new PedidoPlanCommand{IdEmpresa=ctx.IdEmpresa,IdCliente=request.IdCliente,IdSucursal=request.IdSucursal,Contexto=operation,IdCotizacion=request.IdCotizacion,EstadoCotizacion=quoteState,OperationKey=request.OperationKey,Lineas=lines};
        ComercialOperacionResult result=await Orchestrator().CrearPedidoAsync(ctx.Descriptor,new PedidoPlanningService(new ComercialLinePlanner(new ComercialRulesService())).Plan(command),RequestAborted);
        return Ok(result);
    },null);

    [HttpGet("pedidos")]
    public Task<IActionResult> Orders(string search="",int page=1,int pageSize=20)=>ExecuteAsync("pedidos",false,async ctx=>
    {
        IComercialQueryRepository repo=new SqlComercialQueryRepository(_connections,ctx.Descriptor);
        return Ok(await repo.GetOrdersAsync(ctx.IdEmpresa,search,page,pageSize,RequestAborted));
    },null);

    [HttpGet("pedidos/{idPedido:guid}")]
    public Task<IActionResult> Order(Guid idPedido)=>ExecuteAsync("pedidos",false,async ctx=>
    {
        IComercialQueryRepository repo=new SqlComercialQueryRepository(_connections,ctx.Descriptor);
        PedidoSnapshot? result=await repo.GetOrderAsync(ctx.IdEmpresa,idPedido,RequestAborted);
        return result==null?NotFound(new{code="PEDIDO_NO_ENCONTRADO"}):Ok(result);
    },null);

    [HttpGet("pedidos/cotizacion/{idCotizacion:guid}")]
    public Task<IActionResult> QuoteForOrder(Guid idCotizacion)=>ExecuteAsync("pedidos",false,async ctx=>
        Ok(await new ComercialAuthoritativeResolver(_connections,ctx.Descriptor).GetAuthorizedQuoteForOrderAsync(idCotizacion,RequestAborted)),null);

    // Consulta de referencias surtibles desde Nueva Venta. Conserva el permiso
    // exacto de Nueva; no concede acceso a la administración de Pedidos.
    [HttpGet("ventas/pedidos")]
    public Task<IActionResult> SaleOrders(string search="",int page=1,int pageSize=20)=>ExecuteAsync("nueva",false,async ctx=>
    {
        IComercialQueryRepository repo=new SqlComercialQueryRepository(_connections,ctx.Descriptor);
        return Ok(await repo.GetOrdersAsync(ctx.IdEmpresa,search,page,pageSize,RequestAborted));
    },null);

    [HttpGet("ventas/pedidos/{idPedido:guid}")]
    public Task<IActionResult> SaleOrder(Guid idPedido)=>ExecuteAsync("nueva",false,async ctx=>
    {
        IComercialQueryRepository repo=new SqlComercialQueryRepository(_connections,ctx.Descriptor);
        PedidoSnapshot? result=await repo.GetOrderAsync(ctx.IdEmpresa,idPedido,RequestAborted);
        return result==null?NotFound(new{code="PEDIDO_NO_ENCONTRADO"}):Ok(result);
    },null);

    [HttpGet("ventas")]
    public Task<IActionResult> Sales(string search="",int page=1,int pageSize=20)=>ExecuteAsync("devoluciones",false,async ctx=>
    {
        IComercialQueryRepository repo=new SqlComercialQueryRepository(_connections,ctx.Descriptor);
        return Ok(await repo.FindSalesAsync(ctx.IdEmpresa,search,page,pageSize,RequestAborted));
    },null);

    [HttpGet("ventas/{idVenta:guid}")]
    public Task<IActionResult> Sale(Guid idVenta)=>ExecuteAsync("devoluciones",false,async ctx=>
    {
        IComercialQueryRepository repo=new SqlComercialQueryRepository(_connections,ctx.Descriptor);
        VentaSnapshot? result=await repo.GetSaleAsync(ctx.IdEmpresa,idVenta,RequestAborted);
        return result==null?NotFound(new{code="VENTA_NO_ENCONTRADA"}):Ok(result);
    },null);

    [HttpPost("ventas")]
    public async Task<IActionResult> ChargeSale([FromBody] ComercialVentaApiRequest request)=>await ExecuteAsync("nueva",true,async ctx=>
    {
        ComercialAuthoritativeResolver resolver=new(_connections,ctx.Descriptor);Guid cashier=await resolver.ResolveActorAsync(ctx.UserId,RequestAborted);
        await resolver.ValidateBranchClientAsync(request.IdSucursal,request.IdCliente,false,RequestAborted);
        await SellerProvider(ctx.Descriptor).EnsureEligibleAsync(ctx.IdEmpresa,request.IdSucursal,request.IdVendedor,DateTimeOffset.UtcNow,RequestAborted);
        ComercialOperacionContexto operation=await resolver.ResolveContextAsync(request.IdSucursal,request.IdVendedor,cashier,request.IdCaja,RequestAborted);
        IComercialQueryRepository repo=new SqlComercialQueryRepository(_connections,ctx.Descriptor);List<PedidoReferenciaCommand> orders=new();
        foreach(ComercialPedidoReferenciaApiRequest reference in request.Pedidos??Array.Empty<ComercialPedidoReferenciaApiRequest>())
            orders.Add(new(await repo.GetOrderAsync(ctx.IdEmpresa,reference.IdPedido,RequestAborted)??throw new ComercialDomainException("PEDIDO_NO_ENCONTRADO"),reference.IdsPedidoDetalle));
        ComercialOrigenVenta origin=(ComercialOrigenVenta)request.Origen;
        IReadOnlyList<ComercialLineaCommand> saleLines=origin==ComercialOrigenVenta.Libre
            ? await resolver.ResolveLinesAsync(request.Lineas,RequestAborted)
            : Array.Empty<ComercialLineaCommand>();
        var command=new VentaPlanCommand{IdEmpresa=ctx.IdEmpresa,IdSucursal=request.IdSucursal,IdCliente=request.IdCliente,Contexto=operation,Origen=origin,Pedidos=orders,OperationKey=request.OperationKey,Lineas=saleLines};
        VentaPlan plan=new VentaPlanningService(new ComercialLinePlanner(new ComercialRulesService())).Plan(command);
        IReadOnlyList<ComercialPagoCommand> payments=await resolver.ResolvePaymentsAsync(request.IdSucursal,request.Pagos,RequestAborted);
        IReadOnlyList<ComercialDocumentoAplicacionCommand> documents=await resolver.ResolveDocumentsAsync(request.Documentos,RequestAborted);
        ComercialCobroPlan charge=new ComercialPaymentPlanningService().Plan(plan.Total,payments,documents);
        await _paymentCapabilities.ValidateAsync(ctx.IdEmpresa,request.IdSucursal,request.IdCliente,cashier,payments,RequestAborted);
        return Ok(await Orchestrator().CobrarVentaAsync(ctx.Descriptor,plan,charge,cashier,RequestAborted));
    },null);

    [HttpPost("devoluciones")]
    public async Task<IActionResult> CreateReturn([FromBody] ComercialDevolucionApiRequest request)=>await ExecuteAsync("devoluciones",true,async ctx=>
    {
        // La política se resuelve por tenant+sucursal desde el contrato Comercial.
        // Una sucursal sin valor explícito falla cerrada; nunca usa un valor global.
        int days=await _returnPolicy.GetDaysAsync(ctx.Descriptor,request.IdSucursalOperacion,RequestAborted);
        ComercialAuthoritativeResolver resolver=new(_connections,ctx.Descriptor);Guid cashier=await resolver.ResolveActorAsync(ctx.UserId,RequestAborted);
        await resolver.ValidateBranchClientAsync(request.IdSucursalOperacion,null,false,RequestAborted);
        await SellerProvider(ctx.Descriptor).EnsureEligibleAsync(ctx.IdEmpresa,request.IdSucursalOperacion,request.IdVendedor,DateTimeOffset.UtcNow,RequestAborted);
        ComercialOperacionContexto operation=await resolver.ResolveContextAsync(request.IdSucursalOperacion,request.IdVendedor,cashier,request.IdCaja,RequestAborted);
        IComercialQueryRepository repo=new SqlComercialQueryRepository(_connections,ctx.Descriptor);VentaSnapshot sale=await repo.GetSaleAsync(ctx.IdEmpresa,request.IdVenta,RequestAborted)??throw new ComercialDomainException("VENTA_NO_ENCONTRADA");
        List<DevolucionLineaCommand> lines=new();foreach(ComercialDevolucionLineaApiRequest item in request.Lineas??Array.Empty<ComercialDevolucionLineaApiRequest>())
        {VentaLineaSnapshot sold=sale.Lineas.SingleOrDefault(x=>x.Id==item.IdVentaDetalle)??throw new ComercialDomainException("VENTA_PARTIDA_NO_ENCONTRADA");ComercialMotivoDevolucionOption reason=await resolver.ResolveReasonAsync(item.IdMotivoDevolucion,RequestAborted);lines.Add(new(item.IdVentaDetalle,sold.Linea.Cantidad-sold.CantidadDevuelta,reason.Id,reason.Codigo,reason.Nombre,item.Observaciones));}
        var command=new DevolucionPlanCommand{IdEmpresa=ctx.IdEmpresa,Venta=sale,IdSucursalOperacion=request.IdSucursalOperacion,IdVendedor=request.IdVendedor,IdCajero=cashier,IdCaja=operation.IdCaja,CajaCodigo=operation.CajaCodigo,FechaOperacion=DateTime.UtcNow,DiasParaDevolver=days,OperationKey=request.OperationKey,Lineas=lines};
        return Ok(await Orchestrator().CrearDevolucionAsync(ctx.Descriptor,new DevolucionPlanningService(new ComercialRulesService()).Plan(command),cashier,RequestAborted));
    },null);

    [HttpPost("pedidos/{idPedido:guid}/cancelar")]
    public Task<IActionResult> CancelOrder(Guid idPedido,[FromBody] ComercialCancelacionApiRequest request)=>ExecuteAsync("pedidos",true,async ctx=>Ok(await Orchestrator().CancelarPedidoAsync(ctx.Descriptor,ctx.IdEmpresa,idPedido,request.OperationKey,RequestAborted)),null);

    [HttpGet("personal")]
    public Task<IActionResult> Personnel(Guid idSucursal)=>ExecuteAsync("nueva",false,async ctx=>
        Ok(await new ComercialPersonnelService(_connections,ctx.Descriptor).QueryAsync(ctx.IdEmpresa,idSucursal,DateTimeOffset.UtcNow,RequestAborted)),null);

    [HttpPost("personal/capacidad-vendedor")]
    public Task<IActionResult> ConfigureSeller([FromBody] ComercialCapacidadVendedorApiRequest request)=>ExecuteAsync("configuracion",true,async ctx=>
    {
        Guid actor=await new ComercialAuthoritativeResolver(_connections,ctx.Descriptor).ResolveActorAsync(ctx.UserId,RequestAborted);
        await new ComercialPersonnelService(_connections,ctx.Descriptor).ConfigureSellerAsync(ctx.IdEmpresa,request.IdSucursal,request.IdUsuario,actor,request.Activo,DateTimeOffset.UtcNow,RequestAborted);
        return Ok(new{updated=true});
    },null);

    [HttpPost("personal/asistencia")]
    public Task<IActionResult> RegisterAttendance([FromBody] ComercialAsistenciaApiRequest request)=>ExecuteAsync("configuracion",true,async ctx=>
    {
        if(!Enum.IsDefined(typeof(AsistenciaTipoMovimiento),request.TipoMovimiento))throw new ComercialDomainException("ASISTENCIA_TIPO_INVALIDO");
        Guid actor=await new ComercialAuthoritativeResolver(_connections,ctx.Descriptor).ResolveActorAsync(ctx.UserId,RequestAborted);
        Guid id=await new ComercialPersonnelService(_connections,ctx.Descriptor).RegisterAttendanceAsync(ctx.IdEmpresa,request.IdSucursal,request.IdUsuario,actor,(AsistenciaTipoMovimiento)request.TipoMovimiento,request.OperationKey,DateTimeOffset.UtcNow,RequestAborted);
        return Ok(new{id});
    },null);

    [HttpGet("configuracion/politica-devolucion")]
    public Task<IActionResult> ReturnPolicy(Guid idSucursal)=>ExecuteAsync("devoluciones",false,async ctx=>
        Ok(await new ComercialConfigurationService(_connections,ctx.Descriptor).GetReturnPolicyAsync(ctx.IdEmpresa,idSucursal,RequestAborted)),null);

    [HttpPost("configuracion/politica-devolucion")]
    public Task<IActionResult> ConfigureReturnPolicy([FromBody] ComercialPoliticaDevolucionApiRequest request)=>ExecuteAsync("configuracion",true,async ctx=>
    {
        Guid actor=await new ComercialAuthoritativeResolver(_connections,ctx.Descriptor).ResolveActorAsync(ctx.UserId,RequestAborted);
        await new ComercialConfigurationService(_connections,ctx.Descriptor).SetReturnPolicyAsync(ctx.IdEmpresa,request.IdSucursal,request.DiasParaDevolver,actor,DateTimeOffset.UtcNow,RequestAborted);
        return Ok(new{updated=true,idSucursal=request.IdSucursal,diasParaDevolver=request.DiasParaDevolver});
    },null);

    [HttpGet("configuracion/sucursales")]
    public Task<IActionResult> BranchSettings(string search="",int page=1,int pageSize=20)=>ExecuteAsync("configuracion",false,async ctx=>
        Ok(await new ComercialAdministrationService(_connections,ctx.Descriptor).GetBranchSettingsAsync(ctx.IdEmpresa,search,page,pageSize,RequestAborted)),null);

    [HttpGet("configuracion/cajas")]
    public Task<IActionResult> CashRegisters(Guid idSucursal,string search="",int page=1,int pageSize=20)=>ExecuteAsync("configuracion",false,async ctx=>
        Ok(await new ComercialAdministrationService(_connections,ctx.Descriptor).GetCashRegistersAsync(ctx.IdEmpresa,idSucursal,search,page,pageSize,RequestAborted)),null);

    [HttpPost("configuracion/cajas")]
    public Task<IActionResult> SaveCashRegister([FromBody] ComercialCajaAdminApiRequest request)=>ExecuteAsync("configuracion",true,async ctx=>
    {
        Guid actor=await new ComercialAuthoritativeResolver(_connections,ctx.Descriptor).ResolveActorAsync(ctx.UserId,RequestAborted);
        Guid id=await new ComercialAdministrationService(_connections,ctx.Descriptor).SaveCashRegisterAsync(ctx.IdEmpresa,actor,request,DateTimeOffset.UtcNow,RequestAborted);
        return Ok(new{id});
    },null);

    [HttpGet("configuracion/motivos-devolucion")]
    public Task<IActionResult> ReturnReasons(string search="",int page=1,int pageSize=20)=>ExecuteAsync("configuracion",false,async ctx=>
        Ok(await new ComercialAdministrationService(_connections,ctx.Descriptor).GetReturnReasonsAsync(ctx.IdEmpresa,search,page,pageSize,RequestAborted)),null);

    [HttpPost("configuracion/motivos-devolucion")]
    public Task<IActionResult> SaveReturnReason([FromBody] ComercialMotivoDevolucionAdminApiRequest request)=>ExecuteAsync("configuracion",true,async ctx=>
    {
        Guid actor=await new ComercialAuthoritativeResolver(_connections,ctx.Descriptor).ResolveActorAsync(ctx.UserId,RequestAborted);
        Guid id=await new ComercialAdministrationService(_connections,ctx.Descriptor).SaveReturnReasonAsync(ctx.IdEmpresa,actor,request,DateTimeOffset.UtcNow,RequestAborted);
        return Ok(new{id});
    },null);

    [HttpGet("configuracion/formas-pago")]
    public Task<IActionResult> PaymentMethods(Guid idSucursal,string search="",int page=1,int pageSize=20)=>ExecuteAsync("configuracion",false,async ctx=>
    {
        ComercialPagedResult<ComercialFormaPagoAdminItem> result=await new ComercialAdministrationService(_connections,ctx.Descriptor).GetPaymentMethodsAsync(ctx.IdEmpresa,idSucursal,search,page,pageSize,RequestAborted);
        return Ok(new{result.Page,result.PageSize,result.Total,items=result.Items.Select(item=>new{item.Id,item.Clave,item.Nombre,familia=(byte)item.Familia,familiaNombre=item.Familia.ToString(),item.RequiereReferencia,item.PermiteCambio,item.Activo,item.IdSucursal,item.DisponibleSucursal,item.ClaveFiscal,item.MetodoFiscal,item.FechaActualizacion,capacidad=_paymentCapabilities.GetAvailability(item.Familia)})});
    },null);

    [HttpPost("configuracion/formas-pago")]
    public Task<IActionResult> SavePaymentMethod([FromBody] ComercialFormaPagoAdminApiRequest request)=>ExecuteAsync("configuracion",true,async ctx=>
    {
        if(!Enum.IsDefined(typeof(ComercialFormaPagoFamilia),request.Familia))throw new ComercialDomainException("FORMA_PAGO_FAMILIA_INVALIDA");
        ComercialPaymentCapabilityAvailability capability=_paymentCapabilities.GetAvailability((ComercialFormaPagoFamilia)request.Familia);
        if(request.DisponibleSucursal&&!capability.Disponible)throw new ComercialDomainException(capability.CodigoNoDisponible??"FORMA_PAGO_ADAPTADOR_NO_DISPONIBLE");
        Guid actor=await new ComercialAuthoritativeResolver(_connections,ctx.Descriptor).ResolveActorAsync(ctx.UserId,RequestAborted);
        Guid id=await new ComercialAdministrationService(_connections,ctx.Descriptor).SavePaymentMethodAsync(ctx.IdEmpresa,actor,request,DateTimeOffset.UtcNow,RequestAborted);
        return Ok(new{id});
    },null);

    private ComercialTransactionOrchestrator Orchestrator()=>new(new SqlComercialTransactionFactory(_connections),new SqlComercialStore(),new SqlComercialInventoryWriter(_ledger,new ComercialInventoryV1Adapter()),new ComercialRulesService(),_paymentCapabilities);
    private ComercialFormaPagoOption WithAvailability(ComercialFormaPagoOption option)
    {
        ComercialPaymentCapabilityAvailability availability=_paymentCapabilities.GetAvailability(option.Familia);
        return option with{Disponible=availability.Disponible,CodigoNoDisponible=availability.CodigoNoDisponible};
    }
    private async Task<object> NewSaleOptionsAsync(Context ctx,IComercialQueryRepository repo,Guid? idSucursal)
    {
        if(!idSucursal.HasValue||idSucursal.Value==Guid.Empty)return new{formasPago=Array.Empty<ComercialFormaPagoOption>(),cajas=Array.Empty<ComercialCajaItem>()};
        ComercialAdministrationService admin=new(_connections,ctx.Descriptor);
        ComercialPagedResult<ComercialCajaItem> cash=await admin.GetCashRegistersAsync(ctx.IdEmpresa,idSucursal.Value,string.Empty,1,50,RequestAborted);
        return new{formasPago=(await repo.GetPaymentMethodsAsync(ctx.IdEmpresa,idSucursal.Value,RequestAborted)).Select(WithAvailability).ToArray(),cajas=cash.Items.Where(x=>x.Activo).ToArray()};
    }
    private async Task<IReadOnlyList<ComercialCajaItem>> CashOptionsAsync(Context ctx,Guid? idSucursal)
    {
        if(!idSucursal.HasValue||idSucursal.Value==Guid.Empty)return Array.Empty<ComercialCajaItem>();
        ComercialPagedResult<ComercialCajaItem> cash=await new ComercialAdministrationService(_connections,ctx.Descriptor).GetCashRegistersAsync(ctx.IdEmpresa,idSucursal.Value,string.Empty,1,50,RequestAborted);
        return cash.Items.Where(x=>x.Activo).ToArray();
    }
    private IComercialSellerEligibilityProvider SellerProvider(TenantDatabaseDescriptor descriptor)
        =>new ComercialSellerEligibilityProvider(new SqlComercialSellerEligibilitySource(_connections,descriptor));
    private async Task<ComercialPagedResult<ComercialCatalogOption>> SellerCatalogAsync(Context context,Guid? idSucursal,int page,int pageSize)
    {
        Guid branch=idSucursal.HasValue&&idSucursal.Value!=Guid.Empty?idSucursal.Value:throw new ComercialDomainException("SUCURSAL_REQUERIDA");
        int normalizedPage=Math.Max(1,page),normalizedSize=Math.Clamp(pageSize,1,50);
        IReadOnlyList<ComercialSellerOption> sellers=await SellerProvider(context.Descriptor)
            .GetEligibleAsync(context.IdEmpresa,branch,DateTimeOffset.UtcNow,RequestAborted);
        IReadOnlyList<ComercialCatalogOption> items=sellers
            .Skip((normalizedPage-1)*normalizedSize).Take(normalizedSize)
            .Select(x=>new ComercialCatalogOption(x.IdUsuario,string.Empty,x.Nombre)).ToArray();
        return new(items,normalizedPage,normalizedSize,sellers.Count);
    }
    private async Task<IActionResult> ExecuteAsync(string flow,bool write,Func<Context,Task<IActionResult>> action,Guid? clientTenant)
    {
        try
        {
            if(!ProductosServiciosIdentityValidation.TryValidate(User,Request.Headers,_configuration["fireBdata:fireClave"]??"",DateTimeOffset.UtcNow,out TenantDatabaseContext signed,out string userId))return Unauthorized(new{code="TENANT_CONTEXT_INVALID"});
            if(clientTenant.HasValue&&clientTenant!=signed.IdEmpresa)return StatusCode(403,new{code="TENANT_INPUT_MISMATCH"});
            foreach(var input in Request.Query)if(!TenantInputMatches(input.Key,input.Value,signed.IdEmpresa,signed.EmpresaKey))return StatusCode(403,new{code="TENANT_INPUT_MISMATCH"});
            TenantDatabaseDescriptor descriptor=await _tenantResolver.ResolveAsync(signed,RequestAborted);string permission=Permission(flow);
            ProductosServiciosPermissionRequirement requirement=write?ProductosServiciosPermissionRequirement.Write:ProductosServiciosPermissionRequirement.Read;
            ProductosServiciosAuthorizationDecision auth=await _authorization.AuthorizeAsync(new(){IdEmpresa=signed.IdEmpresa,UserId=userId,TenantDatabase=descriptor,Requirement=requirement,PermissionCode=permission},RequestAborted);
            if(!auth.IsAllowed(requirement))return StatusCode(403,new{code="COMERCIAL_FORBIDDEN",referenceId=auth.ReferenceId});
            CompatibilityDecision compatibility=await EnsureComercialCompatibilityAsync(descriptor,RequestAborted);if(!compatibility.IsAllowed)return StatusCode(503,new{code=compatibility.ReasonCode,referenceId=compatibility.ReferenceId});
            return await action(new(signed.IdEmpresa,userId,descriptor));
        }
        catch(ComercialDomainException ex){int status=ex.Code.Contains("NO_ENCONTRAD",StringComparison.Ordinal)?404:ex.Code.Contains("MISMATCH",StringComparison.Ordinal)||ex.Code.Contains("DUPLIC",StringComparison.Ordinal)?409:400;return StatusCode(status,new{code=ex.Code,message="La operación comercial no pudo completarse."});}
        catch(TenantDatabaseResolutionException ex){return StatusCode(503,new{code=ex.Code.ToString()});}
        catch(Exception ex){string reference=Guid.NewGuid().ToString("N");_logger.LogError(ex,"Error comercial. ReferenceId={ReferenceId}",reference);return StatusCode(500,new{code="COMERCIAL_ERROR",referenceId=reference});}
    }
    private async Task<CompatibilityDecision> EnsureComercialCompatibilityAsync(TenantDatabaseDescriptor descriptor,CancellationToken cancellationToken)
    {
        CompatibilityDecision compatibility=await _gate.EvaluateAsync(descriptor,cancellationToken);
        if(!compatibility.IsAllowed)return compatibility;
        CompatibilityDecision attendance=await _officialSchemaGate.EvaluateAsync(descriptor,DatabaseScopes.Asistencia,cancellationToken);
        if(attendance.IsAllowed)return compatibility;
        _logger.LogWarning("Asistencia incompatible en acceso comercial. ReferenceId={ReferenceId} ReasonCode={ReasonCode}",attendance.ReferenceId,attendance.ReasonCode);
        return BlockedCompatibility("ASISTENCIA_SCHEMA_INCOMPATIBLE",attendance.ReferenceId,attendance.SanitizedIdentity);
    }
    private static CompatibilityDecision BlockedCompatibility(string reason,string reference,string identity)=>new()
    {
        IsAllowed=false,SanitizedIdentity=identity,Scope=DatabaseScopes.Comercial,LatestSupportedVersion=ComercialV3SchemaContractFactory.Version,
        ReasonCode=reason,Retryable=true,ReferenceId=reference
    };
    private static string Permission(string flow)=>flow.ToLowerInvariant() switch{"nueva"=>ProductosServiciosAuthorizationDefaults.VentasNuevaPermissionCode,"cotizaciones"=>ProductosServiciosAuthorizationDefaults.VentasCotizacionesPermissionCode,"devoluciones"=>ProductosServiciosAuthorizationDefaults.VentasDevolucionesPermissionCode,"pedidos"=>ProductosServiciosAuthorizationDefaults.VentasPedidosPermissionCode,"configuracion"=>ProductosServiciosAuthorizationDefaults.VentasConfiguracionPermissionCode,_=>throw new ComercialDomainException("FLUJO_COMERCIAL_INVALIDO")};
    private static bool TenantInputMatches(string key,Microsoft.Extensions.Primitives.StringValues values,Guid id,string company){if(new[]{"cadena","connectionString","server","database","password"}.Contains(key,StringComparer.OrdinalIgnoreCase))return false;if(new[]{"idEmpresa","empresaId","tenantId"}.Contains(key,StringComparer.OrdinalIgnoreCase))return values.All(v=>Guid.TryParse(v,out Guid parsed)&&parsed==id);if(new[]{"empresa","empresaKey"}.Contains(key,StringComparer.OrdinalIgnoreCase))return values.All(v=>string.Equals(v?.Trim(),company,StringComparison.OrdinalIgnoreCase));return true;}
    private CancellationToken RequestAborted=>HttpContext.RequestAborted;
    private sealed record Context(Guid IdEmpresa,string UserId,TenantDatabaseDescriptor Descriptor);
}
