using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PanaderiaLosSauces.Services.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador, Panadero")]
[Route("productos")]
public class ProductoController(
    IProductoService service,
    ILogger<ProductoController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string? buscar)
    {
        try
        {
            ViewData["CurrentFilter"] = buscar;
            return View(await service.ListarAsync(buscar));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al listar productos. Búsqueda: {Buscar}", buscar);
            TempData["MensajeError"] = ex.GetBaseException() is NpgsqlException or TimeoutException
                ? "El sistema no está disponible para mostrar los productos."
                : "No pudimos cargar la lista de productos. Intenta nuevamente más tarde.";
            return View(Array.Empty<ProductoViewModel>());
        }
    }

    [HttpGet("formulario")]
    public async Task<IActionResult> Formulario(int? id)
    {
        try
        {
            var vm = await service.ObtenerFormularioAsync(id);
            if (id is not null && vm.Id == 0) return NotFound();
            return PartialView("_ProductoForm", vm);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar formulario de producto {Id}", id);
            return StatusCode(500);
        }
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(ProductoViewModel vm)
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
    public async Task<IActionResult> Actualizar(ProductoViewModel vm)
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
    public async Task<IActionResult> Eliminar(int id, string? buscar)
    {
        try
        {
            var resultado = await service.EliminarAsync(id);
            TempData[resultado.Exito ? "MensajeExito" : "MensajeError"] = resultado.Mensaje;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al eliminar producto {Id}", id);
            TempData["MensajeError"] = "No se pudo eliminar el producto en este momento.";
        }
        return RedirectToAction(nameof(Index), new { buscar });
    }

    private async Task<IActionResult> FormularioInvalido(ProductoViewModel vm)
    {
        vm.Categorias = (await service.ObtenerFormularioAsync(vm.Id)).Categorias;
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return PartialView("_ProductoForm", vm);
    }

    private async Task<IActionResult> ErrorGuardar(Exception ex, ProductoViewModel vm)
    {
        logger.LogError(ex, "Error al guardar producto {Id}", vm.Id);
        ModelState.AddModelError(string.Empty, ex switch
        {
            DbUpdateConcurrencyException => "Otra persona modificó este producto. Vuelve a abrir el formulario.",
            DbUpdateException => "No se pudieron guardar los cambios. Revisa la información e inténtalo nuevamente.",
            _ => "No pudimos guardar los datos en este momento."
        });
        return await FormularioInvalido(vm);
    }
}
