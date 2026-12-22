using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador, RRHH")]
[Route("clientes")]
public class ClienteController(
    IClienteRepository clienteRepository,
    IPersonaRepository personaRepository) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var clientes = await clienteRepository.GetTodosConVentasAsync();
        return View(clientes);
    }

    [HttpGet("crear")]
    public IActionResult Create()
    {
        return View(new ClienteViewModel());
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClienteViewModel model)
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

        var nuevoCliente = new Cliente
        {
            Nombre = model.Nombre.Trim(),
            ApellidoPat = model.ApellidoPat.Trim(),
            ApellidoMat = (model.ApellidoMat ?? string.Empty).Trim(),
            DocumentoIdentidad = documento,
            Telefono = (model.Telefono ?? string.Empty).Trim(),
            Direccion = (model.Direccion ?? string.Empty).Trim(),
            NotasPedido = (model.NotasPedido ?? string.Empty).Trim(),
            PuntosFidelidad = model.PuntosFidelidad,
            Estado = model.Estado
        };

        await clienteRepository.AddAsync(nuevoCliente);
        await clienteRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
