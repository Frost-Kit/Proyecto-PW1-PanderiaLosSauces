using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface ICargoRol : IRepository<CargoRol>
{
    Task<CargoRol?> GetPorNombreAsync(string nombre);
    Task<IEnumerable<CargoRol>> GetActivosAsync();
}