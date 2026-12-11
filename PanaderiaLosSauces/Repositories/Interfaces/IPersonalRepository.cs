using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IPersonal : IRepository<Personal>
{
    Task<IEnumerable<Personal>> GetTodosConDatosYCargoAsync();
    Task<Personal?> GetPorIdConDetallesAsync(int id);
    Task<IEnumerable<Personal>> GetPorCargoAsync(int cargoRolId);
}