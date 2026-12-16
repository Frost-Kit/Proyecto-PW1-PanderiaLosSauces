using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;

namespace PanaderiaLosSauces.Controllers;

[Route("recetas")]
public class RecetaController(
    IRecetaRepository recetaRepository,
    IProductoRepository productoRepository,
    ILogger<RecetaController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var recetas = await recetaRepository.GetAllAsync();
        var productos = await productoRepository.GetAllAsync();
        ViewBag.NombresProducto = productos.ToDictionary(producto => producto.Id, producto => producto.Nombre);
        return View(recetas);
    }

    [HttpGet("crear")]
    public async Task<IActionResult> Create()
    {
        await CargarProductos();
        return View(new Receta());
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Receta receta)
    {
        await ValidarProducto(receta.ProductoId);
        if (!ModelState.IsValid)
        {
            await CargarProductos(receta.ProductoId);
            return View(receta);
        }

        await recetaRepository.AddAsync(receta);
        await recetaRepository.SaveChangesAsync();
        TempData["MensajeExito"] = "La receta se registró correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("editar/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var receta = await recetaRepository.GetByIdAsync(id);
        if (receta is null) return NotFound();

        await CargarProductos(receta.ProductoId);
        return View(receta);
    }

    [HttpPost("editar/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Receta receta)
    {
        if (id != receta.Id) return BadRequest();

        await ValidarProducto(receta.ProductoId);
        if (!ModelState.IsValid)
        {
            await CargarProductos(receta.ProductoId);
            return View(receta);
        }

        var recetaExistente = await recetaRepository.GetByIdAsync(id);
        if (recetaExistente is null) return NotFound();

        recetaExistente.ProductoId = receta.ProductoId;
        recetaExistente.Indicaciones = receta.Indicaciones;
        recetaExistente.Estado = receta.Estado;
        await recetaRepository.SaveChangesAsync();
        TempData["MensajeExito"] = "La receta se actualizó correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("eliminar/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var receta = await recetaRepository.GetByIdAsync(id);
        if (receta is null) return NotFound();

        try
        {
            recetaRepository.Remove(receta);
            await recetaRepository.SaveChangesAsync();
            TempData["MensajeExito"] = "La receta se eliminó correctamente.";
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "No se pudo eliminar la receta {RecetaId}", id);
            TempData["MensajeError"] = "No se pudo eliminar la receta porque tiene detalles relacionados.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task ValidarProducto(int productoId)
    {
        var productos = await productoRepository.GetAllAsync();
        if (!productos.Any(producto => producto.Id == productoId))
            ModelState.AddModelError(nameof(Receta.ProductoId), "Selecciona un producto válido.");
    }

    private async Task CargarProductos(int? seleccionado = null)
    {
        var productos = await productoRepository.GetAllAsync();
        ViewBag.Productos = new SelectList(productos, nameof(Producto.Id), nameof(Producto.Nombre), seleccionado);
    }
}
