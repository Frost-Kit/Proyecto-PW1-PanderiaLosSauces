using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface ILoteProductoRepository : IRepository<LoteProducto>
{
    Task<IEnumerable<LoteProducto>> GetByProductoIdAsync(int productoId);
}