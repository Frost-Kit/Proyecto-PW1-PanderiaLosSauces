using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class ClienteRepository : Repository<Cliente>, ICliente
{
    public ClienteRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Cliente>> GetTodosConPersonaAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.Persona)
            .ToListAsync();
    }

    public async Task<Cliente?> GetPorIdConDetallesAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Persona)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Cliente?> GetPorCiNitAsync(string ciNit)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.Persona)
            .FirstOrDefaultAsync(c => c.Persona != null && c.Persona.CiNit == ciNit);
    }
}