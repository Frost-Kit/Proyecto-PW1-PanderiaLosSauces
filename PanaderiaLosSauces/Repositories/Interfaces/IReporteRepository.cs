using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IReporteRepository
{
    Task<List<ReporteVentaFilaDto>> ObtenerVentasParaReporteAsync();
    Task<List<ReporteCompraInsumoFilaDto>> ObtenerComprasInsumosParaReporteAsync();
    Task<DashboardResumenDto> ObtenerResumenDashboardAsync();
}