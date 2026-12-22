using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Repositories;

public class ProveedorRepository : Repository<Proveedor>, IProveedorRepository
{
    public ProveedorRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Proveedor>> GetActivosAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Where(p => p.Estado == Estados.Activo)
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<IEnumerable<Proveedor>> ListarAsync(string? buscar = null)
    {
        var query = _dbSet
            .AsNoTracking()
            .Where(p => p.Estado != Estados.Eliminado && p.Estado != 0);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim().ToLower();
            query = query.Where(p =>
                p.Nombre.ToLower().Contains(texto) ||
                p.Direccion.ToLower().Contains(texto) ||
                p.NombreContacto.ToLower().Contains(texto) ||
                p.TelefonoContacto.ToLower().Contains(texto));
        }

        return await query
            .OrderBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null)
    {
        var normalizado = nombre.Trim().ToLower();
        return await _dbSet
            .AsNoTracking()
            .AnyAsync(p =>
                p.Estado != Estados.Eliminado &&
                p.Estado != 0 &&
                p.Nombre.ToLower() == normalizado &&
                (!excluirId.HasValue || p.Id != excluirId.Value));
    }
}
