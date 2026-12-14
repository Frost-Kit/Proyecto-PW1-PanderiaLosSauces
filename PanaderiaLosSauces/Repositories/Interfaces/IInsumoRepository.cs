using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IInsumoRepository : IRepository<Insumo>
{
    Task<IEnumerable<Insumo>> ListarActivosAsync(string? buscar);
}