using checklistWs.Models.Comercial;
using checklistWs.Services.Tenant;

namespace checklistWs.Services.Comercial;

/// <summary>
/// Adaptación pura hacia el contrato certificado de Inventario V1. No abre
/// conexiones ni registra movimientos por sí misma.
/// </summary>
public sealed class ComercialInventoryV1Adapter
{
    public InventarioMovimientoRequest Map(
        ComercialEfectoInventario effect,
        Guid originId,
        Guid? originLineId,
        Guid authenticatedUserId,
        DateTime? occurredAtUtc = null)
    {
        if (effect == null || effect.IdEmpresa == Guid.Empty || effect.IdSucursal == Guid.Empty ||
            effect.IdProductoServicio == Guid.Empty || effect.CantidadBase <= 0m ||
            string.IsNullOrWhiteSpace(effect.OperationKey) || originId == Guid.Empty ||
            authenticatedUserId == Guid.Empty)
        {
            throw new ComercialDomainException("INVENTARIO_COMERCIAL_ADAPTER_INVALID");
        }

        (InventarioTipoMovimiento movement, string originType) = effect.Tipo switch
        {
            ComercialEfectoInventarioTipo.SalidaVenta => (InventarioTipoMovimiento.Salida, "Venta"),
            ComercialEfectoInventarioTipo.EntradaDevolucion => (InventarioTipoMovimiento.Entrada, "Devolucion"),
            _ => throw new ComercialDomainException("INVENTARIO_COMERCIAL_TIPO_INVALIDO")
        };

        return new InventarioMovimientoRequest
        {
            IdEmpresa = effect.IdEmpresa,
            IdSucursal = effect.IdSucursal,
            IdProductoServicio = effect.IdProductoServicio,
            IdVariante = effect.IdVariante,
            TipoMovimiento = movement,
            CantidadBase = effect.CantidadBase,
            OrigenTipo = originType,
            OrigenId = originId,
            OrigenPartidaId = originLineId,
            OperationKey = effect.OperationKey.Trim(),
            IdUsuario = authenticatedUserId,
            FechaMovimiento = occurredAtUtc
        };
    }
}
