using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Extensions;

internal static class SeedingInicial
{
    // Roles referenciados por [Authorize(Roles = ...)] más el rol base de clientes.
    private static readonly string[] RolesBase = ["Cliente", "Administrador", "Sistemas", "Usuario"];

    public static async Task SeedIdentityAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<PanaderiaLosSaucesDbContext>();
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole<int>>>();
        var userManager = sp.GetRequiredService<UserManager<UsuarioAplicacion>>();
        var config = sp.GetRequiredService<IConfiguration>();
        var esDesarrollo = sp.GetRequiredService<IHostEnvironment>().IsDevelopment();

        // 1. Sincronizar CargoRol activos -> AspNetRoles
        var cargosActivos = await db.CargoRoles
            .Where(r => r.Estado == 1)
            .Select(r => r.Nombre)
            .ToListAsync();

        foreach (var rol in cargosActivos.Concat(RolesBase).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            if (!await roleManager.RoleExistsAsync(rol))
                await roleManager.CreateAsync(new IdentityRole<int> { Name = rol });
        }

        // 2. Administrador inicial. La contraseña viene de configuración (user-secrets / variable
        //    de entorno Seed__AdminPassword); nunca del código fuente.
        var adminClave = config["Seed:AdminPassword"] ?? (esDesarrollo ? "Admin123!" : null);
        if (!string.IsNullOrWhiteSpace(adminClave))
            await EnsureUserAsync(db, userManager, roleManager, "admin", "admin@lossauces.com", adminClave, 1, "Administrador");

        // 3. Usuarios de demostración: solo en desarrollo.
        if (esDesarrollo)
        {
            await EnsureUserAsync(db, userManager, roleManager, "cflores", "cristhian@lossauces.com", "Panadero123!", 2, "Panadero");
            await EnsureUserAsync(db, userManager, roleManager, "jgaite", "jael@lossauces.com", "Sistemas123!", 3, "Sistemas");
            await EnsureUserAsync(db, userManager, roleManager, "econdori", "emily@lossauces.com", "Rrhh123!", 4, "RRHH");
            await EnsureUserAsync(db, userManager, roleManager, "jdelariva", "jonathan@lossauces.com", "Cajero123!", 5, "Cajero");
        }
    }

    private static async Task EnsureUserAsync(
        PanaderiaLosSaucesDbContext db,
        UserManager<UsuarioAplicacion> userManager,
        RoleManager<IdentityRole<int>> roleManager,
        string userName,
        string email,
        string password,
        int personaId,
        string rol)
    {
        if (await userManager.FindByNameAsync(userName) is not null) return;

        // Si el rol (cargo) aún no existe, se omite en vez de romper el arranque.
        if (!await roleManager.RoleExistsAsync(rol)) return;

        // PersonaId es nullable: si la persona semilla no existe, se crea la cuenta sin vincular
        // (para evitar errores de FKs).
        var personaExiste = await db.Personas.AnyAsync(p => p.Id == personaId);

        var user = new UsuarioAplicacion
        {
            UserName = userName,
            Email = email,
            EmailConfirmed = true,
            PersonaId = personaExiste ? personaId : null,
            Estado = 1
        };

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException(
                $"No se pudo crear el usuario '{userName}': {string.Join(" ", result.Errors.Select(e => e.Description))}");

        await userManager.AddToRoleAsync(user, rol);
    }
}
