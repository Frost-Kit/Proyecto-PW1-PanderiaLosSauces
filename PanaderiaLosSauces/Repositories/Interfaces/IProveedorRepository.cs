using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repository.Interfaces;

public interface IProveedorRepository : IRepository<Proveedor>
{
    Task<IEnumerable<Proveedor>> GetActivosAsync();
}