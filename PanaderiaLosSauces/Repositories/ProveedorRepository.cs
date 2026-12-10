using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repository.Interfaces;

namespace PanaderiaLosSauces.Repository;

public class ProveedorRepository : Repository<Proveedor>, IProveedorRepository
{
    public ProveedorRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Proveedor>> GetActivosAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(p => p.Estado == 1)
            .ToListAsync();
    }
}