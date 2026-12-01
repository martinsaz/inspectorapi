using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialApiSecuritySourceTests
{
    [Fact]
    public void Browser_contract_does_not_accept_tenant_prices_or_snapshots()
    {
        string source=Read("checklistWs","Models","Comercial","ComercialApiModels.cs");
        Assert.DoesNotContain("IdEmpresa",source);
        Assert.DoesNotContain("PrecioUnitario",source);
        Assert.DoesNotContain("CausaInventario",source);
        Assert.DoesNotContain("EquivalenciaBase",source);
        Assert.DoesNotContain("MotivoCodigoSnapshot",source);
        Assert.DoesNotContain("CantidadSolicitada",source);
        Assert.DoesNotContain("CajaCodigo",source);
        Assert.Contains("Guid IdCaja",source);
    }

    [Fact]
    public void Endpoints_require_signed_context_exact_permission_then_physical_gate()
    {
        string source=Read("checklistWs","Controllers","Ventas","ComercialController.cs");
        int signed=source.IndexOf("ProductosServiciosIdentityValidation.TryValidate",StringComparison.Ordinal);
        int authorize=source.IndexOf("_authorization.AuthorizeAsync",StringComparison.Ordinal);
        int gate=source.IndexOf("EnsureComercialCompatibilityAsync(descriptor",StringComparison.Ordinal);
        int action=source.IndexOf("return await action",StringComparison.Ordinal);
        Assert.True(signed>=0&&signed<authorize&&authorize<gate&&gate<action);
        int gateEvaluation=source.IndexOf("_gate.EvaluateAsync(descriptor,cancellationToken)",StringComparison.Ordinal);
        int attendanceGate=source.IndexOf("_officialSchemaGate.EvaluateAsync(descriptor,DatabaseScopes.Asistencia",StringComparison.Ordinal);
        Assert.True(gateEvaluation>=0&&gateEvaluation<attendanceGate);
        Assert.DoesNotContain("ProvisionScopeAsync",source);
        Assert.DoesNotContain("MigrateToLatestAsync",source);
        Assert.Contains("TENANT_INPUT_MISMATCH",source);
        Assert.Contains("VentasNuevaPermissionCode",source);
        Assert.Contains("VentasDevolucionesPermissionCode",source);
        Assert.Contains("VentasPedidosPermissionCode",source);
    }

    [Fact]
    public void Runtime_compatibility_is_read_only_and_fails_closed_without_provisioning()
    {
        string source=Read("checklistWs","Controllers","Ventas","ComercialController.cs");
        Assert.Contains("DatabaseScopes.Comercial",source);
        Assert.Contains("DatabaseScopes.Asistencia",source);
        Assert.Contains("ASISTENCIA_SCHEMA_INCOMPATIBLE",source);
        Assert.DoesNotContain("ProvisionScopeAsync",source);
        Assert.DoesNotContain("MigrateToLatestAsync",source);
        Assert.DoesNotContain("ComercialAuthorizedPreflight",source);
        Assert.DoesNotContain("EnsureSchemaControlInfrastructureAsync",source);
        Assert.DoesNotContain("CREATE TABLE",source,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("SuperAdmin",source,StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Commercial_get_and_catalog_sources_do_not_execute_schema_mutations()
    {
        string[] sources={
            Read("checklistWs","Controllers","Ventas","ComercialController.cs"),
            Read("checklistWs","Services","Comercial","ComercialCatalogService.cs"),
            Read("checklistWs","Services","Comercial","ComercialAdministrationService.cs"),
            Read("checklistWs","Services","Comercial","SqlComercialPersistence.cs")
        };
        string readSurface=string.Join("\n",sources);
        Assert.DoesNotContain("ProvisionScopeAsync",readSurface,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("MigrateToLatestAsync",readSurface,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("CREATE TABLE",readSurface,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ALTER TABLE",readSurface,StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("DROP TABLE",readSurface,StringComparison.OrdinalIgnoreCase);
        Assert.Contains("return StatusCode(503",sources[0]);
    }

    [Fact]
    public void Preflight_allows_only_clean_client_tenant_key_to_be_created_by_official_package()
    {
        string source=Read("checklistWs","Services","Tenant","ComercialAuthorizedPreflight.cs");
        Assert.Contains("BootstrapPrerequisitesReady",source);
        Assert.Contains("i.has_filter=0",source);
        Assert.Contains("COUNT(*) FROM sys.index_columns",source);
        Assert.Contains("dbo.Clientes WHERE idEmpresa IS NULL OR id IS NULL",source);
        Assert.Contains("GROUP BY idEmpresa,id HAVING COUNT_BIG(*)>1",source);
        Assert.Contains("name=N'UX_Clientes_Empresa_Id'",source);
        Assert.Contains("CANDIDATE_KEY_NOT_PROVISIONABLE",source);
        Assert.DoesNotContain("CREATE UNIQUE",source,StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Server_rehydrates_all_commercial_authority()
    {
        string source=Read("checklistWs","Services","Comercial","ComercialAuthoritativeResolver.cs");
        foreach(string evidence in new[]{"dbo.ProductosServicios","dbo.ProductosServiciosVariantes","dbo.ProductosServiciosPresentacionesVenta","EquivalenciaBase","dbo.Clientes","dbo.Sucursales","dbo.Usuarios","dbo.ComercialCajas","dbo.ComercialFormasPago","dbo.ComercialFormasPagoSucursales","dbo.ComercialDocumentos","dbo.ComercialMotivosDevolucion","_lp08.ResolverAsync"})Assert.Contains(evidence,source);
    }

    [Fact]
    public void SaleFromOrders_UsesNuevaPermissionAndNeverRepricesOrderLines()
    {
        string source=Read("checklistWs","Controllers","Ventas","ComercialController.cs");
        Assert.Contains("[HttpGet(\"ventas/pedidos\")]",source);
        Assert.Contains("ExecuteAsync(\"nueva\",false",source);
        Assert.Contains("origin==ComercialOrigenVenta.Libre",source);
        Assert.Contains(": Array.Empty<ComercialLineaCommand>()",source);
        Assert.Contains("repo.GetOrderAsync(ctx.IdEmpresa",source);
    }

    [Fact]
    public void Sql_idempotency_uses_serializable_lock_unique_key_and_payload_conflict()
    {
        string sql=Read("checklistWs","Services","Comercial","SqlComercialPersistence.cs");
        string schema=Read("checklistWs","Services","Tenant","ComercialSchemaContractFactory.cs");
        Assert.Contains("IsolationLevel.Serializable",sql);Assert.Contains("UPDLOCK,HOLDLOCK",sql);Assert.Contains("IDEMPOTENCY_CONFLICT",sql);
        Assert.Contains("UX_ComercialOperaciones_Empresa_Tipo_Key",schema);Assert.Contains("PayloadHash",sql);
    }

    [Fact]
    public void SuperAdmin_inherits_all_official_commercial_permissions_including_configuration()
    {
        string source=Read("checklistWs","Services","Tenant","ProductosServiciosAuthorizationService.cs");
        Assert.Contains("IsOfficialSuperAdminCommercialPermission(permissionCode)",source);
        foreach(string code in new[]{"VentasNuevaPermissionCode","VentasCotizacionesPermissionCode","VentasDevolucionesPermissionCode","VentasPedidosPermissionCode","VentasConfiguracionPermissionCode"})Assert.Contains(code,source);
        int start=source.IndexOf("private static bool IsOfficialSuperAdminCommercialPermission",StringComparison.Ordinal);
        int end=source.IndexOf("private sealed class LegacyPermissionNode",start,StringComparison.Ordinal);
        string officialMethod=source[start..end];
        Assert.Contains("VentasConfiguracionPermissionCode",officialMethod);
    }

    [Fact]
    public void V3_configuration_and_cash_abc_are_permissioned_branch_scoped_and_serializable()
    {
        string controller=Read("checklistWs","Controllers","Ventas","ComercialController.cs");
        string service=Read("checklistWs","Services","Comercial","ComercialAdministrationService.cs");
        foreach(string route in new[]{"configuracion/sucursales","configuracion/cajas","configuracion/formas-pago"})Assert.Contains(route,controller);
        Assert.Contains("ExecuteAsync(\"configuracion\",true",controller);
        Assert.Contains("!capability.Disponible",controller);
        Assert.Contains("BeginTransaction(IsolationLevel.Serializable)",service);
        Assert.Contains("idEmpresa=@E AND idSucursal=@S",service);
        Assert.Contains("dbo.ComercialFormasPagoSucursales",service);
        Assert.Contains("WITH(UPDLOCK,HOLDLOCK)",service);
        Assert.Contains("SaveCashRegister",controller);
        Assert.Contains("SaveCashRegisterAsync",service);
        Assert.Contains("INSERT dbo.ComercialCajas",service,StringComparison.OrdinalIgnoreCase);
        Assert.Contains("idEmpresa=@E AND idSucursal=@S AND id=@Id",service);
        Assert.Contains("CAJA_CODIGO_DUPLICADO",service);
        Assert.Contains("MOTIVO_DEVOLUCION_CODIGO_DUPLICADO",service);
        Assert.Contains("SaveReturnReasonAsync",service);
        Assert.DoesNotContain("DELETE dbo.ComercialCajas",service,StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Cash_and_return_reason_source_contract_preserves_create_edit_reactivation_duplicates_and_audit()
    {
        string service=Read("checklistWs","Services","Comercial","ComercialAdministrationService.cs");
        Assert.Contains("INSERT dbo.ComercialCajas",service,StringComparison.OrdinalIgnoreCase);
        Assert.Contains("UPDATE dbo.ComercialCajas WITH(UPDLOCK,HOLDLOCK) SET Codigo=@Code,Nombre=@Name,Activo=@Active",service);
        Assert.Contains("WHERE idEmpresa=@E AND idSucursal=@S AND id=@Id",service);
        Assert.Contains("idUsuarioCreacion,idUsuarioActualizacion",service);
        Assert.Contains("CAJA_CODIGO_DUPLICADO",service);
        Assert.Contains("INSERT dbo.ComercialMotivosDevolucion",service,StringComparison.OrdinalIgnoreCase);
        Assert.Contains("UPDATE dbo.ComercialMotivosDevolucion WITH(UPDLOCK,HOLDLOCK) SET Codigo=@Code,Nombre=@Name,TipoDefecto=@Defect,Activo=@Active",service);
        Assert.Contains("MOTIVO_DEVOLUCION_CODIGO_DUPLICADO",service);
        Assert.DoesNotContain("DELETE dbo.ComercialMotivosDevolucion",service,StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Cash_payment_and_reason_consumers_rehydrate_active_branch_scoped_authority()
    {
        string resolver=Read("checklistWs","Services","Comercial","ComercialAuthoritativeResolver.cs");
        string repository=Read("checklistWs","Services","Comercial","SqlComercialPersistence.cs");
        string controller=Read("checklistWs","Controllers","Ventas","ComercialController.cs");
        Assert.Contains("idEmpresa=@E AND idSucursal=@S AND id=@Id AND Activo=1",resolver);
        Assert.Contains("return new(sellerId,seller,cashierId,cashier,cashBox.Trim()){IdCaja=cashRegisterId}",resolver);
        Assert.Contains("rel.idSucursal=@S AND rel.Disponible=1",resolver);
        Assert.Contains("rel.idSucursal=@S AND rel.Disponible=1",repository);
        Assert.Contains("if(request.DisponibleSucursal&&!capability.Disponible)",controller);
        Assert.Contains("FORMA_PAGO_ADAPTADOR_NO_DISPONIBLE",controller);
        Assert.Contains("Activo FROM dbo.ComercialMotivosDevolucion WHERE idEmpresa=@E AND id=@Id",resolver);
        Assert.Contains("!r.GetBoolean(2)",resolver);
    }

    private static string Read(params string[] parts)=>File.ReadAllText(Path.Combine(new[]{Root()}.Concat(parts).ToArray()));
    private static string Root(){DirectoryInfo? current=new(AppContext.BaseDirectory);while(current!=null&&!File.Exists(Path.Combine(current.FullName,"checklistWs.sln")))current=current.Parent;return current?.FullName??throw new InvalidOperationException();}
}
