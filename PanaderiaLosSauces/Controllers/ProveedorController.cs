using Microsoft.AspNetCore.Mvc;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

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
        return View();
    }

    // POST: /Proveedores/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Proveedor proveedor)
    {
        if (!ModelState.IsValid)
            return View(proveedor);

        await _proveedorRepo.AddAsync(proveedor);
        await _proveedorRepo.SaveChangesAsync();

        TempData["Success"] = $"Proveedor \"{proveedor.Nombre}\" registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }
}