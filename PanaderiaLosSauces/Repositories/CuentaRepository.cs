using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Repositories;

public class CuentaRepository : Repository<Cuenta>, ICuenta
{
    public CuentaRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<Cuenta?> GetPorUsuarioAsync(string nombreUsuario)
    {
        return await _dbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);
    }

    public async Task<Cuenta?> GetConPersonalYRolAsync(int id)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(c => c.Personal)
                .ThenInclude(p => p.CargoRol)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> ExisteUsuarioAsync(string nombreUsuario)
    {
        return await _dbSet
            .AsNoTracking()
            .AnyAsync(u => u.NombreUsuario == nombreUsuario);
    }
}