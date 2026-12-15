using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class CargoRolRepository : Repository<CargoRol>, ICargoRolRepository
{
    public CargoRolRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<CargoRol>> GetTodosConPersonalAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.Personales)
            .OrderBy(c => c.Nombre)
            .ToListAsync();
    }

    public async Task<IEnumerable<CargoRol>> GetActivosAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(c => c.Estado == 1)
            .OrderBy(c => c.Nombre)
            .ToListAsync();
    }

    public async Task<CargoRol?> GetPorNombreAsync(string nombre)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Nombre == nombre);
    }

    public async Task<bool> ExisteNombreAsync(string nombre)
    {
        return await _dbSet
            .AnyAsync(c => c.Nombre == nombre);
    }
}
