using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Data;
using PanaderiaLosSauces.Repositories;
using PanaderiaLosSauces.Repositories.Interfaces;
using PanaderiaLosSauces.Services;
using PanaderiaLosSauces.Services.Interfaces;

namespace PanaderiaLosSauces;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddControllersWithViews();

        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/cuentas/login";
                options.LogoutPath = "/cuentas/logout";
            });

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
        
        // Registrar servicios (los de las entidades/Models)
        builder.Services.AddScoped<ICategoriaService, CategoriaService>();
        builder.Services.AddScoped<IInsumoService, InsumoService>();
        builder.Services.AddScoped<IProductoService, ProductoService>();
        builder.Services.AddScoped<ICargoRolRepository, CargoRolRepository>();
        builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
        builder.Services.AddScoped<ICuentaRepository, CuentaRepository>();
        builder.Services.AddScoped<IPersonaRepository, PersonaRepository>();
        builder.Services.AddScoped<IPersonalRepository, PersonalRepository>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapStaticAssets();
        app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}