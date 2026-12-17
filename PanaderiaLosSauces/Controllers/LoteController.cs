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

    [HttpGet("crear")]
    public IActionResult Create()
    {
        return View(new LoteViewModel());
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LoteViewModel vm)
    {
        ValidarLote(vm);
        if (!ModelState.IsValid) return View(vm);

        var lote = MapearEntidad(vm);
        await loteRepository.AddAsync(lote);
        await loteRepository.SaveChangesAsync();
        TempData["MensajeExito"] = $"El lote {lote.CodigoLote} se registró correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("editar/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var lote = await loteRepository.GetByIdAsync(id);
        return lote is null ? NotFound() : View(MapearFormulario(lote));
    }

    [HttpPost("editar/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LoteViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        ValidarLote(vm);
        if (!ModelState.IsValid) return View(vm);

        var loteExistente = await loteRepository.GetByIdAsync(id);
        if (loteExistente is null) return NotFound();

        loteExistente.CodigoLote = vm.CodigoLote.Trim();
        loteExistente.TipoLote = vm.TipoLote;
        loteExistente.FechaProduccion = vm.FechaProduccion!.Value;
        loteExistente.FechaVencimiento = vm.FechaVencimiento!.Value;
        loteExistente.CantidadInicial = vm.CantidadInicial;
        loteExistente.CantidadActual = vm.CantidadActual;
        loteExistente.CostoUnitario = vm.CostoUnitario;
        loteExistente.Estado = vm.Estado;
        await loteRepository.SaveChangesAsync();
        TempData["MensajeExito"] = $"El lote {vm.CodigoLote.Trim()} se actualizó correctamente.";
        return RedirectToAction(nameof(Index));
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

    private static Lote MapearEntidad(LoteViewModel vm) => new()
    {
        CodigoLote = vm.CodigoLote.Trim(),
        TipoLote = vm.TipoLote,
        FechaProduccion = vm.FechaProduccion!.Value,
        FechaVencimiento = vm.FechaVencimiento!.Value,
        CantidadInicial = vm.CantidadInicial,
        CantidadActual = vm.CantidadActual,
        CostoUnitario = vm.CostoUnitario,
        Estado = vm.Estado
    };
}
