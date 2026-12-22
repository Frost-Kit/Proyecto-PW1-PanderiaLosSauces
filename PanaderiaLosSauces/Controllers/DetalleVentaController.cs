using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PanaderiaLosSauces.Controllers;

[Authorize(Roles = "Administrador, Cajero")]
public class DetalleVentaController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return RedirectToAction(
            "Index", "Ventas");
    }

    [HttpGet]
    public IActionResult Create(int? ventaId)
    {
        if (ventaId.HasValue)
        {
            return RedirectToAction(
                "Details",
                "Ventas",
                new { id = ventaId.Value });
        }

        return RedirectToAction(
            "Index", "Ventas");
    }
}