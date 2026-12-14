using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class ProductoRepository : Repository<Producto>, IProductoRepository
{
    public ProductoRepository(PanaderiaLosSaucesDbContext context) : base(context) { }

    public async Task<IEnumerable<Producto>> GetTodosConSuCategoriaAsync(string? buscar)
    {
        var query = _context.Productos
            .AsNoTracking()
            .Include(p => p.Categoria)
            .Where(p => p.Estado != 5);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim().ToLower();

            query = query.Where(p =>
                p.Nombre.ToLower().Contains(texto) ||
                p.Categoria.Nombre.ToLower().Contains(texto) ||
                ( p.Descripcion != null && p.Descripcion.ToLower().Contains(texto) ) ||
                p.PrecioVenta.ToString().ToLower().Contains(texto));
        }

        return await query
            .OrderBy(p => p.Id)
            .ToListAsync();
    }
}