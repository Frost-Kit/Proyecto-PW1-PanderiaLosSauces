using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class LoteProductoRepository(PanaderiaLosSaucesDbContext context)
    : Repository<LoteProducto>(context), ILoteProductoRepository
{
    public async Task<IEnumerable<LoteProducto>> GetByProductoIdAsync(int productoId) =>
        await _dbSet
            .AsNoTracking()
            .Include(loteProducto => loteProducto.Lote)
            .Where(loteProducto => loteProducto.ProductoId == productoId)
            .ToListAsync();
}
