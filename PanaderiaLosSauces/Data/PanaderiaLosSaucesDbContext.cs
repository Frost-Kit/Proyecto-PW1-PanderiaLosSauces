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

        // =========================================================================
        // DATA SEEDING INICIAL (3 registros por tabla)
        // =========================================================================

        // 1. CargoRoles
        modelBuilder.Entity<CargoRol>(entity =>
        {
            entity.HasIndex(e => e.Nombre)
                .IsUnique().HasDatabaseName("ix_cargoRol_nombre_Unique");
            
            entity.HasData(
                new CargoRol
                {
                    Id = 1, Nombre = "Administrador", Descripcion = "Control total del sistema y finanzas",
                    Estado = 1
                },
                new CargoRol
                {
                    Id = 2, Nombre = "Panadero", Descripcion = "Encargado de producción, recetas y lotes",
                    Estado = 1
                },
                new CargoRol
                {
                    Id = 3, Nombre = "Sistemas", Descripcion = "lo que hace sistemas", Estado = 1
                },
                new CargoRol
                {
                    Id = 4, Nombre = "RRHH", Descripcion = "Los panas de recursos humanos", Estado = 1
                },
                new CargoRol
                {
                    Id = 5, Nombre = "Cajero", Descripcion = "Atención al cliente y registro de ventas", Estado = 1
                }
            );
        });

        // 2. Categorias
        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Panes Artesanales", Descripcion = "Panes horneados diariamente", Estado = 1 },
            new Categoria { Id = 2, Nombre = "Pastelería y Masas", Descripcion = "Tortas, empanadas y facturas", Estado = 1 },
            new Categoria { Id = 3, Nombre = "Insumos de Panadería", Descripcion = "Materia prima para producción", Estado = 1 }
        );

        // 3. Proveedores
        modelBuilder.Entity<Proveedor>().HasData(
            new Proveedor { Id = 1, Nombre = "Molinos del Sur S.A.", Direccion = "Av. Industrial #120", NombreContacto = "Carlos Mendoza", TelefonoContacto = "71234561", Estado = 1 },
            new Proveedor { Id = 2, Nombre = "Lácteos del Valle", Direccion = "Calle Comercio #45", NombreContacto = "Ana Rojas", TelefonoContacto = "71234562", Estado = 1 },
            new Proveedor { Id = 3, Nombre = "Distribuidora Dulce Hogar", Direccion = "Av. Las Américas #890", NombreContacto = "Luis Paredes", TelefonoContacto = "71234563", Estado = 1 }
        );

        // 4. Personas - Personal (IDs 1, 2, 3) -> Herencia TPH en tabla Personas
        modelBuilder.Entity<Personal>().HasData(
            new Personal
            {
                Id = 1, Nombre = "Pablo", ApellidoPat = "Vargas", ApellidoMat = "Cardozo",
                DocumentoIdentidad = "71001001", Telefono = "72900001", Direccion = "Calle Bolívar #101",
                Estado = 1, CargoRolId = 1, Turno = "Completo", FechaInicio = new DateOnly(2025, 1, 10), FechaFin = null
            },
            new Personal
            {
                Id = 2, Nombre = "Cristhian", ApellidoPat = "Flores", ApellidoMat = "Carballo",
                DocumentoIdentidad = "71001002", Telefono = "72900002", Direccion = "Av. Domingo Paz #202",
                Estado = 1, CargoRolId = 2, Turno = "Mañana", FechaInicio = new DateOnly(2025, 3, 1), FechaFin = null
            },
            new Personal
            {
                Id = 3, Nombre = "Jael", ApellidoPat = "Pérez", ApellidoMat = "Gaite",
                DocumentoIdentidad = "71001003", Telefono = "72900003", Direccion = "Calle Sucre #303",
                Estado = 1, CargoRolId = 3, Turno = "Tarde", FechaInicio = new DateOnly(2025, 6, 15), FechaFin = null
            },
            new Personal
            {
                Id = 4, Nombre = "Emily", ApellidoPat = "Condori", ApellidoMat = "Aguilar",
                DocumentoIdentidad = "71001013", Telefono = "72912383", Direccion = "Calle 6 de agosto #313",
                Estado = 1, CargoRolId = 4, Turno = "Tarde", FechaInicio = new DateOnly(2025, 7, 23), FechaFin = null
            },
            new Personal
            {
                Id = 5, Nombre = "Jonathan", ApellidoPat = "De La Riva", ApellidoMat = "Mier",
                DocumentoIdentidad = "71001014", Telefono = "729123153", Direccion = "Calle 'Por alla' #23",
                Estado = 1, CargoRolId = 5, Turno = "Tarde", FechaInicio = new DateOnly(2025, 8, 5), FechaFin = null
            }
        );

        // 5. Personas - Clientes (IDs 4, 5, 6) -> IDs distintos para no chocar con Personal
        modelBuilder.Entity<Cliente>().HasData(
            new Cliente
            {
                Id = 6, Nombre = "Lucía", ApellidoPat = "Fernández", ApellidoMat = "Díaz",
                DocumentoIdentidad = "82002001", Telefono = "72900004", Direccion = "Barrio Senac #15",
                Estado = 1, NotasPedido = "Prefiere pan integral sin semillas", PuntosFidelidad = 120
            },
            new Cliente
            {
                Id = 7, Nombre = "Jorge", ApellidoPat = "Castillo", ApellidoMat = "Sosa",
                DocumentoIdentidad = "82002002", Telefono = "72900005", Direccion = "Barrio San Roque #42",
                Estado = 1, NotasPedido = "Compra al por mayor los fines de semana", PuntosFidelidad = 250
            },
            new Cliente
            {
                Id = 8, Nombre = "Elena", ApellidoPat = "Morales", ApellidoMat = "Paz",
                DocumentoIdentidad = "82002003", Telefono = "72900006", Direccion = "Av. Integración #78",
                Estado = 1, NotasPedido = "Factura a nombre de Café Central", PuntosFidelidad = 85
            }
        );
        
        // 6. Insumos
        modelBuilder.Entity<Insumo>().HasData(
            new Insumo { Id = 1, Nombre = "Harina de Trigo 000", UnidadMedida = "kg", StockActual = 150, Estado = 1, CategoriaId = 3 },
            new Insumo { Id = 2, Nombre = "Mantequilla sin sal", UnidadMedida = "kg", StockActual = 40, Estado = 1, CategoriaId = 3 },
            new Insumo { Id = 3, Nombre = "Azúcar Blanca", UnidadMedida = "kg", StockActual = 80, Estado = 1, CategoriaId = 3 }
        );

        // 7. Productos
        modelBuilder.Entity<Producto>().HasData(
            new Producto { Id = 1, Nombre = "Pan Marraqueta", Descripcion = "Pan crujiente tradicional", PrecioVenta = 1.00m, StockActual = 100, Estado = 1, CategoriaId = 1 },
            new Producto { Id = 2, Nombre = "Pan Integral", Descripcion = "Pan saludable de harina integral", PrecioVenta = 2.50m, StockActual = 50, Estado = 1, CategoriaId = 1 },
            new Producto { Id = 3, Nombre = "Empanada de Queso", Descripcion = "Empanada horneada rellena de queso", PrecioVenta = 5.00m, StockActual = 40, Estado = 1, CategoriaId = 2 }
        );

        // 8. Recetas
        modelBuilder.Entity<Receta>().HasData(
            new Receta { Id = 1, ProductoId = 1, Indicaciones = "Amasar 15 min, fermentar 2h y hornear a 200C", Estado = 1 },
            new Receta { Id = 2, ProductoId = 2, Indicaciones = "Mezclar secos, reposar 1h y hornear a 190C", Estado = 1 },
            new Receta { Id = 3, ProductoId = 3, Indicaciones = "Estirar masa, rellenar con queso y hornear 20 min", Estado = 1 }
        );

        // 9. DetallesReceta
        modelBuilder.Entity<DetalleReceta>().HasData(
            new DetalleReceta { Id = 1, RecetaId = 1, InsumoId = 1, CantidadRequerida = 0.50m },
            new DetalleReceta { Id = 2, RecetaId = 2, InsumoId = 1, CantidadRequerida = 0.60m },
            new DetalleReceta { Id = 3, RecetaId = 3, InsumoId = 2, CantidadRequerida = 0.15m }
        );

        // 10. Compras
        modelBuilder.Entity<Compra>().HasData(
            new Compra { Id = 1, FechaCompra = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc), Total = 450.00m, ProveedorId = 1, PersonalId = 1, UsuarioId = "admin", Estado = 1 },
            new Compra { Id = 2, FechaCompra = new DateTime(2026, 12, 2, 11, 30, 0, DateTimeKind.Utc), Total = 320.00m, ProveedorId = 2, PersonalId = 1, UsuarioId = "admin", Estado = 1 },
            new Compra { Id = 3, FechaCompra = new DateTime(2026, 12, 3, 9, 15, 0, DateTimeKind.Utc), Total = 280.00m, ProveedorId = 3, PersonalId = 1, UsuarioId = "admin", Estado = 1 }
        );

        // 11. DetallesCompra
        modelBuilder.Entity<DetalleCompra>().HasData(
            new DetalleCompra { Id = 1, CompraId = 1, InsumoId = 1, Cantidad = 50.00m, CostoUnitario = 9.00m },
            new DetalleCompra { Id = 2, CompraId = 2, InsumoId = 2, Cantidad = 10.00m, CostoUnitario = 32.00m },
            new DetalleCompra { Id = 3, CompraId = 3, InsumoId = 3, Cantidad = 40.00m, CostoUnitario = 7.00m }
        );

        // 12. Lotes
        modelBuilder.Entity<Lote>().HasData(
            new Lote
            {
                Id = 1, CodigoLote = "LOT-PROD-001", TipoLote = "Producto",
                FechaProduccion = new DateTime(2026, 12, 8, 6, 0, 0, DateTimeKind.Utc),
                FechaVencimiento = new DateTime(2026, 12, 11, 6, 0, 0, DateTimeKind.Utc),
                CantidadInicial = 100.00m, CantidadActual = 80.00m, CostoUnitario = 0.45m, Estado = 1
            },
            new Lote
            {
                Id = 2, CodigoLote = "LOT-PROD-002", TipoLote = "Producto",
                FechaProduccion = new DateTime(2026, 12, 8, 6, 30, 0, DateTimeKind.Utc),
                FechaVencimiento = new DateTime(2026, 12, 12, 6, 30, 0, DateTimeKind.Utc),
                CantidadInicial = 50.00m, CantidadActual = 40.00m, CostoUnitario = 1.20m, Estado = 1
            },
            new Lote
            {
                Id = 3, CodigoLote = "LOT-INS-001", TipoLote = "Insumo",
                FechaProduccion = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
                FechaVencimiento = new DateTime(2027, 6, 1, 10, 0, 0, DateTimeKind.Utc),
                CantidadInicial = 50.00m, CantidadActual = 45.00m, CostoUnitario = 9.00m, Estado = 1
            }
        );

        // 13. LotesInsumo
        modelBuilder.Entity<LoteInsumo>().HasData(
            new LoteInsumo { Id = 3, LoteId = 3, InsumoId = 3, DetalleCompraId = 3 }
        );

        // 14. LotesProducto
        modelBuilder.Entity<LoteProducto>().HasData(
            new LoteProducto { Id = 1, LoteId = 1, ProductoId = 1 },
            new LoteProducto { Id = 2, LoteId = 2, ProductoId = 2 }
        );

        // 15. Ventas
        modelBuilder.Entity<Venta>().HasData(
            new Venta { Id = 1, FechaVenta = new DateTime(2026, 12, 8, 14, 0, 0, DateTimeKind.Utc), Total = 10.00m, ClienteId = 6, PersonalId = 1, UsuarioId = "admin", Estado = 1 },
            new Venta { Id = 2, FechaVenta = new DateTime(2026, 12, 8, 15, 30, 0, DateTimeKind.Utc), Total = 25.00m, ClienteId = 7, PersonalId = 1, UsuarioId = "admin", Estado = 1 },
            new Venta { Id = 3, FechaVenta = new DateTime(2026, 12, 8, 16, 45, 0, DateTimeKind.Utc), Total = 15.00m, ClienteId = 8, PersonalId = 1, UsuarioId = "admin", Estado = 1 }
        );

        // 16. DetallesVenta
        modelBuilder.Entity<DetalleVenta>().HasData(
            new DetalleVenta { Id = 1, VentaId = 1, ProductoId = 1, LoteProductoId = 1, Cantidad = 10, PrecioUnitario = 1.00m, Subtotal = 10.00m },
            new DetalleVenta { Id = 2, VentaId = 2, ProductoId = 2, LoteProductoId = 2, Cantidad = 10, PrecioUnitario = 2.50m, Subtotal = 25.00m },
            new DetalleVenta { Id = 3, VentaId = 3, ProductoId = 3, LoteProductoId = 3, Cantidad = 3, PrecioUnitario = 5.00m, Subtotal = 15.00m }
        );
    }
}
