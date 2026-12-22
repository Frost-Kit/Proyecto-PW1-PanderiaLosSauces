using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;
using System.Data;
using Npgsql;

namespace PanaderiaLosSauces.Repositories;

public class VentaRepository : Repository<Venta>,
    IVentaRepository
{
    public VentaRepository(
        PanaderiaLosSaucesDbContext context)
        : base(context)
    {
    }

    // Mostrar todas las ventas.
    public async Task<IEnumerable<Venta>>
        GetAllConRelacionesAsync()
    {
        return await _dbSet
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Personal)
            .OrderByDescending(v => v.FechaVenta)
            .ToListAsync();
    }

    // Obtener una venta con sus detalles.
    public async Task<Venta?> GetByIdConDetallesAsync(int id)
    {
        return await _dbSet
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Include(v => v.Personal)
            .Include(v => v.DetallesVenta)
                .ThenInclude(d => d.Producto)
            .Include(v => v.DetallesVenta)
                .ThenInclude(d => d.LoteProducto)
                .ThenInclude(lp => lp!.Lote)
            .FirstOrDefaultAsync(v => v.Id == id);
    }

    // Registrar una venta completa.
    public async Task<(int? Id, string? Error)>
        RegistrarVentaAsync(Venta venta)
    {
        try
        {
            await using var transaccion =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            // Verificar que existan productos.
            if (!venta.DetallesVenta.Any())
            {
                return (null,
                    "Debe agregar al menos un producto.");
            }

            foreach (var detalle in venta.DetallesVenta)
            {
                // Buscar el producto en la base de datos.
                var producto = await _context.Productos
                    .Include(p => p.Lotes)
                    .ThenInclude(lp => lp.Lote)
                    .FirstOrDefaultAsync(p => p.Id == detalle.ProductoId);

                // Verificar que el producto exista
                // y se encuentre activo.
                if (producto == null || producto.Estado != Estados.Activo)
                    return (null, "El producto seleccionado no está disponible.");

                // Validar que la cantidad sea mayor a cero.
                if (detalle.Cantidad <= 0)
                    return (null, "La cantidad debe ser mayor a cero.");

                // Lotes válidos ordenados por vencimiento más próximo (FEFO)
                var lotesDisponibles = producto.Lotes
                    .Where(lp => lp.Lote.FechaVencimiento >= DateTime.Today && lp.Lote is { Estado: Estados.Activo, CantidadActual: > 0 })
                    .OrderBy(lp => lp.Lote.FechaVencimiento)
                    .ThenBy(lp => lp.Lote.Id)
                    .ToList();

                decimal stockTotal = lotesDisponibles.Sum(lp => lp.Lote.CantidadActual);

                if (detalle.Cantidad > stockTotal)
                    return (null, $"Stock insuficiente para {producto.Nombre}. Disponibles: {stockTotal} unidades.");

                decimal restante = detalle.Cantidad;
                int? primerLoteProductoId = null;

                // Este bucle hace el descuento, la BigO esta por los cielos... XD
                foreach (var lp in lotesDisponibles)
                {
                    if (restante <= 0) break;

                    primerLoteProductoId ??= lp.Id;

                    decimal aDescontar = Math.Min(lp.Lote.CantidadActual, restante);
                    lp.Lote.CantidadActual -= aDescontar;
                    restante -= aDescontar;
                }

                // Obtener el precio real del producto.
                detalle.PrecioUnitario =
                    producto.PrecioVenta;

                // No es necesario seleccionar un lote.
                detalle.LoteProductoId = null;

                // Calcular el subtotal.
                detalle.CalcularSubtotal();
            }

            // Calcular el total general.
            venta.Total = venta.DetallesVenta
                .Sum(d => d.Subtotal);

            venta.FechaVenta = DateTime.UtcNow;
            venta.Estado = 1;

            // Registrar la venta y sus detalles.
            await _dbSet.AddAsync(venta);

            // Guardar todos los cambios.
            await _context.SaveChangesAsync();

            await transaccion.CommitAsync();

            return (venta.Id, null);
        }
        catch (Exception ex) when (
            ex is DbUpdateException or PostgresException)
        {
            return (null,
                "No se pudo registrar la venta. " +
                "Verifique el stock de los productos " +
                "e inténtelo nuevamente.");
        }
    }
}