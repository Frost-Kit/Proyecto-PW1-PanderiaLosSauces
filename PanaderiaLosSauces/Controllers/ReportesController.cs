using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanaderiaLosSauces.Services.Interfaces;

namespace PanaderiaLosSauces.Controllers;

[Authorize]
[Route("api/reportes")]
public class ReportesController(IReporteService reporteService) : Controller
{
    private const string ExcelMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    [HttpGet("dashboard")]
    public async Task<IActionResult> ObtenerDashboard()
    {
        var datos = await reporteService.ObtenerDashboardAsync();
        return Ok(datos);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("ventas/pdf")]
    public async Task<IActionResult> DescargarVentasPdf()
    {
        var pdf = await reporteService.GenerarPdfVentasAsync();
        var nombreArchivo = $"Reporte_Ventas_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
        return File(pdf, "application/pdf", nombreArchivo);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("ventas/excel")]
    public async Task<IActionResult> DescargarVentasExcel()
    {
        var excel = await reporteService.GenerarExcelVentasAsync();
        var nombreArchivo = $"Reporte_Ventas_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
        return File(excel, ExcelMime, nombreArchivo);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("compras/pdf")]
    public async Task<IActionResult> DescargarComprasPdf()
    {
        var pdf = await reporteService.GenerarPdfComprasInsumosAsync();
        var nombreArchivo = $"Reporte_Compras_Insumos_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
        return File(pdf, "application/pdf", nombreArchivo);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("compras/excel")]
    public async Task<IActionResult> DescargarComprasExcel()
    {
        var excel = await reporteService.GenerarExcelComprasInsumosAsync();
        var nombreArchivo = $"Reporte_Compras_Insumos_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
        return File(excel, ExcelMime, nombreArchivo);
    }
}