using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Repositories;

public class InsumoRepository(PanaderiaLosSaucesDbContext context)
    : Repository<Insumo>(context), IInsumoRepository
{
    public async Task<IEnumerable<Insumo>> ListarActivosAsync(string? buscar)
    {
        var query = _context.Insumos.AsNoTracking()
            .Include(i => i.Categoria)
            .Where(c => c.Estado != Estados.Eliminado);
        
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim().ToLower();
            query = query.Where(c => 
                c.Nombre.ToLower().Contains(texto) ||
                ( c.Categoria.Nombre != null && c.Categoria.Nombre.ToLower().Contains(texto) )
            );
        }
        
        return await query.OrderBy(i => i.Id).ToListAsync();
    }
}
