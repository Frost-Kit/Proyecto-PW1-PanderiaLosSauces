using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IVentaRepository : IRepository<Venta>
{
    Task<IEnumerable<Venta>> GetAllConRelacionesAsync();

    Task<Venta?> GetByIdConDetallesAsync(int id);
}