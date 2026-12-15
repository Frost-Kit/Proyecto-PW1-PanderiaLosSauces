using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

public class VentasController : Controller
{
    private readonly IVentaRepository _ventaRepository;
    private readonly IRepository<Cliente> _clienteRepository;
    private readonly IRepository<Personal> _personalRepository;

    // Inyección de dependencias
    public VentasController(
        IVentaRepository ventaRepository,
        IRepository<Cliente> clienteRepository,
        IRepository<Personal> personalRepository)
    {
        _ventaRepository = ventaRepository;
        _clienteRepository = clienteRepository;
        _personalRepository = personalRepository;
    }

    // GET: Mostrar todas las ventas
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var ventas = await _ventaRepository
            .GetAllConRelacionesAsync();

        return View(ventas);
    }

    // GET: Mostrar formulario
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new VentaViewModel();

        await CargarListasAsync(model);

        return View(model);
    }

    // POST: Registrar una venta
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        VentaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CargarListasAsync(model);
            return View(model);
        }

        var cliente = await _clienteRepository
            .GetByIdAsync(model.ClienteId);

        var personal = await _personalRepository
            .GetByIdAsync(model.PersonalId);

        if (cliente == null)
        {
            ModelState.AddModelError(
                "ClienteId", "El cliente no existe.");
        }

        if (personal == null)
        {
            ModelState.AddModelError(
                "PersonalId", "El empleado no existe.");
        }

        if (!ModelState.IsValid)
        {
            await CargarListasAsync(model);
            return View(model);
        }

        var venta = new Venta
        {
            FechaVenta = DateTime.UtcNow,
            ClienteId = model.ClienteId,
            PersonalId = model.PersonalId,
            Estado = model.Estado,
            Total = 0
        };

        await _ventaRepository.AddAsync(venta);
        await _ventaRepository.SaveChangesAsync();

        TempData["Mensaje"] =
            "La venta se registró correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // GET: Mostrar los detalles de una venta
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

    // Cargar listas desplegables
    private async Task CargarListasAsync(
        VentaViewModel model)
    {
        var clientes = await _clienteRepository.GetAllAsync();

        var personales = await _personalRepository.GetAllAsync();

        model.Clientes = clientes.Select(c => new SelectListItem
        {
            Value = c.Id.ToString(),
            Text = c.Nombre + " " + c.ApellidoPat
        });

        model.Personales = personales.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.Nombre + " " + p.ApellidoPat
        });
    }
}