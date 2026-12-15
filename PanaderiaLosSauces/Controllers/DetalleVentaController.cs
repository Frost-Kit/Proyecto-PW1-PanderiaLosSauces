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

    // Inyección de dependencias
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

    // Redirigir al registro principal de ventas
    [HttpGet]
    public IActionResult Index()
    {
        return RedirectToAction("Index", "Ventas");
    }

    // GET: Mostrar formulario de detalle
    [HttpGet]
    public async Task<IActionResult> Create(int? ventaId)
    {
        if (!ventaId.HasValue || ventaId.Value <= 0)
        {
            return RedirectToAction("Index", "Ventas");
        }

        var venta = await _ventaRepository
            .GetByIdAsync(ventaId.Value);

        if (venta == null)
        {
            return NotFound();
        }

        var model = new DetalleVentaViewModel
        {
            VentaId = ventaId.Value
        };

        await CargarListasAsync(model);

        return View(model);
    }

    // POST: Registrar detalle de venta
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        DetalleVentaViewModel model)
    {
        var venta = await _ventaRepository
            .GetByIdAsync(model.VentaId);

        if (venta == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await CargarListasAsync(model);
            return View(model);
        }

        var producto = await _productoRepository
            .GetByIdAsync(model.ProductoId);

        var lote = await _loteRepository
            .GetByIdAsync(model.LoteProductoId);

        if (producto == null)
        {
            ModelState.AddModelError(
                "ProductoId", "El producto no existe.");
        }

        if (lote == null ||
            lote.ProductoId != model.ProductoId)
        {
            ModelState.AddModelError(
                "LoteProductoId",
                "El lote no corresponde al producto seleccionado.");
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

        // Calcular subtotal
        detalle.CalcularSubtotal();

        // Obtener los detalles anteriores
        var detallesAnteriores = await _detalleRepository
            .GetByVentaIdAsync(model.VentaId);

        // Actualizar el total de la venta
        venta.Total = detallesAnteriores.Sum(d => d.Subtotal)
                      + detalle.Subtotal;

        await _detalleRepository.AddAsync(detalle);

        await _detalleRepository.SaveChangesAsync();

        TempData["Mensaje"] =
            "El producto se agregó correctamente a la venta.";

        return RedirectToAction(
            "Details",
            "Ventas",
            new { id = model.VentaId });
    }

    // Cargar listas desplegables
    private async Task CargarListasAsync(
        DetalleVentaViewModel model)
    {
        var productos = await _productoRepository.GetAllAsync();

        var lotes = await _loteRepository.GetAllAsync();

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