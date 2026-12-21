using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Services.Interfaces;

public interface IReporteService
{
    Task<DashboardResumenDto> ObtenerDashboardAsync();
    Task<byte[]> GenerarExcelVentasAsync();
    Task<byte[]> GenerarPdfVentasAsync();
    Task<byte[]> GenerarExcelComprasInsumosAsync();
    Task<byte[]> GenerarPdfComprasInsumosAsync();
}