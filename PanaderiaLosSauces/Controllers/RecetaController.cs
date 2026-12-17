using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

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
        var nombresProducto = productos.ToDictionary(producto => producto.Id, producto => producto.Nombre);
        return View(recetas.Select(receta => MapearListado(receta, nombresProducto)).ToList());
    }

    [HttpGet("crear")]
    public async Task<IActionResult> Create()
    {
        var vm = new RecetaViewModel();
        await CargarProductos(vm);
        return View(vm);
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecetaViewModel vm)
    {
        await ValidarProducto(vm.ProductoId);
        if (!ModelState.IsValid)
        {
            await CargarProductos(vm);
            return View(vm);
        }

        var receta = MapearEntidad(vm);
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

        var vm = MapearFormulario(receta);
        await CargarProductos(vm);
        return View(vm);
    }

    [HttpPost("editar/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecetaViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        await ValidarProducto(vm.ProductoId);
        if (!ModelState.IsValid)
        {
            await CargarProductos(vm);
            return View(vm);
        }

        var recetaExistente = await recetaRepository.GetByIdAsync(id);
        if (recetaExistente is null) return NotFound();

        recetaExistente.ProductoId = vm.ProductoId;
        recetaExistente.Indicaciones = vm.Indicaciones.Trim();
        recetaExistente.Estado = vm.Estado;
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
            ModelState.AddModelError(nameof(RecetaViewModel.ProductoId), "Selecciona un producto válido.");
    }

    private async Task CargarProductos(RecetaViewModel vm)
    {
        var productos = await productoRepository.GetAllAsync();
        vm.Productos = new SelectList(productos, nameof(Producto.Id), nameof(Producto.Nombre), vm.ProductoId);
    }

    private static RecetaViewModel MapearFormulario(Receta receta) => new()
    {
        Id = receta.Id,
        ProductoId = receta.ProductoId,
        Indicaciones = receta.Indicaciones,
        Estado = receta.Estado
    };

    private static RecetaViewModel MapearListado(
        Receta receta,
        IReadOnlyDictionary<int, string> nombresProducto) => new()
    {
        Id = receta.Id,
        ProductoId = receta.ProductoId,
        NombreProducto = nombresProducto.TryGetValue(receta.ProductoId, out var nombre)
            ? nombre
            : $"Producto #{receta.ProductoId}",
        Indicaciones = receta.Indicaciones,
        Estado = receta.Estado
    };

    private static Receta MapearEntidad(RecetaViewModel vm) => new()
    {
        ProductoId = vm.ProductoId,
        Indicaciones = vm.Indicaciones.Trim(),
        Estado = vm.Estado
    };
}
