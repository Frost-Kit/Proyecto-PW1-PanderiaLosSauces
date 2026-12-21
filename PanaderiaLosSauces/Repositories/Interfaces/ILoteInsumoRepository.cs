using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface ILoteInsumoRepository : IRepository<LoteInsumo>
{
    Task<IEnumerable<LoteInsumo>> GetByInsumoIdAsync(int insumoId);
}