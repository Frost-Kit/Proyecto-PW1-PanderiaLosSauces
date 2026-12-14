using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.DTOs;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Repositories;

public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(PanaderiaLosSaucesDbContext context) : base(context) { }

    public async Task<IEnumerable<CategoriaItemDto>> GetCategoriasActivasAsync(string? buscar)
    {
        var query = _context.Categorias
            .AsNoTracking()
            .Where(c => c.Id != 5)
            .Select(c => new CategoriaItemDto(
                c.Id,
                c.Nombre,
                c.Descripcion,
                c.Estado
            ));
        
        return await query.ToListAsync();
    }
}