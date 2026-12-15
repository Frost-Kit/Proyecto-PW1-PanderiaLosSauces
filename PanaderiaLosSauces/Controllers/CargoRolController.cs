using Microsoft.AspNetCore.Mvc;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Route("cargos")]
public class CargoRolController(ICargoRolRepository cargoRolRepository) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var cargos = await cargoRolRepository.GetTodosConPersonalAsync();
        return View(cargos);
    }

    [HttpGet("crear")]
    public IActionResult Create()
    {
        return View(new CargoRolViewModel());
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CargoRolViewModel model)
    {
        var nombre = model.Nombre.Trim();
        if (await cargoRolRepository.ExisteNombreAsync(nombre))
        {
            ModelState.AddModelError(nameof(model.Nombre), "Ya existe un cargo con ese nombre.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var nuevoCargo = new CargoRol
        {
            Nombre = nombre,
            Descripcion = (model.Descripcion ?? string.Empty).Trim(),
            Estado = model.Estado
        };

        await cargoRolRepository.AddAsync(nuevoCargo);
        await cargoRolRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
