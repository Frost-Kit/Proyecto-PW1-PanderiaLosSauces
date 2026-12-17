using Microsoft.AspNetCore.Mvc;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

public class ProveedoresController : Controller
{
    private readonly IProveedorRepository _proveedorRepo;

    public ProveedoresController(IProveedorRepository proveedorRepo)
    {
        _proveedorRepo = proveedorRepo;
    }

    // GET: /Proveedores
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var proveedores = await _proveedorRepo.GetActivosAsync();
        return View(proveedores);
    }

    // GET: /Proveedores/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new ProveedorCreateViewModel());
    }

    // POST: /Proveedores/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProveedorCreateViewModel vm)
    {
        if (!ModelState.IsValid)
            return View(vm);

        // Mapeo manual seguro (evita Over-posting sobre Id y Estado)
        var nuevoProveedor = new Proveedor
        {
            Nombre = vm.Nombre.Trim(),
            Direccion = vm.Direccion.Trim(),
            NombreContacto = vm.NombreContacto.Trim(),
            TelefonoContacto = vm.TelefonoContacto.Trim(),
            Estado = 1
        };

        await _proveedorRepo.AddAsync(nuevoProveedor);
        await _proveedorRepo.SaveChangesAsync();

        TempData["Success"] = $"Proveedor \"{nuevoProveedor.Nombre}\" registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}