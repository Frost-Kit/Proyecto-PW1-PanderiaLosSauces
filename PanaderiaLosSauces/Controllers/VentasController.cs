using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador, Cajero")]
public class VentasController : Controller
{
    private readonly IVentaRepository _ventaRepository;
    private readonly IRepository<Cliente> _clienteRepository;
    private readonly IRepository<Personal> _personalRepository;
    private readonly IRepository<Producto> _productoRepository;

    public VentasController(
        IVentaRepository ventaRepository,
        IRepository<Cliente> clienteRepository,
        IRepository<Personal> personalRepository,
        IRepository<Producto> productoRepository)
    {
        _ventaRepository = ventaRepository;
        _clienteRepository = clienteRepository;
        _personalRepository = personalRepository;
        _productoRepository = productoRepository;
    }

    // Mostrar todas las ventas.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var ventas = await _ventaRepository
            .GetAllConRelacionesAsync();

        return View(ventas);
    }

    // Mostrar el formulario.
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new VentaViewModel();

        await CargarListasAsync(model);

        return View(model);
    }

    // Registrar una venta completa.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        VentaViewModel model)
    {
        // Validar que existan detalles.
        if (model.Detalles == null ||
            !model.Detalles.Any())
        {
            ModelState.AddModelError(
                string.Empty,
                "Agregue al menos un producto.");

            await CargarListasAsync(model);

            return View(model);
        }

        if (ModelState.IsValid)
        {
            var cliente = await _clienteRepository
                .GetByIdAsync(model.ClienteId);

            var personal = await _personalRepository
                .GetByIdAsync(model.PersonalId);

            if (cliente == null)
            {
                ModelState.AddModelError(
                    "ClienteId",
                    "El cliente no existe.");
            }

            if (personal == null)
            {
                ModelState.AddModelError(
                    "PersonalId",
                    "El empleado no existe.");
            }
        }

        if (!ModelState.IsValid)
        {
            await CargarListasAsync(model);

            return View(model);
        }

        // Crear la venta.
        var venta = new Venta
        {
            ClienteId = model.ClienteId,
            PersonalId = model.PersonalId,
            FechaVenta = DateTime.UtcNow,
            Estado = 1
        };

        // Agregar los productos.
        foreach (var item in model.Detalles)
        {
            var detalle = new DetalleVenta
            {
                ProductoId = item.ProductoId,
                Cantidad = item.Cantidad
            };

            venta.DetallesVenta.Add(detalle);
        }

        // Guardar la venta.
        var resultado = await _ventaRepository
            .RegistrarVentaAsync(venta);

        if (resultado.Error != null)
        {
            ModelState.AddModelError(
                string.Empty,
                resultado.Error);

            await CargarListasAsync(model);

            return View(model);
        }

        TempData["Mensaje"] =
            "La venta se registró correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // Consultar una venta registrada.
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var venta = await _ventaRepository
            .GetByIdConDetallesAsync(id);

        if (venta == null)
        {
            return NotFound();
        }

        return View(venta);
    }

    // Cargar las listas del formulario.
    private async Task CargarListasAsync(
        VentaViewModel model)
    {
        var clientes = await _clienteRepository
            .GetAllAsync();

        var personales = await _personalRepository
            .GetAllAsync();

        var productos = (await _productoRepository
            .GetAllAsync())
            .Where(p => p.Estado == Estados.Activo)
            .ToList();

        // Lista de clientes.
        model.Clientes = clientes.Select(c =>
            new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Nombre + " " + c.ApellidoPat
            });

        // Lista de empleados.
        model.Personales = personales.Select(p =>
            new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Nombre + " " + p.ApellidoPat
            });

        // Lista de productos.
        model.Productos = productos.Select(p =>
            new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.Nombre
            });

        // Precios de los productos.
        model.Precios = productos.ToDictionary(
            p => p.Id,
            p => p.PrecioVenta);

        // Stock de los productos.
        model.Stocks = productos.ToDictionary(
            p => p.Id,
            p => p.StockActual);

        model.Detalles ??= new List<LineaVentaViewModel>();

        if (!model.Detalles.Any())
        {
            model.Detalles.Add(
                new LineaVentaViewModel());
        }
    }
}