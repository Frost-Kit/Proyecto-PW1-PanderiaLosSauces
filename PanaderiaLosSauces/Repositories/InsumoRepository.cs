using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories;

public class InsumoRepository(PanaderiaLosSaucesDbContext context) 
    : Repository<Insumo>(context), IInsumoRepository
{
    public async Task<IEnumerable<Insumo>> GetTodosConCategoriasAsync() =>
        await _context.Set<Insumo>()
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.Estado != 5)
            .ToListAsync();
}