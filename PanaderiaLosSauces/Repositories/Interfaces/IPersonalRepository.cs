using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IPersonalRepository : IRepository<Personal>
{
    Task<IEnumerable<Personal>> GetTodosConCargoAsync();
    Task<Personal?> GetPorIdConCargoAsync(int id);
    Task<IEnumerable<Personal>> GetPorCargoAsync(int cargoRolId);
    Task<Personal?> GetPorDocumentoAsync(string documentoIdentidad);
}
