using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Services;

/// <summary>
/// Agrega el claim "NombreCompleto" cada vez que se genera la identidad (login y refresco del
/// security stamp). Reemplaza el AddClaimAsync + RefreshSignInAsync del login, que escribía en
/// AspNetUserClaims y dejaba el nombre desactualizado si la Persona cambiaba.
/// </summary>
public class UsuarioClaimsPrincipalFactory(
    UserManager<UsuarioAplicacion> userManager,
    RoleManager<IdentityRole<int>> roleManager,
    IOptions<IdentityOptions> options,
    PanaderiaLosSaucesDbContext db)
    : UserClaimsPrincipalFactory<UsuarioAplicacion, IdentityRole<int>>(userManager, roleManager, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(UsuarioAplicacion user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        var nombre = await db.Set<Persona>()
            .Where(p => p.Id == user.PersonaId)
            .Select(p => p.Nombre + " " + p.ApellidoPat)
            .FirstOrDefaultAsync();

        identity.AddClaim(new Claim("NombreCompleto", (nombre ?? user.UserName ?? "Usuario").Trim()));
        return identity;
    }
}