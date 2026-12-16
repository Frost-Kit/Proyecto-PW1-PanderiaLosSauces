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
        return View(await loteRepository.GetAllAsync());
    }

    [HttpGet("crear")]
    public IActionResult Create()
    {
        return View(new Lote());
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Lote lote)
    {
        ValidarLote(lote);
        if (!ModelState.IsValid) return View(lote);

        await loteRepository.AddAsync(lote);
        await loteRepository.SaveChangesAsync();
        TempData["MensajeExito"] = $"El lote {lote.CodigoLote} se registró correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("editar/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        var lote = await loteRepository.GetByIdAsync(id);
        return lote is null ? NotFound() : View(lote);
    }

    [HttpPost("editar/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Lote lote)
    {
        if (id != lote.Id) return BadRequest();

        ValidarLote(lote);
        if (!ModelState.IsValid) return View(lote);

        var loteExistente = await loteRepository.GetByIdAsync(id);
        if (loteExistente is null) return NotFound();

        loteExistente.CodigoLote = lote.CodigoLote;
        loteExistente.TipoLote = lote.TipoLote;
        loteExistente.FechaProduccion = lote.FechaProduccion;
        loteExistente.FechaVencimiento = lote.FechaVencimiento;
        loteExistente.CantidadInicial = lote.CantidadInicial;
        loteExistente.CantidadActual = lote.CantidadActual;
        loteExistente.CostoUnitario = lote.CostoUnitario;
        loteExistente.Estado = lote.Estado;
        await loteRepository.SaveChangesAsync();
        TempData["MensajeExito"] = $"El lote {lote.CodigoLote} se actualizó correctamente.";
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

    private void ValidarLote(Lote lote)
    {
        if (lote.FechaProduccion == default)
            ModelState.AddModelError(nameof(lote.FechaProduccion), "La fecha de producción es obligatoria.");

        if (lote.FechaVencimiento == default)
            ModelState.AddModelError(nameof(lote.FechaVencimiento), "La fecha de vencimiento es obligatoria.");
        else if (lote.FechaProduccion != default && lote.FechaVencimiento <= lote.FechaProduccion)
            ModelState.AddModelError(nameof(lote.FechaVencimiento), "El vencimiento debe ser posterior a la producción.");

        if (lote.TipoLote is not ("Producto" or "Insumo"))
            ModelState.AddModelError(nameof(lote.TipoLote), "Selecciona un tipo de lote válido.");
    }
}
