using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories.Interfaces;

public interface ILoteRepository : IRepository<Lote>
{
    Task<bool> CodigoExisteAsync(string codigoLote, int? excluirId = null);
}