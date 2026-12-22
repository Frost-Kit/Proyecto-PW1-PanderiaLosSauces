using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador, Panadero")]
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

    [HttpGet("formulario")]
    public async Task<IActionResult> Formulario(int? id)
    {
        try
        {
            var vm = new RecetaViewModel();
            if (id is not null)
            {
                var receta = await recetaRepository.GetByIdAsync(id.Value);
                if (receta is null) return NotFound();
                vm = MapearFormulario(receta);
            }

            await CargarProductos(vm);
            return PartialView("_RecetaForm", vm);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar formulario de receta {RecetaId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecetaViewModel vm)
    {
        await ValidarProducto(vm.ProductoId);
        if (!ModelState.IsValid) return await FormularioInvalido(vm);

        try
        {
            var receta = MapearEntidad(vm);
            await recetaRepository.AddAsync(receta);
            await recetaRepository.SaveChangesAsync();
            TempData["MensajeExito"] = "La receta se registró correctamente.";
            return Ok();
        }
        catch (Exception ex)
        {
            return await ErrorGuardar(ex, vm);
        }
    }

    [HttpPost("editar/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecetaViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        await ValidarProducto(vm.ProductoId);
        if (!ModelState.IsValid) return await FormularioInvalido(vm);

        try
        {
            var recetaExistente = await recetaRepository.GetByIdAsync(id);
            if (recetaExistente is null) return NotFound();

            recetaExistente.ProductoId = vm.ProductoId;
            recetaExistente.Indicaciones = vm.Indicaciones.Trim();
            recetaExistente.Estado = vm.Estado;
            await recetaRepository.SaveChangesAsync();
            TempData["MensajeExito"] = "La receta se actualizó correctamente.";
            return Ok();
        }
        catch (Exception ex)
        {
            return await ErrorGuardar(ex, vm);
        }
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

    private async Task<IActionResult> FormularioInvalido(RecetaViewModel vm)
    {
        await CargarProductos(vm);
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return PartialView("_RecetaForm", vm);
    }

    private async Task<IActionResult> ErrorGuardar(Exception ex, RecetaViewModel vm)
    {
        logger.LogError(ex, "Error al guardar receta {RecetaId}", vm.Id);
        ModelState.AddModelError(string.Empty, ex switch
        {
            DbUpdateConcurrencyException => "Otra persona modificó esta receta. Vuelve a abrir el formulario.",
            DbUpdateException => "No se pudieron guardar los cambios. Revisa la información e inténtalo nuevamente.",
            _ => "No pudimos guardar la receta en este momento."
        });
        return await FormularioInvalido(vm);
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
