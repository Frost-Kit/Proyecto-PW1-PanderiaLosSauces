using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class CargoRolRepository : Repository<CargoRol>, ICargoRol
{
    public CargoRolRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<CargoRol?> GetPorNombreAsync(string nombre)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Nombre == nombre);
    }

    public async Task<IEnumerable<CargoRol>> GetActivosAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(r => r.Estado == 1)
            .ToListAsync();
    }
}