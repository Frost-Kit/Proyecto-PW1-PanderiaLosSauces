using Microsoft.EntityFrameworkCore;
using PanaderiaLosSauces.Models;

namespace PanaderiaLosSauces.Data;

public class PanaderiaLosSaucesDbContext(DbContextOptions<PanaderiaLosSaucesDbContext> options) : DbContext(options)
{
    /* Aqui van los DbSet s de nuestros Models
        Ejemplo: DbSet<Categoria> Categorias { get; set; }
    */ 
    public DbSet<Proveedor> Proveedores { get; set; }
    public DbSet<Compra> Compras { get; set; }
    public DbSet<DetalleCompra> DetallesCompra { get; set; }
    
    /* Si necesitamos exactitud en lo que se guardara en la DB,
        sobreescribimos el metodo OnModelCreate(), ya veremos
    */
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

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
    }
    
}