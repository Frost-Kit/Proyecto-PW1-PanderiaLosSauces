using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador, RRHH")]
[Route("personas")]
public class PersonaController(IPersonaRepository personaRepository) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var personas = await personaRepository.GetTodasConCuentasAsync();
        return View(personas);
    }

    [HttpGet("crear")]
    public IActionResult Create()
    {
        return View(new PersonaViewModel());
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PersonaViewModel model)
    {
        var documento = model.DocumentoIdentidad.Trim();
        if (await personaRepository.GetPorDocumentoAsync(documento) is not null)
        {
            ModelState.AddModelError(nameof(model.DocumentoIdentidad), "Ya existe una persona registrada con ese documento.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var nuevaPersona = new Persona
        {
            Nombre = model.Nombre.Trim(),
            ApellidoPat = model.ApellidoPat.Trim(),
            ApellidoMat = (model.ApellidoMat ?? string.Empty).Trim(),
            DocumentoIdentidad = documento,
            Telefono = (model.Telefono ?? string.Empty).Trim(),
            Direccion = (model.Direccion ?? string.Empty).Trim(),
            Estado = model.Estado
        };

        await personaRepository.AddAsync(nuevaPersona);
        await personaRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
