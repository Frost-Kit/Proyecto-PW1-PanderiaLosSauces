using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PanaderiaLosSauces.Services.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador, Panadero")]
[Route("categorias")]
public class CategoriaController(
    ICategoriaService service,
    ILogger<CategoriaController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string? buscar)
    {
        try
        {
            var categorias = await service.ListarAsync(buscar);
            ViewData["CurrentFilter"] = buscar;
            return View(categorias);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al listar categorías. Búsqueda: {Buscar}", buscar);
            TempData["MensajeError"] = ex.GetBaseException() is NpgsqlException or TimeoutException
                ? "El sistema no está disponible en este momento para mostrar las categorías."
                : "No pudimos cargar la lista de categorías. Intenta nuevamente más tarde.";
            return View(Array.Empty<CategoriaViewModel>());
        }
    }

    [HttpGet("formulario")]
    public async Task<IActionResult> Formulario(int? id)
    {
        try
        {
            if (id is null)
                return PartialView("_CategoriaForm", new CategoriaViewModel { Estado = 1 });

            var vm = await service.ObtenerAsync(id.Value);
            return vm is null ? NotFound() : PartialView("_CategoriaForm", vm);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar formulario de categoría {Id}", id);
            return StatusCode(500);
        }
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CategoriaViewModel vm)
    {
        if (!ModelState.IsValid) return FormularioInvalido(vm);
        try
        {
            var resultado = await service.CrearAsync(vm);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return FormularioInvalido(vm);
            }

            TempData["MensajeExito"] = resultado.Mensaje;
            return Ok();
        }
        catch (Exception ex) { return ErrorGuardar(ex, vm); }
    }

    [HttpPost("actualizar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Actualizar(CategoriaViewModel vm)
    {
        if (!ModelState.IsValid) return FormularioInvalido(vm);
        try
        {
            var resultado = await service.ActualizarAsync(vm);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return FormularioInvalido(vm);
            }

            TempData["MensajeExito"] = resultado.Mensaje;
            return Ok();
        }
        catch (Exception ex) { return ErrorGuardar(ex, vm); }
    }

    [HttpPost("eliminar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, string? buscar)
    {
        try
        {
            var resultado = await service.EliminarAsync(id);
            TempData[resultado.Exito ? "MensajeExito" : "MensajeError"] = resultado.Mensaje;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al eliminar categoría {Id}", id);
            TempData["MensajeError"] = "No se pudo eliminar la categoría en este momento.";
        }
        return RedirectToAction(nameof(Index), new { buscar });
    }

    private IActionResult FormularioInvalido(CategoriaViewModel vm)
    {
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return PartialView("_CategoriaForm", vm);
    }

    private IActionResult ErrorGuardar(Exception ex, CategoriaViewModel vm)
    {
        logger.LogError(ex, "Error al guardar categoría {Id}", vm.Id);
        ModelState.AddModelError(string.Empty, ex switch
        {
            DbUpdateConcurrencyException => "Otra persona modificó esta categoría. Vuelve a abrir el formulario.",
            DbUpdateException => "No se pudieron guardar los cambios. Revisa la información e inténtalo nuevamente.",
            _ => "No pudimos guardar los datos en este momento."
        });
        return FormularioInvalido(vm);
    }
}
