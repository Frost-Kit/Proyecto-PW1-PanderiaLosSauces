using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class PersonaRepository : Repository<Persona>, IPersonaRepository
{
    public PersonaRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Persona>> GetTodasConCuentasAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(p => p.Cuentas)
            .OrderBy(p => p.ApellidoPat)
            .ThenBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<Persona?> GetPorDocumentoAsync(string documentoIdentidad)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.DocumentoIdentidad == documentoIdentidad);
    }

    public async Task<IEnumerable<Persona>> BuscarPorNombreAsync(string termino)
    {
        return await _dbSet
            .AsNoTracking()
            .Where(p => p.Nombre.Contains(termino) || p.ApellidoPat.Contains(termino))
            .OrderBy(p => p.ApellidoPat)
            .ThenBy(p => p.Nombre)
            .ToListAsync();
    }
}
