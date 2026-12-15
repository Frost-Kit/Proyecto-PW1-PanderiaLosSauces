using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class CuentaRepository : Repository<Cuenta>, ICuentaRepository
{
    public CuentaRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Cuenta>> GetTodasConPersonaAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.Persona)
            .OrderBy(c => c.Usuario)
            .ToListAsync();
    }

    public async Task<Cuenta?> GetPorUsuarioAsync(string usuario)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.Persona)
            .FirstOrDefaultAsync(c => c.Usuario == usuario);
    }

    public async Task<bool> ExisteUsuarioAsync(string usuario)
    {
        return await _dbSet
            .AnyAsync(c => c.Usuario == usuario);
    }
}
