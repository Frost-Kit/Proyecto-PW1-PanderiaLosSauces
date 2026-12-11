using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class PersonaRepository : Repository<Persona>, IPersona
{
    public PersonaRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<Persona?> GetPorCiNitAsync(string ciNit)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.CiNit == ciNit);
    }

    public async Task<IEnumerable<Persona>> BuscarPorNombreAsync(string termino)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(p => p.Nombre.Contains(termino))
            .ToListAsync();
    }
}