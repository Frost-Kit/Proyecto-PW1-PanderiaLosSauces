using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class ClienteRepository : Repository<Cliente>, IClienteRepository
{
    public ClienteRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Cliente>> GetTodosConVentasAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.Ventas)
            .OrderBy(c => c.ApellidoPat)
            .ThenBy(c => c.Nombre)
            .ToListAsync();
    }

    public async Task<Cliente?> GetPorIdConVentasAsync(int id)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.Ventas)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Cliente?> GetPorDocumentoAsync(string documentoIdentidad)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.DocumentoIdentidad == documentoIdentidad);
    }
}
