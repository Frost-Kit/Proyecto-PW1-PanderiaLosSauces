using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador, RRHH")]
[Route("personal")]
public class PersonalController(
    IPersonalRepository personalRepository,
    ICargoRolRepository cargoRolRepository,
    IPersonaRepository personaRepository) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var personales = await personalRepository.GetTodosConCargoAsync();
        return View(personales);
    }

    [HttpGet("crear")]
    public async Task<IActionResult> Create()
    {
        return View(new PersonalViewModel
        {
            Cargos = await ObtenerCargosSelectListAsync()
        });
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PersonalViewModel model)
    {
        if (model.FechaFin.HasValue && model.FechaFin.Value.Date < model.FechaInicio.Date)
        {
            ModelState.AddModelError(nameof(model.FechaFin), "La fecha de fin no puede ser anterior a la fecha de inicio.");
        }

        var documento = model.DocumentoIdentidad.Trim();
        if (await personaRepository.GetPorDocumentoAsync(documento) is not null)
        {
            ModelState.AddModelError(nameof(model.DocumentoIdentidad), "Ya existe una persona registrada con ese documento.");
        }

        if (!ModelState.IsValid)
        {
            model.Cargos = await ObtenerCargosSelectListAsync();
            return View(model);
        }

        var nuevoPersonal = new Personal
        {
            Nombre = model.Nombre.Trim(),
            ApellidoPat = model.ApellidoPat.Trim(),
            ApellidoMat = (model.ApellidoMat ?? string.Empty).Trim(),
            DocumentoIdentidad = documento,
            Telefono = (model.Telefono ?? string.Empty).Trim(),
            Direccion = (model.Direccion ?? string.Empty).Trim(),
            CargoRolId = model.CargoRolId,
            Turno = model.Turno.Trim(),
            FechaInicio = DateOnly.FromDateTime(model.FechaInicio),
            FechaFin = model.FechaFin.HasValue ? DateOnly.FromDateTime(model.FechaFin.Value) : null,
            Estado = model.Estado
        };

        await personalRepository.AddAsync(nuevoPersonal);
        await personalRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task<IEnumerable<SelectListItem>> ObtenerCargosSelectListAsync()
    {
        var cargos = await cargoRolRepository.GetActivosAsync();

        return
        [
            .. cargos.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Nombre
            })
        ];
    }
}
