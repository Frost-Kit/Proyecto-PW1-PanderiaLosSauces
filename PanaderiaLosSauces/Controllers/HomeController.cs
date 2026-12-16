using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

public class HomeController(
    PanaderiaLosSaucesDbContext db) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public IActionResult Index()
    {
        TempData["ConexionDB"] = db.Database.CanConnect();
        ViewBag.NombreDb = db.Database.GetDbConnection().Database;
        return View();
    }
    
    [HttpGet("privacidad")]
    public IActionResult Privacy()
    {
        return View();
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var exceptionFeature =
            HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        var exception = exceptionFeature?.Error;

        bool errorConexion = false;

        // Revisar la excepción y sus causas internas
        while (exception != null)
        {
            if (exception is NpgsqlException npgsqlException
                && npgsqlException.IsTransient)
            {
                errorConexion = true;
                break;
            }

            exception = exception.InnerException;
        }

        if (errorConexion)
        {
            Response.StatusCode =
                StatusCodes.Status503ServiceUnavailable;

            ViewBag.Titulo = "Servicio no disponible";

            ViewBag.Mensaje =
                "No se pudo establecer comunicación con " +
                "la base de datos.";

            ViewBag.Descripcion =
                "El servicio puede estar temporalmente " +
                "desconectado. Intente nuevamente más tarde.";
        }
        else
        {
            Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            ViewBag.Titulo = "Ha ocurrido un error";

            ViewBag.Mensaje =
                "No fue posible completar la operación.";

            ViewBag.Descripcion =
                "Intente nuevamente o comuníquese " +
                "con el administrador del sistema.";
        }

        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                        ?? HttpContext.TraceIdentifier
        });
    }
    
    
    [HttpGet("verEstilos")]
    public IActionResult GuiaEstilos()
    {
        return View();
    }
}