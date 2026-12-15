using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface ICargoRolRepository : IRepository<CargoRol>
{
    Task<IEnumerable<CargoRol>> GetTodosConPersonalAsync();
    Task<IEnumerable<CargoRol>> GetActivosAsync();
    Task<CargoRol?> GetPorNombreAsync(string nombre);
    Task<bool> ExisteNombreAsync(string nombre);
}
