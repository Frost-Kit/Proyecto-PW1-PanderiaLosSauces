
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

public class DetalleVentaController : Controller
{
    private readonly IDetalleVentaRepository _detalleRepository;
    private readonly IVentaRepository _ventaRepository;
    private readonly IRepository<Producto> _productoRepository;
    private readonly IRepository<LoteProducto> _loteRepository;

    public DetalleVentaController(
        IDetalleVentaRepository detalleRepository,
        IVentaRepository ventaRepository,
        IRepository<Producto> productoRepository,
        IRepository<LoteProducto> loteRepository)
    {
        _detalleRepository = detalleRepository;
        _ventaRepository = ventaRepository;
        _productoRepository = productoRepository;
        _loteRepository = loteRepository;
    }

    // Mostrar los detalles registrados
    public async Task<IActionResult> Index()
    {
        var detalles = await _detalleRepository
            .GetAllConRelacionesAsync();

        return View(detalles);
    }

    // Mostrar formulario
    [HttpGet]
    public async Task<IActionResult> Create(int? ventaId)
    {
        var model = new DetalleVentaViewModel
        {
            VentaId = ventaId ?? 0
        };

        await CargarListasAsync(model);

        return View(model);
    }

    // Registrar detalle de venta
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DetalleVentaViewModel model)
    {
        var producto = await _productoRepository
            .GetByIdAsync(model.ProductoId);

        var venta = await _ventaRepository
            .GetByIdAsync(model.VentaId);

        var lote = await _loteRepository
            .GetByIdAsync(model.LoteProductoId);

        if (venta == null)
        {
            ModelState.AddModelError("VentaId",
                "La venta no existe.");
        }

        if (producto == null)
        {
            ModelState.AddModelError("ProductoId",
                "El producto no existe.");
        }

        if (lote == null || lote.ProductoId != model.ProductoId)
        {
            ModelState.AddModelError("LoteProductoId",
                "El lote no corresponde al producto.");
        }

        if (!ModelState.IsValid)
        {
            await CargarListasAsync(model);

            return View(model);
        }

        var detalle = new DetalleVenta
        {
            VentaId = model.VentaId,
            ProductoId = model.ProductoId,
            LoteProductoId = model.LoteProductoId,
            Cantidad = model.Cantidad,
            PrecioUnitario = producto!.PrecioVenta
        };

        detalle.CalcularSubtotal();

        var detallesAnteriores = await _detalleRepository
            .GetByVentaIdAsync(model.VentaId);

        venta!.Total = detallesAnteriores.Sum(d => d.Subtotal)
            + detalle.Subtotal;

        await _detalleRepository.AddAsync(detalle);

        await _detalleRepository.SaveChangesAsync();

        return RedirectToAction("Details", "Ventas",
            new { id = model.VentaId });
    }

    // Cargar las listas del formulario
    private async Task CargarListasAsync(DetalleVentaViewModel model)
    {
        var ventas = await _ventaRepository.GetAllAsync();
        var productos = await _productoRepository.GetAllAsync();
        var lotes = await _loteRepository.GetAllAsync();

        model.Ventas = ventas.Select(v => new SelectListItem
        {
            Value = v.Id.ToString(),
            Text = "Venta N° " + v.Id
        });

        model.Productos = productos.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.Nombre + " - Bs. " + p.PrecioVenta
        });

        model.Lotes = lotes.Select(l => new SelectListItem
        {
            Value = l.Id.ToString(),
            Text = "Lote " + l.Id + " - Producto " + l.ProductoId
        });
    }
}