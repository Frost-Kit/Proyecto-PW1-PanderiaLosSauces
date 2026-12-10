using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface IInsumoRepository : IRepository<Insumo>
{
    public Task<IEnumerable<Insumo>> GetTodosConCategoriasAsync();
}