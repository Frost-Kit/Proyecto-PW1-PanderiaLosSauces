using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IClienteRepository : IRepository<Cliente>
{
    Task<IEnumerable<Cliente>> GetTodosConVentasAsync();
    Task<Cliente?> GetPorIdConVentasAsync(int id);
    Task<Cliente?> GetPorDocumentoAsync(string documentoIdentidad);
}
