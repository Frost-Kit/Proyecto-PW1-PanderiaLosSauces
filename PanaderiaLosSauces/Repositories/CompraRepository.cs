using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class CompraRepository : Repository<Compra>, ICompraRepository
{
    public CompraRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Compra>> GetAllConRelacionesAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.Proveedor)
            .Include(c => c.Personal)
            .Where(c => c.Estado == 1)
            .ToListAsync();
    }

    public async Task<Compra?> GetByIdConDetallesAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Proveedor)
            .Include(c => c.Personal)
            .Include(c => c.DetallesCompra)
                .ThenInclude(d => d.Insumo)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}