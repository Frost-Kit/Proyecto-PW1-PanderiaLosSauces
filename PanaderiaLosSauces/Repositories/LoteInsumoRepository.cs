using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class LoteInsumoRepository(PanaderiaLosSaucesDbContext context)
    : Repository<LoteInsumo>(context), ILoteInsumoRepository
{
    public async Task<IEnumerable<LoteInsumo>> GetByInsumoIdAsync(int insumoId) =>
        await _dbSet
            .AsNoTracking()
            .Include(loteInsumo => loteInsumo.Lote)
            .Where(loteInsumo => loteInsumo.InsumoId == insumoId)
            .ToListAsync();
}
