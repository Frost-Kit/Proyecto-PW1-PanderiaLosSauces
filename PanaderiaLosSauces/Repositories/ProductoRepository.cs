using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Repositories;

public class ProductoRepository(PanaderiaLosSaucesDbContext context)
    : Repository<Producto>(context), IProductoRepository
{
    public async Task<IEnumerable<Producto>> ListarActivosAsync(string? buscar)
    {
        var query = _context.Productos.AsNoTracking()
            .Include(p => p.Categoria)
            .Include(p => p.Lotes)
                .ThenInclude(p => p.Lote)
            .Where(p => p.Estado != Estados.Eliminado);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim().ToLower();
            query = query.Where(p =>
                p.Nombre.ToLower().Contains(texto) ||
                p.Categoria.Nombre.ToLower().Contains(texto) ||
                ( p.Descripcion != null && p.Descripcion.ToLower().Contains(texto) ) ||
                p.PrecioVenta.ToString().ToLower().Contains(texto)
            );
        }

        return await query.OrderBy(p => p.Id).ToListAsync();
    }

    public async Task<IEnumerable<Producto>> DarActivosAsync() 
        => await _context.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Lotes)
                .ThenInclude(p => p.Lote)
            .Where(p => p.Estado != Estados.Eliminado)
            .OrderBy(p => p.Id).ToListAsync();
    
}
