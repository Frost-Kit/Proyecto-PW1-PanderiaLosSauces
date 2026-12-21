using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Route("lotes")]
public class LoteController(
    ILoteRepository loteRepository,
    ILogger<LoteController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var lotes = await loteRepository.GetAllAsync();
        return View(lotes.Select(MapearListado).ToList());
    }

    [HttpGet("formulario")]
    public async Task<IActionResult> Formulario(int? id)
    {
        try
        {
            if (id is null)
                return PartialView("_LoteForm", new LoteViewModel());

            var lote = await loteRepository.GetByIdAsync(id.Value);
            return lote is null ? NotFound() : PartialView("_LoteForm", MapearFormulario(lote));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al cargar formulario de lote {LoteId}", id);
            return StatusCode(StatusCodes.Status500InternalServerError);
        }
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LoteViewModel vm)
    {
        ValidarLote(vm);
        await ValidarCodigoLoteAsync(vm);
        if (!ModelState.IsValid) return FormularioInvalido(vm);

        try
        {
            var lote = MapearEntidad(vm);
            await loteRepository.AddAsync(lote);
            await loteRepository.SaveChangesAsync();
            TempData["MensajeExito"] = $"El lote {lote.CodigoLote} se registró correctamente.";
            return Ok();
        }
        catch (Exception ex)
        {
            return ErrorGuardar(ex, vm);
        }
    }

    [HttpPost("editar/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LoteViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        ValidarLote(vm);
        await ValidarCodigoLoteAsync(vm, id);
        if (!ModelState.IsValid) return FormularioInvalido(vm);

        try
        {
            var loteExistente = await loteRepository.GetByIdAsync(id);
            if (loteExistente is null) return NotFound();

            loteExistente.CodigoLote = vm.CodigoLote.Trim();
            loteExistente.TipoLote = vm.TipoLote;
            loteExistente.FechaProduccion = NormalizarFechaUtc(vm.FechaProduccion);
            loteExistente.FechaVencimiento = NormalizarFechaUtc(vm.FechaVencimiento);
            loteExistente.CantidadInicial = vm.CantidadInicial!.Value;
            loteExistente.CantidadActual = vm.CantidadActual!.Value;
            loteExistente.CostoUnitario = vm.CostoUnitario!.Value;
            loteExistente.Estado = vm.Estado;
            await loteRepository.SaveChangesAsync();
            TempData["MensajeExito"] = $"El lote {vm.CodigoLote.Trim()} se actualizó correctamente.";
            return Ok();
        }
        catch (Exception ex)
        {
            return ErrorGuardar(ex, vm);
        }
    }

    [HttpPost("eliminar/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var lote = await loteRepository.GetByIdAsync(id);
        if (lote is null) return NotFound();

        try
        {
            loteRepository.Remove(lote);
            await loteRepository.SaveChangesAsync();
            TempData["MensajeExito"] = $"El lote {lote.CodigoLote} se eliminó correctamente.";
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "No se pudo eliminar el lote {LoteId}", id);
            TempData["MensajeError"] = "No se pudo eliminar el lote porque está relacionado con otros registros.";
        }

        return RedirectToAction(nameof(Index));
    }

    private void ValidarLote(LoteViewModel vm)
    {
        if (vm.TipoLote is not ("Producto" or "Insumo"))
            ModelState.AddModelError(nameof(vm.TipoLote), "Selecciona un tipo de lote válido.");
    }

    private async Task ValidarCodigoLoteAsync(LoteViewModel vm, int? excluirId = null)
    {
        if (!string.IsNullOrWhiteSpace(vm.CodigoLote) &&
            await loteRepository.CodigoExisteAsync(vm.CodigoLote.Trim(), excluirId))
        {
            ModelState.AddModelError(nameof(vm.CodigoLote), "Ya existe un lote con este código.");
        }
    }

    private IActionResult FormularioInvalido(LoteViewModel vm)
    {
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return PartialView("_LoteForm", vm);
    }

    private IActionResult ErrorGuardar(Exception ex, LoteViewModel vm)
    {
        logger.LogError(ex, "Error al guardar lote {LoteId}", vm.Id);
        ModelState.AddModelError(string.Empty, ex switch
        {
            DbUpdateConcurrencyException => "Otra persona modificó este lote. Vuelve a abrir el formulario.",
            DbUpdateException => "No se pudieron guardar los cambios. Revisa la información e inténtalo nuevamente.",
            _ => "No pudimos guardar los datos en este momento."
        });
        return FormularioInvalido(vm);
    }

    private static LoteViewModel MapearFormulario(Lote lote) => new()
    {
        Id = lote.Id,
        CodigoLote = lote.CodigoLote,
        TipoLote = lote.TipoLote,
        FechaProduccion = lote.FechaProduccion,
        FechaVencimiento = lote.FechaVencimiento,
        CantidadInicial = lote.CantidadInicial,
        CantidadActual = lote.CantidadActual,
        CostoUnitario = lote.CostoUnitario,
        Estado = lote.Estado
    };

    private static LoteViewModel MapearListado(Lote lote) => MapearFormulario(lote);

    private static DateTime NormalizarFechaUtc(DateTime? fecha) =>
        DateTime.SpecifyKind(fecha!.Value, DateTimeKind.Utc);

    private static Lote MapearEntidad(LoteViewModel vm) => new()
    {
        CodigoLote = vm.CodigoLote.Trim(),
        TipoLote = vm.TipoLote,
        FechaProduccion = NormalizarFechaUtc(vm.FechaProduccion),
        FechaVencimiento = NormalizarFechaUtc(vm.FechaVencimiento),
        CantidadInicial = vm.CantidadInicial!.Value,
        CantidadActual = vm.CantidadActual!.Value,
        CostoUnitario = vm.CostoUnitario!.Value,
        Estado = vm.Estado
    };
}
