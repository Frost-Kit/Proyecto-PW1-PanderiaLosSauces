using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Route("productos")]
public class ProductoController(
    IProductoRepository productoRepository,
    ICategoriaRepository categoriaRepository) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var productos = await productoRepository.GetTodosConCategoriasAsync();
        return View(productos);
    }

    [HttpGet("crear")]
    public async Task<IActionResult> Create()
    {
        var model = new ProductoViewModel
        {
            Categorias = await ObtenerCategoriasSelectListAsync()
        };

        return View(model);
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Categorias = await ObtenerCategoriasSelectListAsync();
            return View(model);
        }

        var nuevoProducto = new Producto
        {
            Nombre = model.Nombre,
            Descripcion = model.Descripcion,
            PrecioVenta = model.PrecioVenta,
            StockActual = model.StockActual,
            Estado = model.Estado,
            CategoriaId = model.CategoriaId
        };

        await productoRepository.AddAsync(nuevoProducto);
        await productoRepository.SaveChangesAsync();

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