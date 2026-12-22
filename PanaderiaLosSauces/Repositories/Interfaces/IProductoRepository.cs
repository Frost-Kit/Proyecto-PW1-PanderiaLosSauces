using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IProductoRepository : IRepository<Producto>
{
    public Task<IEnumerable<Producto>> ListarActivosAsync(string? buscar);
    Task<IEnumerable<Producto>> DarActivosAsync();
}