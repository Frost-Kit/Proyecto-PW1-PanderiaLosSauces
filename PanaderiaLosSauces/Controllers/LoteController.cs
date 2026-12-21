using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Route("lotes")]
public class LoteController(
    ILoteRepository loteRepository,
    IProductoRepository productoRepository,
    IInsumoRepository insumoRepository,
    ILogger<LoteController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var lotes = await loteRepository.GetAllAsync();
        var productos = (await productoRepository.GetAllAsync()).ToDictionary(item => item.Id, item => item.Nombre);
        var insumos = (await insumoRepository.GetAllAsync()).ToDictionary(item => item.Id, item => item.Nombre);
        return View(lotes.Select(lote => MapearListado(lote, productos, insumos)).ToList());
    }

    [HttpGet("formulario")]
    public async Task<IActionResult> Formulario(int? id)
    {
        try
        {
            if (id is null)
            {
                var nuevoVm = new LoteViewModel();
                await CargarOpciones(nuevoVm);
                return PartialView("_LoteForm", nuevoVm);
            }

            var lote = await loteRepository.GetByIdAsync(id.Value);
            if (lote is null) return NotFound();
            var vm = MapearFormulario(lote);
            await CargarOpciones(vm);
            return PartialView("_LoteForm", vm);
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
        await ValidarRelacionLoteAsync(vm);
        await ValidarCodigoLoteAsync(vm);
        if (!ModelState.IsValid) return await FormularioInvalido(vm);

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
            return await ErrorGuardar(ex, vm);
        }
    }

    [HttpPost("editar/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LoteViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        ValidarLote(vm);
        await ValidarRelacionLoteAsync(vm);
        await ValidarCodigoLoteAsync(vm, id);
        if (!ModelState.IsValid) return await FormularioInvalido(vm);

        try
        {
            var loteExistente = await loteRepository.GetByIdAsync(id);
            if (loteExistente is null) return NotFound();

            loteExistente.CodigoLote = vm.CodigoLote.Trim();
            loteExistente.TipoLote = vm.TipoLote;
            loteExistente.ProductoId = vm.ProductoId;
            loteExistente.InsumoId = vm.InsumoId;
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
            return await ErrorGuardar(ex, vm);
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

    private async Task ValidarRelacionLoteAsync(LoteViewModel vm)
    {
        if (vm.TipoLote == "Producto" && vm.ProductoId.HasValue &&
            await productoRepository.GetByIdAsync(vm.ProductoId.Value) is null)
        {
            ModelState.AddModelError(nameof(vm.ProductoId), "Selecciona un producto válido.");
        }

        if (vm.TipoLote == "Insumo" && vm.InsumoId.HasValue &&
            await insumoRepository.GetByIdAsync(vm.InsumoId.Value) is null)
        {
            ModelState.AddModelError(nameof(vm.InsumoId), "Selecciona un insumo válido.");
        }
    }

    private async Task CargarOpciones(LoteViewModel vm)
    {
        var productos = await productoRepository.GetAllAsync();
        var insumos = await insumoRepository.GetAllAsync();
        vm.Productos = new SelectList(productos, nameof(Producto.Id), nameof(Producto.Nombre), vm.ProductoId);
        vm.Insumos = new SelectList(insumos, nameof(Insumo.Id), nameof(Insumo.Nombre), vm.InsumoId);
    }

    private async Task ValidarCodigoLoteAsync(LoteViewModel vm, int? excluirId = null)
    {
        if (!string.IsNullOrWhiteSpace(vm.CodigoLote) &&
            await loteRepository.CodigoExisteAsync(vm.CodigoLote.Trim(), excluirId))
        {
            ModelState.AddModelError(nameof(vm.CodigoLote), "Ya existe un lote con este código.");
        }
    }

    private async Task<IActionResult> FormularioInvalido(LoteViewModel vm)
    {
        await CargarOpciones(vm);
        Response.StatusCode = StatusCodes.Status422UnprocessableEntity;
        return PartialView("_LoteForm", vm);
    }

    private async Task<IActionResult> ErrorGuardar(Exception ex, LoteViewModel vm)
    {
        logger.LogError(ex, "Error al guardar lote {LoteId}", vm.Id);
        ModelState.AddModelError(string.Empty, ex switch
        {
            DbUpdateConcurrencyException => "Otra persona modificó este lote. Vuelve a abrir el formulario.",
            DbUpdateException => "No se pudieron guardar los cambios. Revisa la información e inténtalo nuevamente.",
            _ => "No pudimos guardar los datos en este momento."
        });
        return await FormularioInvalido(vm);
    }

    private static LoteViewModel MapearFormulario(Lote lote) => new()
    {
        Id = lote.Id,
        CodigoLote = lote.CodigoLote,
        TipoLote = lote.TipoLote,
        ProductoId = lote.ProductoId,
        InsumoId = lote.InsumoId,
        FechaProduccion = lote.FechaProduccion,
        FechaVencimiento = lote.FechaVencimiento,
        CantidadInicial = lote.CantidadInicial,
        CantidadActual = lote.CantidadActual,
        CostoUnitario = lote.CostoUnitario,
        Estado = lote.Estado
    };

    private static LoteViewModel MapearListado(
        Lote lote,
        IReadOnlyDictionary<int, string> nombresProducto,
        IReadOnlyDictionary<int, string> nombresInsumo)
    {
        var vm = MapearFormulario(lote);
        vm.NombreRelacionado = lote.TipoLote == "Producto" && lote.ProductoId.HasValue &&
                               nombresProducto.TryGetValue(lote.ProductoId.Value, out var nombreProducto)
            ? nombreProducto
            : lote.TipoLote == "Insumo" && lote.InsumoId.HasValue &&
              nombresInsumo.TryGetValue(lote.InsumoId.Value, out var nombreInsumo)
                ? nombreInsumo
                : "Sin asignar";
        return vm;
    }

    private static DateTime NormalizarFechaUtc(DateTime? fecha) =>
        DateTime.SpecifyKind(fecha!.Value, DateTimeKind.Utc);

    private static Lote MapearEntidad(LoteViewModel vm) => new()
    {
        CodigoLote = vm.CodigoLote.Trim(),
        TipoLote = vm.TipoLote,
        ProductoId = vm.ProductoId,
        InsumoId = vm.InsumoId,
        FechaProduccion = NormalizarFechaUtc(vm.FechaProduccion),
        FechaVencimiento = NormalizarFechaUtc(vm.FechaVencimiento),
        CantidadInicial = vm.CantidadInicial!.Value,
        CantidadActual = vm.CantidadActual!.Value,
        CostoUnitario = vm.CostoUnitario!.Value,
        Estado = vm.Estado
    };
}
