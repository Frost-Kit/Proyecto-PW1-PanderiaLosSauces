using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class PersonalRepository : Repository<Personal>, IPersonalRepository
{
    public PersonalRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Personal>> GetTodosConCargoAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(p => p.CargoRol)
            .OrderBy(p => p.ApellidoPat)
            .ThenBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<Personal?> GetPorIdConCargoAsync(int id)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(p => p.CargoRol)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Personal>> GetPorCargoAsync(int cargoRolId)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(p => p.CargoRol)
            .Where(p => p.CargoRolId == cargoRolId)
            .OrderBy(p => p.ApellidoPat)
            .ThenBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<Personal?> GetPorDocumentoAsync(string documentoIdentidad)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.DocumentoIdentidad == documentoIdentidad);
    }
}
