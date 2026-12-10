using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repository.Interfaces;

public interface ICompraRepository : IRepository<Compra>
{
    Task<IEnumerable<Compra>> GetAllConRelacionesAsync();
    Task<Compra?> GetByIdConDetallesAsync(int id);
}