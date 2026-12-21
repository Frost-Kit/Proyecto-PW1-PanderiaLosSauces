using ClosedXML.Excel;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.Services.Interfaces;
using PanaderiaLosSauces.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PanaderiaLosSauces.Services;

public class ReporteService(IReporteRepository reporteRepository) : IReporteService
{
    // Paleta de Panadería Los Sauces (tokens.css)
    private const string ColorMarca = "#6C1106";
    private const string ColorAcento = "#A74C26";
    private const string ColorCrema = "#F0E2C3";
    private const string ColorFilaAlterna = "#FAF3E8";
    private const string ColorBorde = "#E0CBAD";
    private const string ColorTexto = "#38241B";
    private const string ColorTextoSuave = "#735E50";

    // Logotipo SVG oficial de _Layout.cshtml con fondo de marca
    private const string LogoSvg = """
        <svg xmlns="http://www.w3.org/2000/svg" width="44" height="44" viewBox="0 0 32 32">
            <rect width="32" height="32" rx="6" fill="#6C1106" />
            <g fill="none" stroke="#FFFCF6" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">
                <path d="M16 28V8" />
                <path d="M16 12c-3.1 0-5.2-2.1-5.2-5.2 3.1 0 5.2 2.1 5.2 5.2Z" />
                <path d="M16 12c3.1 0 5.2-2.1 5.2-5.2-3.1 0-5.2 2.1-5.2 5.2Z" />
                <path d="M16 17.5c-3.1 0-5.2-2.1-5.2-5.2 3.1 0 5.2 2.1 5.2 5.2Z" />
                <path d="M16 17.5c3.1 0 5.2-2.1 5.2-5.2-3.1 0-5.2 2.1-5.2 5.2Z" />
                <path d="M16 23c-3.1 0-5.2-2.1-5.2-5.2 3.1 0 5.2 2.1 5.2 5.2Z" />
                <path d="M16 23c3.1 0 5.2-2.1 5.2-5.2-3.1 0-5.2 2.1-5.2 5.2Z" />
            </g>
        </svg>
        """;

    public Task<DashboardResumenDto> ObtenerDashboardAsync() =>
        reporteRepository.ObtenerResumenDashboardAsync();

