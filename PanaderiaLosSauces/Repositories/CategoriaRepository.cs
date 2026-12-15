using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Repositories;

public class CategoriaRepository(PanaderiaLosSaucesDbContext context)
    : Repository<Categoria>(context), ICategoriaRepository
{
    public async Task<IEnumerable<Categoria>> ListarActivasAsync(string? buscar)
    {
        var query = _context.Categorias.AsNoTracking()
            .Where(c => c.Estado != Estados.Eliminado);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim().ToLower();
            query = query.Where(c => 
                c.Nombre.ToLower().Contains(texto) || 
                ( c.Descripcion != null && c.Descripcion.ToLower().Contains(texto) )
            );
        }

        return await query.OrderBy(c => c.Nombre).ToListAsync();
    }
}
