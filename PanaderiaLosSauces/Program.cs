using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using QuestPDF.Infrastructure;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Extensions;
using PanaderiaLosSauces.Models;
using PanaderiaLosSauces.Repositories;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.Services;
using PanaderiaLosSauces.Services.Interfaces;

namespace PanaderiaLosSauces;

public class Program
{
    public static async Task Main(string[] args)
    {
        QuestPDF.Settings.License = LicenseType.Community;
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();
        //builder.Services.AddRazorPages();

        builder.Services.AddDbContext<PanaderiaLosSaucesDbContext>(options =>
            options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

        // Registrar el repositorio genérico (sirve para DetalleCompra o cualquier otra entidad)
        builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // Registrar los repositorios específicos
        builder.Services.AddScoped<IProveedorRepository, ProveedorRepository>();
        builder.Services.AddScoped<ICompraRepository, CompraRepository>();
        builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
        builder.Services.AddScoped<IInsumoRepository, InsumoRepository>();
        builder.Services.AddScoped<IRecetaRepository, RecetaRepository>();
        builder.Services.AddScoped<IDetalleRecetaRepository, DetalleRecetaRepository>();
        builder.Services.AddScoped<ILoteRepository, LoteRepository>();
        builder.Services.AddScoped<ILoteInsumoRepository, LoteInsumoRepository>();
        builder.Services.AddScoped<ILoteProductoRepository, LoteProductoRepository>();
        builder.Services.AddScoped<IVentaRepository, VentaRepository>();
        builder.Services.AddScoped<IDetalleVentaRepository, DetalleVentaRepository>();
        builder.Services.AddScoped<ICargoRolRepository, CargoRolRepository>();
        builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
        builder.Services.AddScoped<IPersonaRepository, PersonaRepository>();
        builder.Services.AddScoped<IPersonalRepository, PersonalRepository>();
        
        // Registrar el repositorio para el reporte
        builder.Services.AddScoped<IReporteRepository, ReporteRepository>();
        
        // Registrar servicios (los de las entidades/Models)
        builder.Services.AddScoped<ICategoriaService, CategoriaService>();
        builder.Services.AddScoped<IInsumoService, InsumoService>();
        builder.Services.AddScoped<IProductoService, ProductoService>();
        builder.Services.AddScoped<IGestionCuentaService, GestionCuentaService>();
        builder.Services.AddScoped<IReporteService, ReporteService>();
        
        
        // Identity
        builder.Services
            .AddIdentity<UsuarioAplicacion, IdentityRole<int>>(options =>
            {
                // ajustar segun sea necesario
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;

                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
            })
            .AddEntityFrameworkStores<PanaderiaLosSaucesDbContext>()
            .AddDefaultTokenProviders()
            .AddClaimsPrincipalFactory<UsuarioClaimsPrincipalFactory>();

        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/cuentas/login";
            options.LogoutPath = "/cuentas/logout";
            options.AccessDeniedPath = "/cuentas/acceso-denegado";
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.SlidingExpiration = true;
        });

        var app = builder.Build();

        // Manejo global de excepciones
        // Funciona también en modo Development
        app.UseExceptionHandler("/Home/Error");

        if (!app.Environment.IsDevelopment())
        {
            app.UseHsts();
        }
        
        await SeedingInicial.SeedIdentityAsync(app.Services);

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapStaticAssets();
        //app.MapRazorPages();
        
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
    
    
}