    // =========================================================================
    // 1. REPORTE DE VENTAS - EXCEL (ClosedXML)
    // =========================================================================
    public async Task<byte[]> GenerarExcelVentasAsync()
    {
        var ventas = await reporteRepository.ObtenerVentasParaReporteAsync();
        var fechaEmision = DateTime.Now;

        using var libro = new XLWorkbook();
        var hoja = libro.Worksheets.Add("Reporte Ventas");

        // Encabezado corporativo
        hoja.Range("A1:G1").Merge().Value = "PANADERÍA LOS SAUCES — REPORTE DE VENTAS";
        hoja.Range("A1:G1").Style.Font.Bold = true;
        hoja.Range("A1:G1").Style.Font.FontSize = 14;
        hoja.Range("A1:G1").Style.Font.FontColor = XLColor.FromHtml("#FFFCF6");
        hoja.Range("A1:G1").Style.Fill.BackgroundColor = XLColor.FromHtml(ColorMarca);
        hoja.Range("A1:G1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        hoja.Row(1).Height = 28;

        hoja.Range("A2:G2").Merge().Value = $"Fecha de emisión: {fechaEmision:dd/MM/yyyy HH:mm}   |   Registros activos: {ventas.Count}";
        hoja.Range("A2:G2").Style.Font.Italic = true;
        hoja.Range("A2:G2").Style.Font.FontColor = XLColor.FromHtml(ColorTextoSuave);
        hoja.Range("A2:G2").Style.Fill.BackgroundColor = XLColor.FromHtml(ColorCrema);
        hoja.Row(2).Height = 20;

        // Cabeceras de tabla (fila 4)
        string[] cabeceras = ["N° Venta", "Fecha", "Cliente", "Atendido por", "Productos vendidos", "Cant. Items", "Total (Bs.)"];
        for (int c = 0; c < cabeceras.Length; c++)
            hoja.Cell(4, c + 1).Value = cabeceras[c];

        var rangoCabecera = hoja.Range("A4:G4");
        rangoCabecera.Style.Font.Bold = true;
        rangoCabecera.Style.Font.FontColor = XLColor.FromHtml("#FFFCF6");
        rangoCabecera.Style.Fill.BackgroundColor = XLColor.FromHtml(ColorAcento);
        rangoCabecera.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        hoja.Row(4).Height = 22;

        // Datos (ODS 8: precisión de 2 decimales)
        int fila = 5;
        for (int i = 0; i < ventas.Count; i++)
        {
            var v = ventas[i];
            hoja.Cell(fila, 1).Value = v.Id;
            hoja.Cell(fila, 2).Value = v.Fecha;
            hoja.Cell(fila, 2).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
            hoja.Cell(fila, 3).Value = v.Cliente;
            hoja.Cell(fila, 4).Value = v.Personal;
            hoja.Cell(fila, 5).Value = v.ResumenProductos;
            hoja.Cell(fila, 6).Value = v.CantidadProductos;
            hoja.Cell(fila, 6).Style.NumberFormat.Format = "#,##0";
            hoja.Cell(fila, 7).Value = v.Total;
            hoja.Cell(fila, 7).Style.NumberFormat.Format = "#,##0.00";

            if (i % 2 == 1)
                hoja.Range(fila, 1, fila, 7).Style.Fill.BackgroundColor = XLColor.FromHtml(ColorFilaAlterna);

            hoja.Range(fila, 1, fila, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            hoja.Range(fila, 1, fila, 7).Style.Border.OutsideBorderColor = XLColor.FromHtml(ColorBorde);
            fila++;
        }

        // Fila de Total General
        hoja.Range(fila, 1, fila, 5).Merge().Value = "TOTAL GENERAL DE VENTAS";
        hoja.Cell(fila, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        hoja.Cell(fila, 6).Value = ventas.Sum(v => v.CantidadProductos);
        hoja.Cell(fila, 6).Style.NumberFormat.Format = "#,##0";
        hoja.Cell(fila, 7).Value = ventas.Sum(v => v.Total);
        hoja.Cell(fila, 7).Style.NumberFormat.Format = "#,##0.00";

        var rangoTotal = hoja.Range(fila, 1, fila, 7);
        rangoTotal.Style.Font.Bold = true;
        rangoTotal.Style.Font.FontColor = XLColor.FromHtml(ColorMarca);
        rangoTotal.Style.Fill.BackgroundColor = XLColor.FromHtml(ColorCrema);
        rangoTotal.Style.Border.TopBorder = XLBorderStyleValues.Medium;
        rangoTotal.Style.Border.BottomBorder = XLBorderStyleValues.Double;
        hoja.Row(fila).Height = 24;

        // Anchos fijos (compatibles con Linux/Ubuntu y Windows sin requerir Calibri)
        hoja.Column(1).Width = 11;
        hoja.Column(2).Width = 18;
        hoja.Column(3).Width = 24;
        hoja.Column(4).Width = 24;
        hoja.Column(5).Width = 42;
        hoja.Column(6).Width = 13;
        hoja.Column(7).Width = 16;

        using var memoria = new MemoryStream();
        libro.SaveAs(memoria);
        return memoria.ToArray();
    }

    // =========================================================================
    // 2. REPORTE DE VENTAS - PDF (QuestPDF)
    // =========================================================================
    public async Task<byte[]> GenerarPdfVentasAsync()
    {
        var ventas = await reporteRepository.ObtenerVentasParaReporteAsync();
        var fechaEmision = DateTime.Now;
        var totalGeneral = ventas.Sum(v => v.Total);
        var totalItems = ventas.Sum(v => v.CantidadProductos);

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9.5f).FontColor(ColorTexto));

                page.Header().Element(h => ConstruirEncabezadoPdf(h, "Reporte de Ventas", fechaEmision));

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Spacing(12);

                    // Tarjetas resumen
                    col.Item().Row(row =>
                    {
                        row.Spacing(10);
                        row.RelativeItem().Element(c => TarjetaKpiPdf(c, "Ventas Registradas", ventas.Count.ToString()));
                        row.RelativeItem().Element(c => TarjetaKpiPdf(c, "Unidades Vendidas", totalItems.ToString("N0")));
                        row.RelativeItem().Element(c => TarjetaKpiPdf(c, "Ingresos Totales", $"Bs. {totalGeneral:N2}"));
                    });

                    // Tabla de ventas
                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(32);  // #
                            c.ConstantColumn(72);  // Fecha
                            c.RelativeColumn(1.3f); // Cliente
                            c.RelativeColumn(1.2f); // Personal
                            c.RelativeColumn(1.8f); // Detalle
                            c.ConstantColumn(75);  // Total
                        });

