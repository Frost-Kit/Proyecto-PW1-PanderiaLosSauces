using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

public class HomeController(PanaderiaLosSaucesDbContext db) : Controller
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
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    
    
    [HttpGet("verEstilos")]
    public IActionResult GuiaEstilos()
    {
        return View();
    }
}