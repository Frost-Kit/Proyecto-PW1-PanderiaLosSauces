using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador,Sistemas")]
[Route("proveedores")]
public class ProveedoresController(
    IProveedorRepository proveedorRepo,
    ILogger<ProveedoresController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string? buscar)
    {
        try
        {
            var proveedores = await proveedorRepo.ListarAsync(buscar);
            ViewData["CurrentFilter"] = buscar;
            return View(proveedores.Select(Mapear).ToList());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al listar proveedores. Búsqueda: {Buscar}", buscar);
            TempData["MensajeError"] = ex.GetBaseException() is NpgsqlException or TimeoutException
                ? "El sistema no está disponible en este momento para mostrar los proveedores."
                : "No pudimos cargar la lista de proveedores. Intenta nuevamente más tarde.";
            return View(Array.Empty<ProveedorViewModel>());
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("formulario")]
    public async Task<IActionResult> Formulario(int? id)
    {
        try
        {
            if (id is null)
                return PartialView("_ProveedorForm", new ProveedorViewModel { Estado = Estados.Activo });

            var proveedor = await proveedorRepo.GetByIdAsync(id.Value);
            if (proveedor is null || proveedor.Estado == Estados.Eliminado || proveedor.Estado == 0)
                return NotFound();

            return PartialView("_ProveedorForm", Mapear(proveedor));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar formulario de proveedor {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(ProveedorViewModel vm)
    {
        await ValidarProveedorAsync(vm);
        if (!ModelState.IsValid) return FormularioInvalido(vm);

        try
        {
            var nuevoProveedor = new Proveedor
            {
                Nombre = vm.Nombre.Trim(),
                Direccion = vm.Direccion.Trim(),
                NombreContacto = vm.NombreContacto.Trim(),
                TelefonoContacto = vm.TelefonoContacto.Trim(),
                Estado = vm.Estado
            };

            await proveedorRepo.AddAsync(nuevoProveedor);
            await proveedorRepo.SaveChangesAsync();

            TempData["MensajeExito"] = $"El proveedor \"{nuevoProveedor.Nombre}\" se registró correctamente.";
            return Ok();
        }
        catch (Exception ex)
        {
            return ErrorGuardar(ex, vm);
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost("actualizar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Actualizar(ProveedorViewModel vm)
    {
        if (vm.Id <= 0) return BadRequest();

        await ValidarProveedorAsync(vm, vm.Id);
        if (!ModelState.IsValid) return FormularioInvalido(vm);

        try
        {
            var proveedor = await proveedorRepo.GetByIdAsync(vm.Id);
            if (proveedor is null || proveedor.Estado == Estados.Eliminado || proveedor.Estado == 0)
            {
                ModelState.AddModelError(string.Empty, "El proveedor ya no está disponible o fue eliminado.");
                return FormularioInvalido(vm);
            }

            proveedor.Nombre = vm.Nombre.Trim();
            proveedor.Direccion = vm.Direccion.Trim();
            proveedor.NombreContacto = vm.NombreContacto.Trim();
            proveedor.TelefonoContacto = vm.TelefonoContacto.Trim();
            proveedor.Estado = vm.Estado;

            await proveedorRepo.SaveChangesAsync();

            TempData["MensajeExito"] = $"Los datos del proveedor \"{proveedor.Nombre}\" se actualizaron correctamente.";
            return Ok();
        }
        catch (Exception ex)
        {
            return ErrorGuardar(ex, vm);
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost("eliminar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, string? buscar)
    {
        try
        {
            var proveedor = id > 0 ? await proveedorRepo.GetByIdAsync(id) : null;
            if (proveedor is null || proveedor.Estado == Estados.Eliminado || proveedor.Estado == 0)
            {
                TempData["MensajeError"] = "Este proveedor ya no está disponible o fue eliminado anteriormente.";
                return RedirectToAction(nameof(Index), new { buscar });
            }

            proveedor.Estado = Estados.Eliminado;
            await proveedorRepo.SaveChangesAsync();

            TempData["MensajeExito"] = $"El proveedor \"{proveedor.Nombre}\" se eliminó correctamente.";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al eliminar proveedor {Id}", id);
            TempData["MensajeError"] = "No se pudo eliminar el proveedor en este momento.";
        }

        return RedirectToAction(nameof(Index), new { buscar });
    }

    private async Task ValidarProveedorAsync(ProveedorViewModel vm, int? excluirId = null)
    {
        if (!Estados.Editables.Contains(vm.Estado))
            ModelState.AddModelError(nameof(vm.Estado), "Selecciona un estado válido.");

        if (!string.IsNullOrWhiteSpace(vm.Nombre) &&
            await proveedorRepo.ExisteNombreAsync(vm.Nombre, excluirId))
        {
            ModelState.AddModelError(nameof(vm.Nombre), "Ya existe un proveedor registrado con ese nombre.");
        }
    }

    private IActionResult FormularioInvalido(ProveedorViewModel vm)
    {
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return PartialView("_ProveedorForm", vm);
    }

    private IActionResult ErrorGuardar(Exception ex, ProveedorViewModel vm)
    {
        logger.LogError(ex, "Error al guardar proveedor {Id}", vm.Id);
        ModelState.AddModelError(string.Empty, ex switch
        {
            DbUpdateConcurrencyException => "Otra persona modificó este proveedor. Vuelve a abrir el formulario.",
            DbUpdateException => "No se pudieron guardar los cambios. Revisa la información e inténtalo nuevamente.",
            _ => "No pudimos guardar los datos en este momento."
        });
        return FormularioInvalido(vm);
    }

    private static ProveedorViewModel Mapear(Proveedor p) => new()
    {
        Id = p.Id,
        Nombre = p.Nombre,
        Direccion = p.Direccion,
        NombreContacto = p.NombreContacto,
        TelefonoContacto = p.TelefonoContacto,
        Estado = p.Estado
    };
}
