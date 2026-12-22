using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IDetalleVentaRepository
    : IRepository<DetalleVenta>
{
    Task<IEnumerable<DetalleVenta>>
        GetAllConRelacionesAsync();

    Task<IEnumerable<DetalleVenta>>
        GetByVentaIdAsync(int ventaId);
}