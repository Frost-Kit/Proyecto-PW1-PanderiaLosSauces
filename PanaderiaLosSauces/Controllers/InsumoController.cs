using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Route("insumos")]
public class InsumoController(
    IInsumoRepository insumoRepository,
    ICategoriaRepository categoriaRepository) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var insumos = await insumoRepository.GetTodosConCategoriasAsync();
        return View(insumos);
    }

    [HttpGet("crear")]
    public async Task<IActionResult> Create()
    {
        return View(new InsumoViewModel
        {
            Categorias = await ObtenerCategoriasSelectListAsync()
        });
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InsumoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var nuevoInsumo = new Insumo
        {
            Nombre = model.Nombre,
            UnidadMedida = model.UnidadMedida,
            StockActual =  model.StockActual,
            Estado = model.Estado,
            CategoriaId =  model.CategoriaId
        };

        await insumoRepository.AddAsync(nuevoInsumo);
        await insumoRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    
    private async Task<IEnumerable<SelectListItem>> ObtenerCategoriasSelectListAsync()
    {
        var categorias = await categoriaRepository.GetAllAsync();

        return
        [
            .. categorias
                .Where(c => c.Estado == 1)
                .OrderBy(c => c.Nombre)
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Nombre
                })
        ];
    }
}
