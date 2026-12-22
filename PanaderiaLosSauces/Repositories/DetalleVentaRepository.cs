using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class DetalleVentaRepository
    : Repository<DetalleVenta>, IDetalleVentaRepository
{
    public DetalleVentaRepository(
        PanaderiaLosSaucesDbContext context)
        : base(context)
    {
    }

    public async Task<IEnumerable<DetalleVenta>>
        GetAllConRelacionesAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(d => d.Venta)
            .Include(d => d.Producto)
            .Include(d => d.LoteProducto)
                .ThenInclude(lp => lp!.Lote)
            .ToListAsync();
    }

    public async Task<IEnumerable<DetalleVenta>>
        GetByVentaIdAsync(int ventaId)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(d => d.Producto)
            .Include(d => d.LoteProducto)
                .ThenInclude(lp => lp!.Lote)
            .Where(d => d.VentaId == ventaId)
            .ToListAsync();
    }
}