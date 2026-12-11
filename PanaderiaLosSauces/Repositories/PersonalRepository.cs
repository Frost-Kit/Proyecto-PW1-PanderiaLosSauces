using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class PersonalRepository : Repository<Personal>, IPersonal
{
    public PersonalRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Personal>> GetTodosConDatosYCargoAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(p => p.Persona)
            .Include(p => p.CargoRol)
            .ToListAsync();
    }

    public async Task<Personal?> GetPorIdConDetallesAsync(int id)
    {
        return await _dbSet //viene de repository
            .Include(p => p.Persona)
            .Include(p => p.CargoRol)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Personal>> GetPorCargoAsync(int cargoRolId)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(p => p.Persona)
            .Where(p => p.CargoRolId == cargoRolId)
            .ToListAsync();
    }
}