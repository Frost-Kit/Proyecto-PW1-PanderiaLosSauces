using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Route("categorias")]
public class CategoriaController(ICategoriaRepository repository) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var categorias = await repository.GetAllAsync();
        return View(categorias);
    }

    [HttpGet("crear")]
    public IActionResult Create()
    {
        return View(new CategoriaViewModel());
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoriaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var nuevoCategoria = new Categoria
        {
            Nombre = model.Nombre,
            Descripcion = model.Descripcion,
            Estado = model.Estado
        };

        await repository.AddAsync(nuevoCategoria);
        await repository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    
}