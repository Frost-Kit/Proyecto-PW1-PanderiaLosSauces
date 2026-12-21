using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class LoteRepository(PanaderiaLosSaucesDbContext context) 
    : Repository<Lote>(context), ILoteRepository
{
    public async Task<bool> CodigoExisteAsync(string codigoLote, int? excluirId = null)
    {
        var lotes = _context.Lotes.Where(lote => lote.CodigoLote == codigoLote);
        if (excluirId.HasValue)
            lotes = lotes.Where(lote => lote.Id != excluirId.Value);

        return await lotes.AnyAsync();
    }
}
