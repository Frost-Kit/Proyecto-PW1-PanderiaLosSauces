using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Controllers;

[Route("cuentas")]
public class CuentaController(
    ICuentaRepository cuentaRepository,
    IPersonaRepository personaRepository,
    ICargoRolRepository cargoRolRepository) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index()
    {
        var cuentas = await cuentaRepository.GetTodasConPersonaAsync();
        return View(cuentas);
    }

    [HttpGet("crear")]
    public async Task<IActionResult> Create()
    {
        return View(new CuentaViewModel
        {
            Personas = await ObtenerPersonasSelectListAsync()
        });
    }

    [HttpPost("crear")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CuentaViewModel model)
    {
        var usuario = model.Usuario.Trim();
        if (await cuentaRepository.ExisteUsuarioAsync(usuario))
        {
            ModelState.AddModelError(nameof(model.Usuario), "Ya existe una cuenta con ese usuario.");
        }

        if (await personaRepository.GetByIdAsync(model.PersonaId) is null)
        {
            ModelState.AddModelError(nameof(model.PersonaId), "La persona seleccionada no existe.");
        }

        if (!ModelState.IsValid)
        {
            model.Personas = await ObtenerPersonasSelectListAsync();
            return View(model);
        }

        var nuevaCuenta = new Cuenta
        {
            PersonaId = model.PersonaId,
            Usuario = usuario,
            Email = model.Email.Trim(),
            PasswordHash = Cuenta.HashearClave(model.Clave),
            Estado = model.Estado
        };

        await cuentaRepository.AddAsync(nuevaCuenta);
        await cuentaRepository.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("login")]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel());
    }

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var cuenta = await cuentaRepository.GetPorUsuarioAsync(model.Usuario.Trim());
        if (cuenta is null || !cuenta.VerificarAcceso(model.Clave))
        {
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return View(model);
        }

        var nombreCompleto = cuenta.Persona is not null
            ? $"{cuenta.Persona.Nombre} {cuenta.Persona.ApellidoPat}".Trim()
            : cuenta.Usuario;

        var rol = "Usuario";
        if (cuenta.Persona is Personal personal)
        {
            var cargo = await cargoRolRepository.GetByIdAsync(personal.CargoRolId);
            rol = cargo?.Nombre ?? "Personal";
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, cuenta.Id.ToString()),
            new(ClaimTypes.Name, cuenta.Usuario),
            new(ClaimTypes.Email, cuenta.Email),
            new(ClaimTypes.Role, rol),
            new("NombreCompleto", nombreCompleto)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties { IsPersistent = model.Recordarme });

        return RedirectToAction("Index", "Home");
    }

    [HttpPost("logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    private async Task<IEnumerable<SelectListItem>> ObtenerPersonasSelectListAsync()
    {
        var personas = await personaRepository.GetTodasConCuentasAsync();

        return
        [
            .. personas.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = p.FormatearIdentidad()
            })
        ];
    }
}
