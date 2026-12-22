using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Data;

public class PanaderiaLosSaucesDbContext(DbContextOptions<PanaderiaLosSaucesDbContext> options) : IdentityDbContext<UsuarioAplicacion, IdentityRole<int>, int>(options)
{
    // DbSets
    public DbSet<CargoRol> CargoRoles { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<DetalleReceta> DetallesReceta { get; set; }
    public DbSet<DetalleVenta> DetallesVenta { get; set; }
    public DbSet<Insumo> Insumos { get; set; }
    public DbSet<Lote> Lotes { get; set; }
    public DbSet<LoteInsumo> LotesInsumo { get; set; }
    public DbSet<LoteProducto> LotesProducto { get; set; }
    public DbSet<Persona> Personas { get; set; }
    public DbSet<Personal> Personales { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Receta> Recetas { get; set; }
    public DbSet<Venta> Ventas { get; set; }
    public DbSet<Proveedor> Proveedores { get; set; }
    public DbSet<Compra> Compras { get; set; }
    public DbSet<DetalleCompra> DetallesCompra { get; set; }

    // Sobreescritura del OnModelCreating()
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LoteInsumo>()
            .HasIndex(e => e.LoteId)
            .IsUnique();

        modelBuilder.Entity<LoteProducto>()
            .HasIndex(e => e.LoteId)
            .IsUnique();

        modelBuilder.Entity<Lote>()
            .HasOne(e => e.LoteInsumo)
            .WithOne(e => e.Lote)
            .HasForeignKey<LoteInsumo>(e => e.LoteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Lote>()
            .HasOne(e => e.LoteProducto)
            .WithOne(e => e.Lote)
            .HasForeignKey<LoteProducto>(e => e.LoteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CargoRol>()
            .HasIndex(e => e.Nombre)
            .IsUnique()
            .HasDatabaseName("ix_cargoRol_nombre_Unique");

        // Configuración global de precisión para decimales (18 dígitos en total, 2 decimales)
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var properties = entityType.GetProperties()
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?));

            foreach (var property in properties)
            {
                if (property.GetPrecision() == null)
                {
                    property.SetPrecision(18);
                    property.SetScale(2);
                }
            }
        }

        // Data Seeding delegado a una clase dedicada dentro de Data/
        PanaderiaLosSaucesSeeder.Seed(modelBuilder);
    }
}
