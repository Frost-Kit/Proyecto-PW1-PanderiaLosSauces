using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

public class HomeController(PanaderiaLosSaucesDbContext db) : Controller
{
    public IActionResult Index()
    {
        TempData["ConexionDB"] = db.Database.CanConnect();
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}