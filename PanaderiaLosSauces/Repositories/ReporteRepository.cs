using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Repositories;

public class ReporteRepository(PanaderiaLosSaucesDbContext db) : IReporteRepository
{
    public async Task<List<ReporteVentaFilaDto>> ObtenerVentasParaReporteAsync()
    {
        var filas = await db.Ventas
            .AsNoTracking()
            .Where(v => v.Estado == Estados.Activo)
            .OrderByDescending(v => v.FechaVenta)
            .Select(v => new
            {
                v.Id,
                v.FechaVenta,
                Cliente = (v.Cliente.Nombre + " " + v.Cliente.ApellidoPat).Trim(),
                Personal = (v.Personal.Nombre + " " + v.Personal.ApellidoPat).Trim(),
                v.Total,
                Detalles = v.DetallesVenta.Select(d => new
                {
                    d.Producto.Nombre,
                    d.Cantidad
                }).ToList()
            })
            .ToListAsync();

        return filas.Select(v => new ReporteVentaFilaDto
        {
            Id = v.Id,
            Fecha = v.FechaVenta.ToLocalTime(),
            Cliente = v.Cliente,
            Personal = v.Personal,
            CantidadProductos = v.Detalles.Sum(d => d.Cantidad),
            ResumenProductos = string.Join(", ", v.Detalles.Select(d => $"{d.Nombre} (x{d.Cantidad})")),
            Total = v.Total
        }).ToList();
    }

    public async Task<List<ReporteCompraInsumoFilaDto>> ObtenerComprasInsumosParaReporteAsync()
    {
        var filas = await db.DetallesCompra
            .AsNoTracking()
            .Where(d => d.Compra.Estado == Estados.Activo)
            .OrderByDescending(d => d.Compra.FechaCompra)
            .ThenBy(d => d.CompraId)
            .Select(d => new ReporteCompraInsumoFilaDto
            {
                CompraId = d.CompraId,
                Fecha = d.Compra.FechaCompra,
                Proveedor = d.Compra.Proveedor.Nombre,
                Personal = (d.Compra.Personal.Nombre + " " + d.Compra.Personal.ApellidoPat).Trim(),
                Insumo = d.Insumo.Nombre,
                UnidadMedida = d.Insumo.UnidadMedida,
                Cantidad = d.Cantidad,
                CostoUnitario = d.CostoUnitario,
                Subtotal = d.Cantidad * d.CostoUnitario
            })
            .ToListAsync();

        foreach (var fila in filas)
            fila.Fecha = fila.Fecha.ToLocalTime();

        return filas;
    }

    public async Task<DashboardResumenDto> ObtenerResumenDashboardAsync()
    {
        var resumenVentas = await db.Ventas
            .AsNoTracking()
            .Where(v => v.Estado == Estados.Activo)
            .GroupBy(_ => 1)
            .Select(g => new { Cantidad = g.Count(), Total = g.Sum(v => v.Total) })
            .FirstOrDefaultAsync();

        var resumenCompras = await db.Compras
            .AsNoTracking()
            .Where(c => c.Estado == Estados.Activo)
            .GroupBy(_ => 1)
            .Select(g => new { Cantidad = g.Count(), Total = g.Sum(c => c.Total) })
            .FirstOrDefaultAsync();

        // LINQ agrupado: ingresos por producto vendido
        var ventasPorProducto = await db.DetallesVenta
            .AsNoTracking()
            .Where(d => d.Venta.Estado == Estados.Activo)
            .GroupBy(d => d.Producto.Nombre)
            .Select(g => new PuntoGraficoDto
            {
                Etiqueta = g.Key,
                Valor = g.Sum(d => d.Subtotal)
            })
            .OrderByDescending(x => x.Valor)
            .ToListAsync();

        // LINQ agrupado: inversión en insumos por proveedor
        var comprasPorProveedor = await db.Compras
            .AsNoTracking()
            .Where(c => c.Estado == Estados.Activo)
            .GroupBy(c => c.Proveedor.Nombre)
            .Select(g => new PuntoGraficoDto
            {
                Etiqueta = g.Key,
                Valor = g.Sum(c => c.Total)
            })
            .OrderByDescending(x => x.Valor)
            .ToListAsync();

        // LINQ agrupado por fecha (Year/Month/Day evita problemas de zona horaria en Npgsql)
        var ventasPorFecha = await db.Ventas
            .AsNoTracking()
            .Where(v => v.Estado == Estados.Activo)
            .GroupBy(v => new { v.FechaVenta.Year, v.FechaVenta.Month, v.FechaVenta.Day })
            .Select(g => new { g.Key.Year, g.Key.Month, g.Key.Day, Total = g.Sum(v => v.Total) })
            .ToListAsync();

        var comprasPorFecha = await db.Compras
            .AsNoTracking()
            .Where(c => c.Estado == Estados.Activo)
            .GroupBy(c => new { c.FechaCompra.Year, c.FechaCompra.Month, c.FechaCompra.Day })
            .Select(g => new { g.Key.Year, g.Key.Month, g.Key.Day, Total = g.Sum(c => c.Total) })
            .ToListAsync();

        var mapaVentas = ventasPorFecha.ToDictionary(
            x => new DateOnly(x.Year, x.Month, x.Day),
            x => x.Total);

        var mapaCompras = comprasPorFecha.ToDictionary(
            x => new DateOnly(x.Year, x.Month, x.Day),
            x => x.Total);

        var todasLasFechas = mapaVentas.Keys
            .Union(mapaCompras.Keys)
            .OrderBy(f => f)
            .ToList();

        var comparativa = todasLasFechas.Select(fecha => new ComparativaFechaDto
        {
            Fecha = fecha.ToString("dd/MM/yyyy"),
            Ventas = mapaVentas.GetValueOrDefault(fecha, 0m),
            Compras = mapaCompras.GetValueOrDefault(fecha, 0m)
        }).ToList();

        var totalVentas = resumenVentas?.Total ?? 0m;
        var totalCompras = resumenCompras?.Total ?? 0m;

        return new DashboardResumenDto
        {
            TotalVentas = totalVentas,
            CantidadVentas = resumenVentas?.Cantidad ?? 0,
            TotalCompras = totalCompras,
            CantidadCompras = resumenCompras?.Cantidad ?? 0,
            BalanceNeto = totalVentas - totalCompras,
            VentasPorProducto = ventasPorProducto,
            ComprasPorProveedor = comprasPorProveedor,
            ComparativaPorFecha = comparativa
        };
    }
}