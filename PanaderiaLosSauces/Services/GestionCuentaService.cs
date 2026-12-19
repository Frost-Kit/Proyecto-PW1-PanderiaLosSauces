using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.Services.Interfaces;
using PanaderiaLosSauces.ViewModels;

namespace PanaderiaLosSauces.Services;

public class GestionCuentaService(
    UserManager<UsuarioAplicacion> userManager,
    SignInManager<UsuarioAplicacion> signInManager,
    RoleManager<IdentityRole<int>> roleManager,
    PanaderiaLosSaucesDbContext db,
    IPersonaRepository personaRepository,
    ICargoRolRepository cargoRolRepository) : IGestionCuentaService
{
    public async Task<IEnumerable<CuentaListadoViewModel>> ListarAsync()
    {
        var usuarios = await userManager.Users
            .AsNoTracking()
            .Include(u => u.Persona)
            .OrderBy(u => u.UserName)
            .ToListAsync();

        // Una sola consulta para todos los roles (antes: GetRolesAsync por cada usuario).
        var roles = (await (
                from ur in db.UserRoles.AsNoTracking()
                join r in db.Roles.AsNoTracking() on ur.RoleId equals r.Id
                select new { ur.UserId, r.Name })
            .ToListAsync())
            .ToLookup(x => x.UserId, x => x.Name);

        return
        [
            .. usuarios.Select(u => new CuentaListadoViewModel
            {
                Id = u.Id,
                Usuario = u.UserName ?? string.Empty,
                Email = u.Email ?? string.Empty,
                Estado = u.Estado,
                PersonaId = u.PersonaId,
                PersonaNombre = u.Persona?.FormatearIdentidad() ?? "Sin persona",
                Roles = string.Join(", ", roles[u.Id])
            })
        ];
    }

    public async Task CargarListasAsync(CuentaViewModel model)
    {
        var personas = await personaRepository.GetTodasConCuentasAsync();
        model.Personas =
        [
            .. personas
                .Select(p => new SelectListItem(p.FormatearIdentidad(), p.Id.ToString()))
        ];

        var nombresRoles = await roleManager.Roles
            .AsNoTracking()
            .Where(r => r.Name != null)
            .OrderBy(r => r.Name)
            .Select(r => r.Name!)
            .ToListAsync();
        model.Roles = nombresRoles.Select(n => new SelectListItem(n, n)).ToList();
    }

    public async Task<OperacionViewModel> CrearCuentaAsync(CuentaViewModel model)
    {
        var resultado = new OperacionViewModel();

        if (model.PersonaId is { } personaId && await personaRepository.GetByIdAsync(personaId) is null)
            resultado.ErroresCampo[nameof(model.PersonaId)] = "La persona seleccionada no existe.";

        if (!await roleManager.RoleExistsAsync(model.Rol))
            resultado.ErroresCampo[nameof(model.Rol)] = "El rol seleccionado no existe.";

        if (resultado.ErroresCampo.Count > 0) return resultado;

        // Usuario/email duplicados los valida Identity (índice único + RequireUniqueEmail):
        // no hace falta consultarlos antes, y así tampoco hay condición de carrera.
        var nuevoUsuario = new UsuarioAplicacion
        {
            UserName = model.Usuario.Trim(),
            Email = model.Email.Trim(),
            EmailConfirmed = true,
            PersonaId = model.PersonaId,
            Estado = model.Estado
        };

        var createResult = await userManager.CreateAsync(nuevoUsuario, model.Clave);
        if (!createResult.Succeeded) return ErroresDe(createResult);

        var roleResult = await userManager.AddToRoleAsync(nuevoUsuario, model.Rol);
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(nuevoUsuario); // evita dejar un usuario huérfano sin rol
            return ErroresDe(roleResult);
        }

        return new OperacionViewModel { Exito = true, Mensaje = "Cuenta creada correctamente." };
    }

    public async Task<OperacionViewModel> IniciarSesionAsync(LoginViewModel model)
    {
        const string credencialesInvalidas = "Usuario o contraseña incorrectos.";

        // Comparar contra los campos normalizados: respeta mayúsculas/minúsculas como Identity y usa su índice.
        var input = model.Usuario.Trim();
        var nombreNorm = userManager.NormalizeName(input);
        var emailNorm = userManager.NormalizeEmail(input);

        var user = await userManager.Users
            .Include(u => u.Persona)
            .FirstOrDefaultAsync(u => u.NormalizedUserName == nombreNorm || u.NormalizedEmail == emailNorm);

        if (user is null) return Falla(credencialesInvalidas);

        // La contraseña se verifica ANTES de revelar el estado de la cuenta o del cargo
        // (si no, cualquiera podría descubrir qué usuarios existen y están deshabilitados).
        var check = await signInManager.CheckPasswordSignInAsync(user, model.Clave, lockoutOnFailure: true);
        if (check.IsLockedOut) return Falla("La cuenta está bloqueada temporalmente.");
        if (!check.Succeeded) return Falla(credencialesInvalidas);

        if (user.Estado != 1) return Falla("La cuenta no se encuentra habilitada.");

        if (user.Persona is Personal personal)
        {
            var cargo = await cargoRolRepository.GetByIdAsync(personal.CargoRolId);
            if (cargo is null || cargo.Estado != 1) return Falla("Tu cargo no se encuentra habilitado.");
        }

        // El claim "NombreCompleto" lo agrega UsuarioClaimsPrincipalFactory en cada inicio de sesión.
        await signInManager.SignInAsync(user, isPersistent: model.Recordarme);
        return new OperacionViewModel { Exito = true };
    }

    private static OperacionViewModel Falla(string mensaje) => new() { Mensaje = mensaje };

    /// <summary>Asigna cada error de Identity a su campo; los demás quedan como error general (clave vacía).</summary>
    private static OperacionViewModel ErroresDe(IdentityResult result)
    {
        var resultado = new OperacionViewModel();
        foreach (var error in result.Errors)
        {
            var campo = error.Code switch
            {
                var c when c.Contains("UserName") => nameof(CuentaViewModel.Usuario),
                var c when c.Contains("Email") => nameof(CuentaViewModel.Email),
                var c when c.Contains("Password") => nameof(CuentaViewModel.Clave),
                _ => string.Empty
            };

            resultado.ErroresCampo[campo] = resultado.ErroresCampo.TryGetValue(campo, out var previo)
                ? $"{previo} {error.Description}"
                : error.Description;
        }

        return resultado;
    }
}
