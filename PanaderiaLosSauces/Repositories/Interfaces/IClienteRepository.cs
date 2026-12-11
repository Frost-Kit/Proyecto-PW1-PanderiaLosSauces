using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface ICliente : IRepository<Cliente>
{
    Task<IEnumerable<Cliente>> GetTodosConPersonaAsync();
    Task<Cliente?> GetConHistorialVentasAsync(int id);
}