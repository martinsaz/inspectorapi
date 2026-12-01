using System.Security.Claims;
using checklistWs.Controllers.Curvas;
using checklistWs.Services.Tenant;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace checklistWs.Tests.Controllers.Curvas;

public sealed class CurvasSiembraAtomicityTests
{
    [Fact]
    public async Task ControllerUsesSingleAtomicOperationAndDoesNotExposePartialCommits()
    {
        Guid empresaId = Guid.NewGuid();
        Guid usuarioId = Guid.NewGuid();
        Guid curvaId = Guid.NewGuid();
        Guid sucursalId = Guid.NewGuid();
        AtomicCurvasService curvas = new();
        CurvasSiembraController controller = CreateController(empresaId, usuarioId, curvas);

        IActionResult result = await controller.Sembrar(new CurvasSembrarCurvaRequest
        {
            IdSucursal = sucursalId,
            IdCurva = curvaId
        });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(1, curvas.AtomicCalls);
        Assert.Equal(0, curvas.LegacySeedCalls);
        Assert.Equal(0, curvas.CommittedSeeds);
    }

    [Fact]
    public async Task IndividualModePassesTheSelectedProductToTheSameAtomicOperation()
    {
        Guid empresaId = Guid.NewGuid();
        Guid usuarioId = Guid.NewGuid();
        Guid curvaId = Guid.NewGuid();
        Guid sucursalId = Guid.NewGuid();
        Guid productoId = Guid.NewGuid();
        AtomicCurvasService curvas = new();
        CurvasSiembraController controller = CreateController(empresaId, usuarioId, curvas);

        IActionResult result = await controller.Sembrar(new CurvasSembrarCurvaRequest
        {
            IdSucursal = sucursalId,
            IdCurva = curvaId,
            Modo = "INDIVIDUAL",
            IdProductoServicio = productoId
        });

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal(1, curvas.AtomicCalls);
        Assert.Equal(productoId, curvas.LastProductId);
        Assert.Equal(0, curvas.LegacySeedCalls);
        Assert.Equal(0, curvas.CommittedSeeds);
    }

    private static CurvasSiembraController CreateController(Guid empresaId, Guid usuarioId, ICurvasScopeService curvas)
    {
        TenantDatabaseDescriptor descriptor = new()
        {
            IdEmpresa = empresaId,
            EmpresaKey = "UMBRELLA",
            ConnectionString = "Server=(local);Database=isolated-test;"
        };
        CurvasSiembraController controller = new(
            new Resolver(descriptor),
            new Authorization(),
            new Gate(),
            curvas,
            new ConfigurationBuilder().Build(),
            NullLogger<CurvasSiembraController>.Instance);
        ClaimsIdentity identity = new(new[]
        {
            new Claim("idEmpresa", empresaId.ToString()),
            new Claim("empresa", "UMBRELLA"),
            new Claim(ClaimTypes.NameIdentifier, usuarioId.ToString())
        }, "QA");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return controller;
    }

    private sealed class Resolver(TenantDatabaseDescriptor descriptor) : ITenantDatabaseResolver
    {
        public Task<TenantDatabaseDescriptor> ResolveAsync(TenantDatabaseContext context, CancellationToken cancellationToken = default)
            => Task.FromResult(descriptor);
    }

    private sealed class Authorization : IProductosServiciosAuthorizationService
    {
        public Task<ProductosServiciosAuthorizationDecision> AuthorizeAsync(
            ProductosServiciosAuthorizationRequest request,
            CancellationToken cancellationToken = default)
            => Task.FromResult(new ProductosServiciosAuthorizationDecision
            {
                HasAccess = true,
                CanWrite = true,
                PermissionCode = request.PermissionCode
            });
    }

    private sealed class Gate : IProductosServiciosCompatibilityGate
    {
        public Task<CompatibilityDecision> EvaluateAsync(
            TenantDatabaseDescriptor descriptor,
            string scope = DatabaseScopes.ProductosServicios,
            CancellationToken cancellationToken = default)
            => Task.FromResult(new CompatibilityDecision { IsAllowed = true, Scope = scope });
    }

    private sealed class AtomicCurvasService : ICurvasScopeService
    {
        public int AtomicCalls { get; private set; }
        public int LegacySeedCalls { get; private set; }
        public int CommittedSeeds { get; private set; }
        public Guid? LastProductId { get; private set; }

        public Task<int> SembrarCurvaCompletaMultisucursalAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, IReadOnlyList<Guid> idsSucursales, Guid idCurva, Guid? usuarioId, Guid? idProductoServicio = null, CancellationToken cancellationToken = default)
        {
            AtomicCalls++;
            LastProductId = idProductoServicio;
            throw new InvalidOperationException("FALLO_CONTROLADO_ANTES_DE_COMMIT");
        }

        public Task<int> SembrarCurvaCompletaAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, Guid idSucursal, Guid idCurva, Guid? usuarioId, CancellationToken cancellationToken = default) => throw new NotSupportedException();

        public Task<Guid> SembrarAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, CurvaSiembraRequest request, CancellationToken cancellationToken = default)
        {
            LegacySeedCalls++;
            throw new InvalidOperationException("La orquestación no debe sembrar renglones por separado.");
        }

        public Task<IReadOnlyList<CurvasSiembraVigenteDto>> ListarSiembrasVigentesAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, Guid? idSucursal = null, CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<CurvasSiembraVigenteDto>>(Array.Empty<CurvasSiembraVigenteDto>());

        public Task<Guid> CrearCurvaAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, CurvaCrearRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<Guid> AgregarDetalleAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, CurvaDetalleRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<bool> CerrarSiembraAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, Guid idSiembra, Guid? usuarioId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<CurvasSiembraSucursalDto>> ListarSucursalesSiembraAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<CurvasSiembraCurvaDto>> ListarCurvasActivasSiembraAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CurvaOperacionResult> CrearOperacionAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, CurvaOperacionRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<Guid> RelacionarOrdenCompraAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, CurvaOperacionOrdenCompraRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<Guid> CrearSnapshotAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, CurvaSnapshotRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<CurvasCatalogoItemDto>> ListarCatalogoAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, CurvasCatalogoListRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CurvasCatalogoResumenDto> ObtenerResumenCatalogoAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, CurvasCatalogoListRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<CurvasCatalogoDetalleDto?> ObtenerCatalogoAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, Guid idCurva, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<Guid> GuardarCatalogoAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, CurvasCatalogoGuardarRequest request, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task BajaCatalogoAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, Guid idCurva, Guid? usuarioId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task ReactivarCatalogoAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, Guid idCurva, Guid? usuarioId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task EliminarCatalogoAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, Guid idCurva, Guid? usuarioId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<CurvasProductoElegibleDto>> BuscarProductosElegiblesAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, string? busqueda, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public Task<IReadOnlyList<CurvasVarianteElegibleDto>> ObtenerVariantesAsync(TenantDatabaseDescriptor descriptor, Guid idEmpresa, Guid idProductoServicio, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }
}
