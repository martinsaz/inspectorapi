using checklistWs.Models.Comercial;
using checklistWs.Services.Comercial;
using Xunit;

namespace checklistWs.Tests.Services.Comercial;

public sealed class ComercialLegacyParitySourceTests
{
    private static string LegacyVentas => ReadLegacy("sazapi/Endpoints/Program.Endpoints.Ventas.cs");

    [Fact]
    public void LegacySource_ReturnsWholeLineCreatesCreditNoteAndUsesOperatingStore()
    {
        string source = LegacyVentas;
        Assert.Contains("AddNc(\"numero\", folioNota)", source);
        Assert.Contains("await ExecuteActExis25Async(cn, tx, tiendaFinal", source);
        Assert.Contains("Uno o más renglones seleccionados ya fueron devueltos", source);

        ComercialRulesService rules = new();
        DevolucionElegibilidadResult partial = rules.EvaluarDevolucion(new DevolucionElegibilidadRequest
        {
            FechaVenta = DateTime.Today, FechaOperacion = DateTime.Today, DiasParaDevolver = 30,
            CantidadVendida = 2m, CantidadSolicitada = 1m
        });
        Assert.Equal("DEVOLUCION_RENGLON_COMPLETO_REQUERIDA", partial.Codigo);
    }

    [Fact]
    public void LegacySource_ConsumesWholeDocumentsAndDerivesVoucherFromExcess()
    {
        string source = LegacyVentas;
        Assert.Contains("totalDocumentos += doc.Monto", source);
        Assert.Contains("else if (totalDocumentos > 0m)", source);
        Assert.Contains("nuevoValeMonto = sobrante", source);

        ComercialDocumentoSnapshot note = new(Guid.NewGuid(), ComercialDocumentoTipo.NotaCredito,
            ComercialDocumentoEstado.Vigente, "NC-1", 120m, 120m);
        ComercialCobroPlan plan = new ComercialPaymentPlanningService().Plan(100m,
            Array.Empty<ComercialPagoCommand>(),
            new[] { new ComercialDocumentoAplicacionCommand(note, 120m) });
        Assert.Equal(20m, plan.ValeSobrante);
        Assert.Equal(0m, plan.Cambio);

        ComercialDomainException partial = Assert.Throws<ComercialDomainException>(() =>
            new ComercialPaymentPlanningService().Plan(60m, Array.Empty<ComercialPagoCommand>(),
                new[] { new ComercialDocumentoAplicacionCommand(note, 60m) }));
        Assert.Equal("DOCUMENTO_CONSUMO_TOTAL_REQUERIDO", partial.Code);
    }

    [Fact]
    public void LegacySource_SupportsMultipleOrderReferencesNotInventedExactOrderTotal()
    {
        string source = LegacyVentas;
        Assert.Contains("req.PedidoRefs", source);
        Assert.Contains("pedidoRefs.Count > 0", source);
        Assert.Contains("pedidoRefs.Select((_, i) => \"@L\" + i)", source);
        Assert.DoesNotContain("PEDIDO_SURTIMIENTO_TOTAL_REQUERIDO", source);
    }

    [Fact]
    public void PaymentFamiliesRemainConfigurableCapabilities()
    {
        string source = LegacyVentas;
        Assert.Contains("totalGiftCardPago", source);
        Assert.Contains("totalMonederoPago", source);
        Assert.Contains("totalCredito", source);
        Assert.Contains("deniedBilletiza", source);
        Assert.Equal(11, Enum.GetValues<ComercialFormaPagoFamilia>().Length);
    }

    private static string ReadLegacy(string relative)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory != null && directory.Name != "Inspecciones") directory = directory.Parent;
        Assert.NotNull(directory);
        string path = Path.GetFullPath(Path.Combine(directory!.FullName, "..", relative));
        Assert.True(File.Exists(path), $"Legacy source required for parity test: {path}");
        return File.ReadAllText(path);
    }
}
