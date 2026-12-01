using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial
{
    public interface IComercialLp08Adapter
    {
        Task<ComercialPrecioSnapshot> ResolverAsync(
            Guid idEmpresa,
            int nivel,
            ComercialIdentidad identidad,
            CancellationToken cancellationToken = default);
    }

    public interface IComercialLp08Source
    {
        Task<ListaPreciosResolutionResult> ResolverPrecioAsync(
            Guid idEmpresa,
            ListaPreciosResolverRequest request,
            CancellationToken cancellationToken = default);

        Task<Guid> EnsureListaAsync(
            Guid idEmpresa,
            int nivel,
            CancellationToken cancellationToken = default);
    }

    public sealed class ComercialLp08Source : IComercialLp08Source
    {
        private readonly IListaPreciosService _service;
        public ComercialLp08Source(IListaPreciosService service) => _service = service;
        public Task<ListaPreciosResolutionResult> ResolverPrecioAsync(Guid idEmpresa, ListaPreciosResolverRequest request, CancellationToken cancellationToken = default)
            => _service.ResolverPrecioAsync(idEmpresa, request, cancellationToken);
        public Task<Guid> EnsureListaAsync(Guid idEmpresa, int nivel, CancellationToken cancellationToken = default)
            => _service.EnsureListaAsync(idEmpresa, nivel, null, cancellationToken);
    }

    public sealed class ComercialLp08Adapter : IComercialLp08Adapter
    {
        private readonly IComercialLp08Source _listaPrecios;

        public ComercialLp08Adapter(IComercialLp08Source listaPrecios)
        {
            _listaPrecios = listaPrecios ?? throw new ArgumentNullException(nameof(listaPrecios));
        }

        public async Task<ComercialPrecioSnapshot> ResolverAsync(
            Guid idEmpresa,
            int nivel,
            ComercialIdentidad identidad,
            CancellationToken cancellationToken = default)
        {
            if (idEmpresa == Guid.Empty || identidad.IdProductoServicio == Guid.Empty)
            {
                throw new ComercialDomainException(ListaPreciosResolutionCodes.IdentidadInvalida);
            }

            ListaPreciosResolutionResult result = await _listaPrecios.ResolverPrecioAsync(idEmpresa, new ListaPreciosResolverRequest
            {
                Nivel = nivel,
                TipoIdentidad = (byte)identidad.TipoIdentidad,
                IdProductoServicio = identidad.IdProductoServicio,
                IdVariante = identidad.IdVariante,
                IdPresentacionVenta = identidad.IdPresentacionVenta,
                RequiereActivo = true
            }, cancellationToken);

            // LP-08 puede resolver el precio efectivo antes de materializar la lista.
            // Conserva el patrón ya certificado por Cotizaciones: asegurar y volver a resolver.
            if (result.Resuelto && result.PrecioFinal.HasValue && !result.IdListaPrecio.HasValue)
            {
                await _listaPrecios.EnsureListaAsync(idEmpresa, nivel, cancellationToken);
                result = await _listaPrecios.ResolverPrecioAsync(idEmpresa, new ListaPreciosResolverRequest
                {
                    Nivel = nivel,
                    TipoIdentidad = (byte)identidad.TipoIdentidad,
                    IdProductoServicio = identidad.IdProductoServicio,
                    IdVariante = identidad.IdVariante,
                    IdPresentacionVenta = identidad.IdPresentacionVenta,
                    RequiereActivo = true
                }, cancellationToken);
            }

            if (!result.Resuelto || !result.PrecioFinal.HasValue || !result.IdListaPrecio.HasValue)
            {
                throw new ComercialDomainException(string.IsNullOrWhiteSpace(result.CodigoResolucion)
                    ? ListaPreciosResolutionCodes.SinPrecioResoluble
                    : result.CodigoResolucion);
            }

            if (result.TenantId != idEmpresa)
            {
                throw new ComercialDomainException("LP08_TENANT_MISMATCH");
            }

            if (result.TipoIdentidad != (byte)identidad.TipoIdentidad ||
                result.IdProductoServicio != identidad.IdProductoServicio ||
                result.IdVariante != identidad.IdVariante ||
                result.IdPresentacionVenta != identidad.IdPresentacionVenta)
            {
                throw new ComercialDomainException("LP08_IDENTIDAD_MISMATCH");
            }

            if (!string.Equals(result.ReglaVersion, ListaPreciosConstants.ReglaVersionLp08, StringComparison.Ordinal))
            {
                throw new ComercialDomainException("LP08_VERSION_MISMATCH");
            }

            return new ComercialPrecioSnapshot(
                idEmpresa,
                result.IdListaPrecio.Value,
                result.ListaSolicitada,
                result.ListaEfectiva,
                identidad,
                result.PrecioBase ?? result.PrecioFinal.Value,
                result.PrecioLista,
                result.DescuentoPct,
                result.SubtotalAntesRedondeo ?? result.PrecioFinal.Value,
                result.RedondeoModo,
                result.PrecioFinal.Value,
                result.OrigenPrecio,
                result.ReglaVersion,
                result.FechaResolucionUtc,
                result.CorrelationId);
        }
    }
}
