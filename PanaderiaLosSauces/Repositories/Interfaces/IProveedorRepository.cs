using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IProveedorRepository : IRepository<Proveedor>
{
    Task<IEnumerable<Proveedor>> GetActivosAsync();
    Task<IEnumerable<Proveedor>> ListarAsync(string? buscar = null);
    Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null);
}
