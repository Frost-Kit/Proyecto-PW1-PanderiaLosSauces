using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Route("compras")]
public class CompraController(
    ICompraRepository compraRepository,
    IProveedorRepository proveedorRepository,
    IInsumoRepository insumoRepository,
    IRepository<Personal> personalRepository) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var compras = await compraRepository.GetAllConRelacionesAsync();
        return View(compras);
    }

    [HttpGet("detalles/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var compra = await compraRepository.GetByIdConDetallesAsync(id);
        if (compra is null)
            return NotFound();

        return View(compra);
    }

    [HttpGet("crear")]
    public async Task<IActionResult> Create()
    {
        var model = new CompraViewModel();
        await CargarSelectListsAsync(model);
        return View(model);
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CompraViewModel model)
    {
        if (model.Detalles is null || model.Detalles.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Debes agregar al menos un insumo a la compra.");
        }

        if (!ModelState.IsValid)
        {
            await CargarSelectListsAsync(model);
            return View(model);
        }

        var compra = new Compra
        {
            ProveedorId = model.ProveedorId,
            PersonalId = model.PersonalId,
            // PostgreSQL (Npgsql) exige DateTime en formato UTC
            FechaCompra = DateTime.SpecifyKind(model.FechaCompra, DateTimeKind.Utc),
            Estado = 1,
            DetallesCompra = model.Detalles!.Select(d => new DetalleCompra
            {
                InsumoId = d.InsumoId,
                Cantidad = d.Cantidad,
                CostoUnitario = d.CostoUnitario
            }).ToList()
        };

        // Reutilizamos el método de dominio definido en tu modelo Compra
        compra.Total = compra.CalcularTotal();

        await compraRepository.AddAsync(compra);
        await compraRepository.SaveChangesAsync();
        
        TempData["Success"] = "Compra registrada correctamente.";
        
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("anular/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Anular(int id)
    {
        var compra = await compraRepository.GetByIdAsync(id);
        if (compra is null)
            return NotFound();

        compra.Estado = 0; // Borrado lógico: 0 = Anulada
        compraRepository.Update(compra);
        await compraRepository.SaveChangesAsync();
        
        TempData["Success"] = $"Compra #{id} anulada correctamente.";
        
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarSelectListsAsync(CompraViewModel model)
    {
        var proveedores = await proveedorRepository.GetActivosAsync();
        var personal = await personalRepository.GetAllAsync();
        var insumos = await insumoRepository.GetAllAsync();

        model.Proveedores =
        [
            .. proveedores
                .OrderBy(p => p.Nombre)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Nombre
                })
        ];

        model.PersonalLista =
        [
            .. personal
                .Where(p => p.EstaHabilitado())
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
                .Where(i => i.Estado == 1)
                .OrderBy(i => i.Nombre)
                .Select(i => new SelectListItem
                {
                    Value = i.Id.ToString(),
                    Text = $"{i.Nombre} ({i.UnidadMedida})"
                })
        ];
    }
}