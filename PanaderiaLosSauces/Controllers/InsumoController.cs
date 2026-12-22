using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PanaderiaLosSauces.Services.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador, Panadero")]
[Route("insumos")]
public class InsumoController(
    IInsumoService service,
    ILogger<InsumoController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string? buscar)
    {
        try { return View(await service.ListarAsync(buscar)); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al listar insumos");
            TempData["MensajeError"] = ex.GetBaseException() is NpgsqlException or TimeoutException
                ? "El sistema no está disponible para mostrar los insumos."
                : "No pudimos cargar la lista de insumos. Intenta nuevamente más tarde.";
            return View(Array.Empty<InsumoViewModel>());
        }
    }

    [HttpGet("formulario")]
    public async Task<IActionResult> Formulario(int? id)
    {
        try
        {
            var vm = await service.ObtenerFormularioAsync(id);
            if (id is not null && vm.Id == 0) return NotFound();
            return PartialView("_InsumoForm", vm);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar formulario de insumo {Id}", id);
            return StatusCode(500);
        }
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(InsumoViewModel vm)
    {
        if (!ModelState.IsValid) return await FormularioInvalido(vm);
        try
        {
            var resultado = await service.CrearAsync(vm);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return await FormularioInvalido(vm);
            }
            TempData["MensajeExito"] = resultado.Mensaje;
            return Ok();
        }
        catch (Exception ex) { return await ErrorGuardar(ex, vm); }
    }

    [HttpPost("actualizar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Actualizar(InsumoViewModel vm)
    {
        if (!ModelState.IsValid) return await FormularioInvalido(vm);
        try
        {
            var resultado = await service.ActualizarAsync(vm);
            if (!resultado.Exito)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return await FormularioInvalido(vm);
            }
            TempData["MensajeExito"] = resultado.Mensaje;
            return Ok();
        }
        catch (Exception ex) { return await ErrorGuardar(ex, vm); }
    }

    [HttpPost("eliminar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            var resultado = await service.EliminarAsync(id);
            TempData[resultado.Exito ? "MensajeExito" : "MensajeError"] = resultado.Mensaje;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al eliminar insumo {Id}", id);
            TempData["MensajeError"] = "No se pudo eliminar el insumo en este momento.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> FormularioInvalido(InsumoViewModel vm)
    {
        vm.Categorias = (await service.ObtenerFormularioAsync(vm.Id)).Categorias;
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return PartialView("_InsumoForm", vm);
    }

    private async Task<IActionResult> ErrorGuardar(Exception ex, InsumoViewModel vm)
    {
        logger.LogError(ex, "Error al guardar insumo {Id}", vm.Id);
        ModelState.AddModelError(string.Empty, ex switch
        {
            DbUpdateConcurrencyException => "Otra persona modificó este insumo. Vuelve a abrir el formulario.",
            DbUpdateException => "No se pudieron guardar los cambios. Revisa la información e inténtalo nuevamente.",
            _ => "No pudimos guardar los datos en este momento."
        });
        return await FormularioInvalido(vm);
    }
}
