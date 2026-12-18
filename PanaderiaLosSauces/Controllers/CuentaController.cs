using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Services.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

// Denegar por defecto: solo Administrador/Sistemas, salvo lo marcado con [AllowAnonymous].
[Authorize(Roles = "Administrador,Sistemas")]
[Route("cuentas")]
public class CuentaController(
    IGestionCuentaService cuentas,
    SignInManager<UsuarioAplicacion> signInManager) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index() => View(await cuentas.ListarAsync());

    [HttpGet("crear")]
    public async Task<IActionResult> Create()
    {
        var model = new CuentaViewModel();
        await cuentas.CargarListasAsync(model);
        return View(model);
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CuentaViewModel model)
    {
        if (ModelState.IsValid)
        {
            var resultado = await cuentas.CrearCuentaAsync(model);
            if (resultado.Exito) return RedirectToAction(nameof(Index));

            AgregarErrores(resultado);
        }

        await cuentas.CargarListasAsync(model);
        return View(model);
    }

    [AllowAnonymous]
    [HttpGet("login")]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var resultado = await cuentas.IniciarSesionAsync(model);
        if (!resultado.Exito)
        {
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
            return View(model);
        }

        return Url.IsLocalUrl(model.ReturnUrl)
            ? LocalRedirect(model.ReturnUrl!)
            : RedirectToAction("Index", "Home");
    }

    // AllowAnonymous a propósito: un [Authorize] a nivel de acción se SUMA al de la clase
    // (exigiría también el rol). Cerrar sesión sin estar autenticado es inofensivo.
    [AllowAnonymous]
    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet("acceso-denegado")]
    public IActionResult AccessDenied() => View();

    private void AgregarErrores(OperacionViewModel resultado)
    {
        foreach (var (campo, error) in resultado.ErroresCampo)
            ModelState.AddModelError(campo, error);

        if (resultado.ErroresCampo.Count == 0 && resultado.Mensaje.Length > 0)
            ModelState.AddModelError(string.Empty, resultado.Mensaje);
    }
}
