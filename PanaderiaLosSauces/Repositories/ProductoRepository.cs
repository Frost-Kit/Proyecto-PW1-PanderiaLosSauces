using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class ProductoRepository(PanaderiaLosSaucesDbContext context)
    : Repository<Producto>(context), IProductoRepository
{
    public async Task<IEnumerable<Producto>> GetTodosConCategoriasAsync() =>
        await _context.Set<Producto>()
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.Estado != 5)
            .ToListAsync();
}