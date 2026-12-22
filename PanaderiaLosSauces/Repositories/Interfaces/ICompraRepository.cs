using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface ICompraRepository : IRepository<Compra>
{
    Task<IEnumerable<Compra>> GetAllConRelacionesAsync();
    Task<IEnumerable<Compra>> BuscarConRelacionesAsync(string? buscar = null);
    Task<Compra?> GetByIdConDetallesAsync(int id);
}
