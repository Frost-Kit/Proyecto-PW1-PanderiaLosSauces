using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador,Sistemas")]
[Route("compras")]
public class CompraController(
    ICompraRepository compraRepository,
    IProveedorRepository proveedorRepository,
    IInsumoRepository insumoRepository,
    IRepository<Personal> personalRepository,
    IRepository<DetalleCompra> detalleCompraRepository,
    ILogger<CompraController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string? buscar)
    {
        try
        {
            var compras = await compraRepository.BuscarConRelacionesAsync(buscar);
            ViewData["CurrentFilter"] = buscar;
            return View(compras.Select(MapearListado).ToList());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al listar compras. Búsqueda: {Buscar}", buscar);
            TempData["MensajeError"] = ex.GetBaseException() is NpgsqlException or TimeoutException
                ? "El sistema no está disponible en este momento para mostrar las compras."
                : "No pudimos cargar la lista de compras. Intenta nuevamente más tarde.";
            return View(Array.Empty<CompraListadoViewModel>());
        }
    }

    [HttpGet("detalles")]
    public async Task<IActionResult> Detalles(int id)
    {
        try
        {
            if (id <= 0) return NotFound();

            var compra = await compraRepository.GetByIdConDetallesAsync(id);
            if (compra is null || compra.Estado == Estados.Eliminado || compra.Estado == 0)
                return NotFound();

            return PartialView("_CompraDetalles", MapearDetalle(compra));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar detalles de compra {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("formulario")]
    public async Task<IActionResult> Formulario(int? id)
    {
        try
        {
            CompraViewModel model;
            if (id is null)
            {
                model = new CompraViewModel
                {
                    FechaCompra = DateTime.Today,
                    Estado = Estados.Activo,
                    Detalles = [new()]
                };
            }
            else
            {
                var compra = await compraRepository.GetByIdConDetallesAsync(id.Value);
                if (compra is null || compra.Estado == Estados.Eliminado || compra.Estado == 0)
                    return NotFound();

                model = MapearFormulario(compra);
            }

            await CargarSelectListsAsync(model);
            return PartialView("_CompraForm", model);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar formulario de compra {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(CompraViewModel model)
    {
        await ValidarCompraAsync(model);
        if (!ModelState.IsValid) return await FormularioInvalidoAsync(model);

        try
        {
            var compra = new Compra
            {
                ProveedorId = model.ProveedorId,
                PersonalId = model.PersonalId,
                UsuarioId = User.Identity?.Name,
                FechaCompra = DateTime.SpecifyKind(model.FechaCompra.Date, DateTimeKind.Utc),
                Estado = model.Estado,
                DetallesCompra = model.Detalles.Select(d => new DetalleCompra
                {
                    InsumoId = d.InsumoId,
                    Cantidad = d.Cantidad,
                    CostoUnitario = d.CostoUnitario
                }).ToList()
            };

            compra.Total = compra.CalcularTotal();

            await compraRepository.AddAsync(compra);
            await compraRepository.SaveChangesAsync();

            TempData["MensajeExito"] = $"La compra #{compra.Id} se registró correctamente.";
            return Ok();
        }
        catch (Exception ex)
        {
            return await ErrorGuardarAsync(ex, model);
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost("actualizar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Actualizar(CompraViewModel model)
    {
        if (model.Id <= 0) return BadRequest();

        await ValidarCompraAsync(model);
        if (!ModelState.IsValid) return await FormularioInvalidoAsync(model);

        try
        {
            var compraExistente = await compraRepository.GetByIdConDetallesAsync(model.Id);
            if (compraExistente is null || compraExistente.Estado == Estados.Eliminado || compraExistente.Estado == 0)
            {
                ModelState.AddModelError(string.Empty, "La compra ya no está disponible o fue eliminada.");
                return await FormularioInvalidoAsync(model);
            }

            compraExistente.ProveedorId = model.ProveedorId;
            compraExistente.PersonalId = model.PersonalId;
            compraExistente.FechaCompra = DateTime.SpecifyKind(model.FechaCompra.Date, DateTimeKind.Utc);
            compraExistente.Estado = model.Estado;
            compraExistente.UsuarioId ??= User.Identity?.Name;

            var existentesPorId = compraExistente.DetallesCompra.ToDictionary(d => d.Id);
            var idsMantenidos = new HashSet<int>();

            foreach (var item in model.Detalles)
            {
                if (item.Id > 0 && existentesPorId.TryGetValue(item.Id, out var detalleExistente))
                {
                    detalleExistente.InsumoId = item.InsumoId;
                    detalleExistente.Cantidad = item.Cantidad;
                    detalleExistente.CostoUnitario = item.CostoUnitario;
                    idsMantenidos.Add(item.Id);
                }
                else
                {
                    compraExistente.DetallesCompra.Add(new DetalleCompra
                    {
                        CompraId = compraExistente.Id,
                        InsumoId = item.InsumoId,
                        Cantidad = item.Cantidad,
                        CostoUnitario = item.CostoUnitario
                    });
                }
            }

            var detallesAEliminar = compraExistente.DetallesCompra
                .Where(d => d.Id > 0 && !idsMantenidos.Contains(d.Id))
                .ToList();

            foreach (var detalle in detallesAEliminar)
            {
                compraExistente.DetallesCompra.Remove(detalle);
                detalleCompraRepository.Remove(detalle);
            }

            compraExistente.Total = compraExistente.CalcularTotal();

            await compraRepository.SaveChangesAsync();

            TempData["MensajeExito"] = $"La compra #{compraExistente.Id} se actualizó correctamente.";
            return Ok();
        }
        catch (Exception ex)
        {
            return await ErrorGuardarAsync(ex, model);
        }
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost("eliminar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id, string? buscar)
    {
        try
        {
            var compra = id > 0 ? await compraRepository.GetByIdAsync(id) : null;
            if (compra is null || compra.Estado == Estados.Eliminado || compra.Estado == 0)
            {
                TempData["MensajeError"] = "Esta compra ya no está disponible o fue eliminada anteriormente.";
                return RedirectToAction(nameof(Index), new { buscar });
            }

            compra.Estado = Estados.Eliminado;
            await compraRepository.SaveChangesAsync();

            TempData["MensajeExito"] = $"La compra #{id} se eliminó correctamente.";
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al eliminar compra {Id}", id);
            TempData["MensajeError"] = "No se pudo eliminar la compra en este momento.";
        }

        return RedirectToAction(nameof(Index), new { buscar });
    }

    private async Task ValidarCompraAsync(CompraViewModel model)
    {
        model.Detalles ??= [];

        if (model.Detalles.Count == 0)
            ModelState.AddModelError(string.Empty, "Debes agregar al menos un insumo a la compra.");

        if (!Estados.Editables.Contains(model.Estado))
            ModelState.AddModelError(nameof(model.Estado), "Selecciona un estado válido.");

        if (model.ProveedorId > 0)
        {
            var proveedor = await proveedorRepository.GetByIdAsync(model.ProveedorId);
            if (proveedor is null || proveedor.Estado == Estados.Eliminado || proveedor.Estado == 0)
                ModelState.AddModelError(nameof(model.ProveedorId), "Selecciona un proveedor válido.");
        }

        if (model.PersonalId > 0)
        {
            var personal = await personalRepository.GetByIdAsync(model.PersonalId);
            if (personal is null)
                ModelState.AddModelError(nameof(model.PersonalId), "Selecciona un personal responsable válido.");
        }

        if (model.Detalles.Count > 0)
        {
            var insumosValidos = (await insumoRepository.GetAllAsync())
                .Where(i => i.Estado != Estados.Eliminado)
                .Select(i => i.Id)
                .ToHashSet();

            for (var i = 0; i < model.Detalles.Count; i++)
            {
                if (model.Detalles[i].InsumoId > 0 && !insumosValidos.Contains(model.Detalles[i].InsumoId))
                {
                    ModelState.AddModelError($"Detalles[{i}].InsumoId", "Selecciona un insumo válido.");
                }
            }
        }
    }

    private async Task<IActionResult> FormularioInvalidoAsync(CompraViewModel model)
    {
        if (model.Detalles is null || model.Detalles.Count == 0)
            model.Detalles = [new()];

        await CargarSelectListsAsync(model);
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return PartialView("_CompraForm", model);
    }

    private async Task<IActionResult> ErrorGuardarAsync(Exception ex, CompraViewModel model)
    {
        logger.LogError(ex, "Error al guardar compra {Id}", model.Id);
        ModelState.AddModelError(string.Empty, ex switch
        {
            DbUpdateConcurrencyException => "Otra persona modificó esta compra. Vuelve a abrir el formulario.",
            DbUpdateException => "No se pudieron guardar los cambios. Revisa la información e inténtalo nuevamente.",
            _ => "No pudimos guardar los datos en este momento."
        });
        return await FormularioInvalidoAsync(model);
    }

    private async Task CargarSelectListsAsync(CompraViewModel model)
    {
        var proveedores = await proveedorRepository.GetAllAsync();
        var personal = await personalRepository.GetAllAsync();
        var insumos = await insumoRepository.GetAllAsync();
        var insumosSeleccionados = model.Detalles.Select(d => d.InsumoId).ToHashSet();

        model.Proveedores =
        [
            .. proveedores
                .Where(p => p.Estado == Estados.Activo || p.Id == model.ProveedorId)
                .OrderBy(p => p.Nombre)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Estado == Estados.Activo ? p.Nombre : $"{p.Nombre} ({Estados.Texto(p.Estado)})"
                })
        ];

        model.PersonalLista =
        [
            .. personal
                .Where(p => p.EstaHabilitado() || p.Id == model.PersonalId)
                .OrderBy(p => p.ApellidoPat)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.FormatearIdentidad()
                })
        ];

        model.Insumos =
        [
            .. insumos
                .Where(i => i.Estado == Estados.Activo || insumosSeleccionados.Contains(i.Id))
                .OrderBy(i => i.Nombre)
                .Select(i => new SelectListItem
                {
                    Value = i.Id.ToString(),
                    Text = $"{i.Nombre} ({i.UnidadMedida})"
                })
        ];
    }

    private static CompraViewModel MapearFormulario(Compra compra) => new()
    {
        Id = compra.Id,
        ProveedorId = compra.ProveedorId,
        PersonalId = compra.PersonalId,
        FechaCompra = compra.FechaCompra.Date,
        Estado = compra.Estado,
        Detalles = compra.DetallesCompra.Count > 0
            ? compra.DetallesCompra.OrderBy(d => d.Id).Select(d => new DetalleCompraItemViewModel
            {
                Id = d.Id,
                InsumoId = d.InsumoId,
                Cantidad = d.Cantidad,
                CostoUnitario = d.CostoUnitario
            }).ToList()
            : [new()]
    };

    private static CompraListadoViewModel MapearListado(Compra c) => new()
    {
        Id = c.Id,
        FechaCompra = c.FechaCompra,
        ProveedorNombre = c.Proveedor?.Nombre ?? $"Proveedor #{c.ProveedorId}",
        PersonalNombre = c.Personal?.FormatearIdentidad() ?? $"Personal #{c.PersonalId}",
        Total = c.Total,
        Estado = c.Estado,
        CantidadInsumos = c.DetallesCompra.Count,
        ResumenInsumos = string.Join(", ", c.DetallesCompra
            .Select(d => d.Insumo?.Nombre)
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Distinct())
    };

    private static CompraDetalleViewModel MapearDetalle(Compra c) => new()
    {
        Id = c.Id,
        FechaCompra = c.FechaCompra,
        ProveedorNombre = c.Proveedor?.Nombre ?? $"Proveedor #{c.ProveedorId}",
        PersonalNombre = c.Personal?.FormatearIdentidad() ?? $"Personal #{c.PersonalId}",
        UsuarioId = c.UsuarioId,
        Estado = c.Estado,
        Total = c.Total,
        Detalles = c.DetallesCompra.OrderBy(d => d.Id).Select(d => new DetalleCompraResumenViewModel
        {
            Id = d.Id,
            InsumoNombre = d.Insumo?.Nombre ?? $"Insumo #{d.InsumoId}",
            UnidadMedida = d.Insumo?.UnidadMedida ?? string.Empty,
            Cantidad = d.Cantidad,
            CostoUnitario = d.CostoUnitario,
            Subtotal = d.CalcularSubtotal()
        }).ToList()
    };
}
