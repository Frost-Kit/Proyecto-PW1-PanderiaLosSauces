using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface ICuentaRepository : IRepository<Cuenta>
{
    Task<IEnumerable<Cuenta>> GetTodasConPersonaAsync();
    Task<Cuenta?> GetPorUsuarioAsync(string usuario);
    Task<bool> ExisteUsuarioAsync(string usuario);
}
