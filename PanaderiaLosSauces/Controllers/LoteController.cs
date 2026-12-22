using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador, Panadero")]
[Route("lotes")]
public class LoteController(
    ILoteRepository loteRepository,
    IProductoRepository productoRepository,
    IInsumoRepository insumoRepository,
    IRepository<LoteProducto> loteProductoRepository,
    IRepository<LoteInsumo> loteInsumoRepository,
    IRepository<DetalleCompra> detalleCompraRepository,
    PanaderiaLosSaucesDbContext context,
    ILogger<LoteController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string? tipo, string? buscar)
    {
        var lotes = (await loteRepository.GetAllAsync()).ToList();
        var productos = (await productoRepository.GetAllAsync()).ToDictionary(item => item.Id, item => item.Nombre);
        var insumos = (await insumoRepository.GetAllAsync()).ToDictionary(item => item.Id, item => item.Nombre);
        var lotesProducto = (await loteProductoRepository.GetAllAsync())
            .ToDictionary(item => item.Id, item => item.ProductoId);
        var lotesInsumo = (await loteInsumoRepository.GetAllAsync())
            .ToDictionary(item => item.Id, item => item.InsumoId);
        var listado = lotes
            .Select(lote => MapearListado(lote, productos, insumos, lotesProducto, lotesInsumo))
            .OrderBy(lote => lote.CodigoLote, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        tipo = tipo is "Producto" or "Insumo" ? tipo : string.Empty;
        buscar = buscar?.Trim() ?? string.Empty;

        if (!string.IsNullOrEmpty(tipo))
            listado = listado.Where(lote => lote.TipoLote == tipo).ToList();

        if (!string.IsNullOrEmpty(buscar))
        {
            var comparador = CultureInfo.CurrentCulture.CompareInfo;
            const CompareOptions opcionesBusqueda = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
            listado = listado
                .Where(lote =>
                    comparador.IndexOf(lote.NombreRelacionado, buscar, opcionesBusqueda) >= 0 ||
                    comparador.IndexOf(lote.CodigoLote, buscar, opcionesBusqueda) >= 0)
                .ToList();
        }

        ViewData["TieneLotes"] = lotes.Count > 0;
        ViewData["FiltroTipoLote"] = tipo;
        ViewData["BusquedaLote"] = buscar;
        return View(listado);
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
            var vm = await MapearFormularioAsync(lote);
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
            await using var transaction = await context.Database.BeginTransactionAsync();
            var lote = MapearEntidad(vm);
            await loteRepository.AddAsync(lote);
            await loteRepository.SaveChangesAsync();
            await GuardarRelacionLoteAsync(lote.Id, vm);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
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
            await using var transaction = await context.Database.BeginTransactionAsync();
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
            await GuardarRelacionLoteAsync(id, vm);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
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
            await using var transaction = await context.Database.BeginTransactionAsync();
            var loteProducto = await loteProductoRepository.GetByIdAsync(id);
            if (loteProducto is not null)
                loteProductoRepository.Remove(loteProducto);

            var loteInsumo = await loteInsumoRepository.GetByIdAsync(id);
            if (loteInsumo is not null)
                loteInsumoRepository.Remove(loteInsumo);

            loteRepository.Remove(lote);
            await context.SaveChangesAsync();
            await transaction.CommitAsync();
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

        if (vm.TipoLote == "Insumo" && vm.DetalleCompraId.HasValue)
        {
            var detalleCompra = await detalleCompraRepository.GetByIdAsync(vm.DetalleCompraId.Value);
            if (detalleCompra is null)
                ModelState.AddModelError(nameof(vm.DetalleCompraId), "Selecciona un detalle de compra válido.");
            else if (detalleCompra.InsumoId != vm.InsumoId)
                ModelState.AddModelError(nameof(vm.DetalleCompraId), "El detalle de compra debe corresponder al insumo seleccionado.");
        }
    }

    private async Task CargarOpciones(LoteViewModel vm)
    {
        var productos = await productoRepository.GetAllAsync();
        var insumos = await insumoRepository.GetAllAsync();
        var nombresInsumo = insumos.ToDictionary(item => item.Id, item => item.Nombre);
        var detallesCompra = await detalleCompraRepository.GetAllAsync();
        vm.Productos = new SelectList(productos, nameof(Producto.Id), nameof(Producto.Nombre), vm.ProductoId);
        vm.Insumos = new SelectList(insumos, nameof(Insumo.Id), nameof(Insumo.Nombre), vm.InsumoId);
        vm.DetallesCompra = detallesCompra
            .OrderBy(item => item.Id)
            .Select(item => new LoteDetalleCompraOpcion(
                item.Id,
                item.InsumoId,
                $"{nombresInsumo.GetValueOrDefault(item.InsumoId, "Insumo")} — compra #{item.CompraId} ({item.Cantidad:N2})"))
            .ToList();
    }

    private async Task GuardarRelacionLoteAsync(int loteId, LoteViewModel vm)
    {
        var loteProducto = await loteProductoRepository.GetByIdAsync(loteId);
        var loteInsumo = await loteInsumoRepository.GetByIdAsync(loteId);

        if (vm.TipoLote == "Producto")
        {
            if (loteInsumo is not null)
                loteInsumoRepository.Remove(loteInsumo);

            if (loteProducto is null)
            {
                await loteProductoRepository.AddAsync(new LoteProducto
                {
                    Id = loteId,
                    LoteId = loteId,
                    ProductoId = vm.ProductoId!.Value
                });
            }
            else
            {
                loteProducto.LoteId = loteId;
                loteProducto.ProductoId = vm.ProductoId!.Value;
            }

            return;
        }

        if (loteProducto is not null)
            loteProductoRepository.Remove(loteProducto);

        if (loteInsumo is null)
        {
            await loteInsumoRepository.AddAsync(new LoteInsumo
            {
                Id = loteId,
                LoteId = loteId,
                InsumoId = vm.InsumoId!.Value,
                DetalleCompraId = vm.DetalleCompraId!.Value
            });
        }
        else
        {
            loteInsumo.LoteId = loteId;
            loteInsumo.InsumoId = vm.InsumoId!.Value;
            loteInsumo.DetalleCompraId = vm.DetalleCompraId!.Value;
        }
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

    private async Task<LoteViewModel> MapearFormularioAsync(Lote lote)
    {
        var vm = new LoteViewModel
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

        if (lote.TipoLote == "Producto")
        {
            var relacion = await loteProductoRepository.GetByIdAsync(lote.Id);
            vm.ProductoId = relacion?.ProductoId;
        }
        else if (lote.TipoLote == "Insumo")
        {
            var relacion = await loteInsumoRepository.GetByIdAsync(lote.Id);
            vm.InsumoId = relacion?.InsumoId;
            vm.DetalleCompraId = relacion?.DetalleCompraId;
        }

        return vm;
    }

    private static LoteViewModel MapearListado(
        Lote lote,
        IReadOnlyDictionary<int, string> nombresProducto,
        IReadOnlyDictionary<int, string> nombresInsumo,
        IReadOnlyDictionary<int, int> lotesProducto,
        IReadOnlyDictionary<int, int> lotesInsumo)
    {
        var productoId = lotesProducto.GetValueOrDefault(lote.Id);
        var insumoId = lotesInsumo.GetValueOrDefault(lote.Id);
        var vm = new LoteViewModel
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
        vm.NombreRelacionado = lote.TipoLote == "Producto" && lotesProducto.ContainsKey(lote.Id) &&
                               nombresProducto.TryGetValue(productoId, out var nombreProducto)
            ? nombreProducto
            : lote.TipoLote == "Insumo" && lotesInsumo.ContainsKey(lote.Id) &&
              nombresInsumo.TryGetValue(insumoId, out var nombreInsumo)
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
        FechaProduccion = NormalizarFechaUtc(vm.FechaProduccion),
        FechaVencimiento = NormalizarFechaUtc(vm.FechaVencimiento),
        CantidadInicial = vm.CantidadInicial!.Value,
        CantidadActual = vm.CantidadActual!.Value,
        CostoUnitario = vm.CostoUnitario!.Value,
        Estado = vm.Estado
    };
}