                        table.Header(h =>
                        {
                            CeldaHeaderPdf(h.Cell(), "#");
                            CeldaHeaderPdf(h.Cell(), "Fecha");
                            CeldaHeaderPdf(h.Cell(), "Cliente");
                            CeldaHeaderPdf(h.Cell(), "Personal");
                            CeldaHeaderPdf(h.Cell(), "Productos");
                            CeldaHeaderPdf(h.Cell(), "Total (Bs.)", alinearDerecha: true);
                        });

                        if (ventas.Count == 0)
                        {
                            table.Cell().ColumnSpan(6).Padding(14).AlignCenter()
                                .Text("No existen ventas activas registradas.").Italic().FontColor(ColorTextoSuave);
                        }
                        else
                        {
                            for (int i = 0; i < ventas.Count; i++)
                            {
                                var v = ventas[i];
                                var fondo = i % 2 == 1 ? ColorFilaAlterna : "#FFFFFF";

                                CeldaDatoPdf(table.Cell(), v.Id.ToString(), fondo);
                                CeldaDatoPdf(table.Cell(), v.Fecha.ToString("dd/MM/yyyy"), fondo);
                                CeldaDatoPdf(table.Cell(), v.Cliente, fondo);
                                CeldaDatoPdf(table.Cell(), v.Personal, fondo);
                                CeldaDatoPdf(table.Cell(), v.ResumenProductos, fondo);
                                CeldaDatoPdf(table.Cell(), v.Total.ToString("N2"), fondo, alinearDerecha: true, negrita: true);
                            }

                            table.Cell().ColumnSpan(5).Background(ColorCrema).BorderTop(1.5f).BorderColor(ColorMarca)
                                .Padding(6).AlignRight().Text("TOTAL GENERAL (Bs.)").SemiBold().FontColor(ColorMarca);
                            table.Cell().Background(ColorCrema).BorderTop(1.5f).BorderColor(ColorMarca)
                                .Padding(6).AlignRight().Text(totalGeneral.ToString("N2")).Bold().FontColor(ColorMarca);
                        }
                    });
                });

                page.Footer().Element(ConstruirPiePdf);
            });
        }).GeneratePdf();
    }

    // =========================================================================
    // 3. REPORTE DE COMPRAS DE INSUMOS - EXCEL (ClosedXML)
    // =========================================================================
    public async Task<byte[]> GenerarExcelComprasInsumosAsync()
    {
        var detalles = await reporteRepository.ObtenerComprasInsumosParaReporteAsync();
        var fechaEmision = DateTime.Now;

        using var libro = new XLWorkbook();
        var hoja = libro.Worksheets.Add("Compras de Insumos");

        // Encabezado corporativo
        hoja.Range("A1:I1").Merge().Value = "PANADERÍA LOS SAUCES — REPORTE DE COMPRAS DE INSUMOS";
        hoja.Range("A1:I1").Style.Font.Bold = true;
        hoja.Range("A1:I1").Style.Font.FontSize = 14;
        hoja.Range("A1:I1").Style.Font.FontColor = XLColor.FromHtml("#FFFCF6");
        hoja.Range("A1:I1").Style.Fill.BackgroundColor = XLColor.FromHtml(ColorMarca);
        hoja.Range("A1:I1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        hoja.Row(1).Height = 28;

        hoja.Range("A2:I2").Merge().Value = $"Fecha de emisión: {fechaEmision:dd/MM/yyyy HH:mm}   |   Líneas registradas: {detalles.Count}";
        hoja.Range("A2:I2").Style.Font.Italic = true;
        hoja.Range("A2:I2").Style.Font.FontColor = XLColor.FromHtml(ColorTextoSuave);
        hoja.Range("A2:I2").Style.Fill.BackgroundColor = XLColor.FromHtml(ColorCrema);
        hoja.Row(2).Height = 20;

        string[] cabeceras =
        [
            "N° Compra", "Fecha", "Proveedor", "Responsable",
            "Insumo", "Unidad", "Cantidad", "Costo Unit. (Bs.)", "Subtotal (Bs.)"
        ];
        for (int c = 0; c < cabeceras.Length; c++)
            hoja.Cell(4, c + 1).Value = cabeceras[c];

        var rangoCabecera = hoja.Range("A4:I4");
        rangoCabecera.Style.Font.Bold = true;
        rangoCabecera.Style.Font.FontColor = XLColor.FromHtml("#FFFCF6");
        rangoCabecera.Style.Fill.BackgroundColor = XLColor.FromHtml(ColorAcento);
        rangoCabecera.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        hoja.Row(4).Height = 22;

        int fila = 5;
        for (int i = 0; i < detalles.Count; i++)
        {
            var d = detalles[i];
            hoja.Cell(fila, 1).Value = d.CompraId;
            hoja.Cell(fila, 2).Value = d.Fecha;
            hoja.Cell(fila, 2).Style.DateFormat.Format = "dd/MM/yyyy";
            hoja.Cell(fila, 3).Value = d.Proveedor;
            hoja.Cell(fila, 4).Value = d.Personal;
            hoja.Cell(fila, 5).Value = d.Insumo;
            hoja.Cell(fila, 6).Value = d.UnidadMedida;
            hoja.Cell(fila, 7).Value = d.Cantidad;
            hoja.Cell(fila, 7).Style.NumberFormat.Format = "#,##0.00";
            hoja.Cell(fila, 8).Value = d.CostoUnitario;
            hoja.Cell(fila, 8).Style.NumberFormat.Format = "#,##0.00";
            hoja.Cell(fila, 9).Value = d.Subtotal;
            hoja.Cell(fila, 9).Style.NumberFormat.Format = "#,##0.00";

            if (i % 2 == 1)
                hoja.Range(fila, 1, fila, 9).Style.Fill.BackgroundColor = XLColor.FromHtml(ColorFilaAlterna);

            hoja.Range(fila, 1, fila, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            hoja.Range(fila, 1, fila, 9).Style.Border.OutsideBorderColor = XLColor.FromHtml(ColorBorde);
            fila++;
        }

        hoja.Range(fila, 1, fila, 8).Merge().Value = "TOTAL INVERTIDO EN INSUMOS (Bs.)";
        hoja.Cell(fila, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        hoja.Cell(fila, 9).Value = detalles.Sum(d => d.Subtotal);
        hoja.Cell(fila, 9).Style.NumberFormat.Format = "#,##0.00";

        var rangoTotal = hoja.Range(fila, 1, fila, 9);
        rangoTotal.Style.Font.Bold = true;
        rangoTotal.Style.Font.FontColor = XLColor.FromHtml(ColorMarca);
        rangoTotal.Style.Fill.BackgroundColor = XLColor.FromHtml(ColorCrema);
        rangoTotal.Style.Border.TopBorder = XLBorderStyleValues.Medium;
        rangoTotal.Style.Border.BottomBorder = XLBorderStyleValues.Double;
        hoja.Row(fila).Height = 24;

        hoja.Column(1).Width = 12;
        hoja.Column(2).Width = 14;
        hoja.Column(3).Width = 26;
        hoja.Column(4).Width = 22;
        hoja.Column(5).Width = 26;
        hoja.Column(6).Width = 10;
        hoja.Column(7).Width = 13;
        hoja.Column(8).Width = 17;
        hoja.Column(9).Width = 17;

        using var memoria = new MemoryStream();
        libro.SaveAs(memoria);
        return memoria.ToArray();
    }

    // =========================================================================
    // 4. REPORTE DE COMPRAS DE INSUMOS - PDF (QuestPDF)
    // =========================================================================
    public async Task<byte[]> GenerarPdfComprasInsumosAsync()
    {
        var detalles = await reporteRepository.ObtenerComprasInsumosParaReporteAsync();
        var fechaEmision = DateTime.Now;
        var totalInvertido = detalles.Sum(d => d.Subtotal);
        var comprasDistintas = detalles.Select(d => d.CompraId).Distinct().Count();

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.Letter.Landscape());
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(9.5f).FontColor(ColorTexto));

                page.Header().Element(h => ConstruirEncabezadoPdf(h, "Reporte de Compras de Insumos", fechaEmision));

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Spacing(12);

                    col.Item().Row(row =>
                    {
                        row.Spacing(10);
                        row.RelativeItem().Element(c => TarjetaKpiPdf(c, "Compras Activas", comprasDistintas.ToString()));
                        row.RelativeItem().Element(c => TarjetaKpiPdf(c, "Insumos Adquiridos (Líneas)", detalles.Count.ToString()));
                        row.RelativeItem().Element(c => TarjetaKpiPdf(c, "Inversión Total", $"Bs. {totalInvertido:N2}"));
                    });

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.ConstantColumn(38);   // Compra #
                            c.ConstantColumn(68);   // Fecha
                            c.RelativeColumn(1.4f); // Proveedor
                            c.RelativeColumn(1.2f); // Responsable
                            c.RelativeColumn(1.4f); // Insumo
                            c.ConstantColumn(62);   // Cantidad
                            c.ConstantColumn(72);   // Costo Unit.
                            c.ConstantColumn(78);   // Subtotal
                        });

                        table.Header(h =>
                        {
                            CeldaHeaderPdf(h.Cell(), "N°");
                            CeldaHeaderPdf(h.Cell(), "Fecha");
                            CeldaHeaderPdf(h.Cell(), "Proveedor");
                            CeldaHeaderPdf(h.Cell(), "Responsable");
                            CeldaHeaderPdf(h.Cell(), "Insumo");
                            CeldaHeaderPdf(h.Cell(), "Cantidad", alinearDerecha: true);
                            CeldaHeaderPdf(h.Cell(), "Costo Unit.", alinearDerecha: true);
                            CeldaHeaderPdf(h.Cell(), "Subtotal (Bs.)", alinearDerecha: true);
                        });

                        if (detalles.Count == 0)
                        {
                            table.Cell().ColumnSpan(8).Padding(14).AlignCenter()
                                .Text("No existen compras de insumos registradas.").Italic().FontColor(ColorTextoSuave);
                        }
                        else
                        {
                            for (int i = 0; i < detalles.Count; i++)
                            {
                                var d = detalles[i];
                                var fondo = i % 2 == 1 ? ColorFilaAlterna : "#FFFFFF";

                                CeldaDatoPdf(table.Cell(), $"#{d.CompraId}", fondo);
                                CeldaDatoPdf(table.Cell(), d.Fecha.ToString("dd/MM/yyyy"), fondo);
                                CeldaDatoPdf(table.Cell(), d.Proveedor, fondo);
                                CeldaDatoPdf(table.Cell(), d.Personal, fondo);
                                CeldaDatoPdf(table.Cell(), $"{d.Insumo} ({d.UnidadMedida})", fondo);
                                CeldaDatoPdf(table.Cell(), d.Cantidad.ToString("N2"), fondo, alinearDerecha: true);
                                CeldaDatoPdf(table.Cell(), d.CostoUnitario.ToString("N2"), fondo, alinearDerecha: true);
                                CeldaDatoPdf(table.Cell(), d.Subtotal.ToString("N2"), fondo, alinearDerecha: true, negrita: true);
                            }

                            table.Cell().ColumnSpan(7).Background(ColorCrema).BorderTop(1.5f).BorderColor(ColorMarca)
                                .Padding(6).AlignRight().Text("TOTAL INVERTIDO (Bs.)").SemiBold().FontColor(ColorMarca);
                            table.Cell().Background(ColorCrema).BorderTop(1.5f).BorderColor(ColorMarca)
                                .Padding(6).AlignRight().Text(totalInvertido.ToString("N2")).Bold().FontColor(ColorMarca);
                        }
                    });
                });

                page.Footer().Element(ConstruirPiePdf);
            });
        }).GeneratePdf();
    }

    // =========================================================================
    // COMPONENTES REUTILIZABLES DE QUESTPDF (DRY)
    // =========================================================================
    private static void ConstruirEncabezadoPdf(IContainer container, string tituloReporte, DateTime fechaEmision)
    {
        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                row.ConstantItem(44).Height(44).Svg(LogoSvg);

                row.RelativeItem().PaddingLeft(12).Column(info =>
                {
                    info.Item().Text("Panadería Los Sauces").FontSize(18).Bold().FontColor(ColorMarca);
                    info.Item().Text(tituloReporte).FontSize(12).SemiBold().FontColor(ColorAcento);
                });

                row.ConstantItem(170).AlignRight().AlignMiddle().Column(meta =>
                {
                    meta.Item().AlignRight().Text("Fecha de emisión").FontSize(8).FontColor(ColorTextoSuave);
                    meta.Item().AlignRight().Text(fechaEmision.ToString("dd/MM/yyyy HH:mm")).FontSize(10).SemiBold();
                });
            });

            col.Item().PaddingTop(8).LineHorizontal(1.5f).LineColor(ColorMarca);
        });
    }

    private static void TarjetaKpiPdf(IContainer container, string titulo, string valor)
    {
        container
            .Background(ColorFilaAlterna)
            .Border(1)
            .BorderColor(ColorBorde)
            .Padding(8)
            .Column(col =>
            {
                col.Item().Text(titulo).FontSize(8).FontColor(ColorTextoSuave);
                col.Item().PaddingTop(2).Text(valor).FontSize(13).Bold().FontColor(ColorMarca);
            });
    }

    private static void CeldaHeaderPdf(IContainer cell, string texto, bool alinearDerecha = false)
    {
        var styled = cell.Background(ColorMarca).PaddingVertical(6).PaddingHorizontal(5);
        var text = alinearDerecha ? styled.AlignRight().Text(texto) : styled.Text(texto);
        text.FontColor("#FFFCF6").SemiBold().FontSize(9);
    }

    private static void CeldaDatoPdf(IContainer cell, string texto, string fondo, bool alinearDerecha = false, bool negrita = false)
    {
        var styled = cell.Background(fondo).BorderBottom(0.5f).BorderColor(ColorBorde).PaddingVertical(5).PaddingHorizontal(5);
        var text = alinearDerecha ? styled.AlignRight().Text(texto) : styled.Text(texto);
        if (negrita) text.SemiBold();
    }

    private static void ConstruirPiePdf(IContainer container)
    {
        container.BorderTop(0.5f).BorderColor(ColorBorde).PaddingTop(6).Row(row =>
        {
            row.RelativeItem().Text("Panadería Los Sauces · Documento generado automáticamente")
                .FontSize(8).FontColor(ColorTextoSuave);

            row.ConstantItem(120).AlignRight().Text(text =>
            {
                text.DefaultTextStyle(x => x.FontSize(8).FontColor(ColorTextoSuave));
                text.Span("Página ");
                text.CurrentPageNumber();
                text.Span(" de ");
                text.TotalPages();
            });
        });
    }
}