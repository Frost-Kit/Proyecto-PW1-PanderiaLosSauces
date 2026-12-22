using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Repositories;

public class CompraRepository : Repository<Compra>, ICompraRepository
{
    public CompraRepository(PanaderiaLosSaucesDbContext context) : base(context)
    {
    }

    public Task<IEnumerable<Compra>> GetAllConRelacionesAsync() =>
        BuscarConRelacionesAsync(null);

    public async Task<IEnumerable<Compra>> BuscarConRelacionesAsync(string? buscar = null)
    {
        var query = _dbSet
            .AsNoTracking()
            .Include(c => c.Proveedor)
            .Include(c => c.Personal)
            .Include(c => c.DetallesCompra)
                .ThenInclude(d => d.Insumo)
            .Where(c => c.Estado != Estados.Eliminado && c.Estado != 0);

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim().ToLower();
            var esId = int.TryParse(texto.TrimStart('#'), out var idBuscado);

            query = query.Where(c =>
                (esId && c.Id == idBuscado) ||
                c.Proveedor.Nombre.ToLower().Contains(texto) ||
                c.Personal.Nombre.ToLower().Contains(texto) ||
                c.Personal.ApellidoPat.ToLower().Contains(texto) ||
                c.Personal.ApellidoMat.ToLower().Contains(texto) ||
                c.Total.ToString().ToLower().Contains(texto) ||
                c.DetallesCompra.Any(d => d.Insumo.Nombre.ToLower().Contains(texto)));
        }

        return await query
            .OrderByDescending(c => c.FechaCompra)
            .ThenByDescending(c => c.Id)
            .ToListAsync();
    }

    public async Task<Compra?> GetByIdConDetallesAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Proveedor)
            .Include(c => c.Personal)
            .Include(c => c.DetallesCompra)
                .ThenInclude(d => d.Insumo)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}
