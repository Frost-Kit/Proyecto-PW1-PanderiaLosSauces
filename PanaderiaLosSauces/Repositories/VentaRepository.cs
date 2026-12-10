using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class VentaRepository : Repository<Venta>, IVentaRepository
{
    public VentaRepository(PanaderiaLosSaucesDbContext context)
        : base(context)
    {
    }

    public async Task<IEnumerable<Venta>> GetAllConRelacionesAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Personal)
            .ToListAsync();
    }

    public async Task<Venta?> GetByIdConDetallesAsync(int id)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Personal)
            .Include(v => v.DetallesVenta)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(v => v.Id == id);
    }
}