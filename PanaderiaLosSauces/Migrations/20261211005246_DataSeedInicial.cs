using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PanaderiaLosSauces.Migrations
{
    /// <inheritdoc />
    public partial class DataSeedInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "CargoRoles",
                columns: new[] { "Id", "Descripcion", "Estado", "Nombre" },
                values: new object[,]
                {
                    { 1, "Control total del sistema y finanzas", (byte)1, "Administrador" },
                    { 2, "Encargado de producción, recetas y lotes", (byte)1, "Panadero" },
                    { 3, "Atención al cliente y registro de ventas", (byte)1, "Cajero" }
                });

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Descripcion", "Estado", "Nombre" },
                values: new object[,]
                {
                    { 1, "Panes horneados diariamente", (byte)1, "Panes Artesanales" },
                    { 2, "Tortas, empanadas y facturas", (byte)1, "Pastelería y Masas" },
                    { 3, "Materia prima para producción", (byte)1, "Insumos de Panadería" }
                });

            migrationBuilder.InsertData(
                table: "DetallesReceta",
                columns: new[] { "Id", "CantidadRequerida", "InsumoId", "RecetaId" },
                values: new object[,]
                {
                    { 1, 0.50m, 1, 1 },
                    { 2, 0.60m, 1, 2 },
                    { 3, 0.15m, 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "Lotes",
                columns: new[] { "Id", "CantidadActual", "CantidadInicial", "CodigoLote", "CostoUnitario", "Estado", "FechaProduccion", "FechaVencimiento", "TipoLote" },
                values: new object[,]
                {
                    { 1, 80.00m, 100.00m, "LOT-PROD-001", 0.45m, (byte)1, new DateTime(2026, 12, 8, 6, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 11, 6, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 2, 40.00m, 50.00m, "LOT-PROD-002", 1.20m, (byte)1, new DateTime(2026, 12, 8, 6, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 12, 6, 30, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 3, 45.00m, 50.00m, "LOT-INS-001", 9.00m, (byte)1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 6, 1, 10, 0, 0, 0, DateTimeKind.Utc), "Insumo" }
                });

            migrationBuilder.InsertData(
                table: "LotesInsumo",
                columns: new[] { "Id", "DetalleCompraId", "InsumoId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 2 },
                    { 3, 3, 3 }
                });

            migrationBuilder.InsertData(
                table: "LotesProducto",
                columns: new[] { "Id", "ProductoId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 3, 3 }
                });

            migrationBuilder.InsertData(
                table: "Personas",
                columns: new[] { "Id", "ApellidoMat", "ApellidoPat", "Direccion", "Discriminator", "DocumentoIdentidad", "Estado", "Nombre", "NotasPedido", "PersonaId", "PuntosFidelidad", "Telefono" },
                values: new object[,]
                {
                    { 4, "Díaz", "Fernández", "Barrio Senac #15", "Cliente", "82002001", (byte)1, "Lucía", "Prefiere pan integral sin semillas", 0, 120, "72900004" },
                    { 5, "Sosa", "Castillo", "Barrio San Roque #42", "Cliente", "82002002", (byte)1, "Jorge", "Compra al por mayor los fines de semana", 0, 250, "72900005" },
                    { 6, "Paz", "Morales", "Av. Integración #78", "Cliente", "82002003", (byte)1, "Elena", "Factura a nombre de Café Central", 0, 85, "72900006" }
                });

            migrationBuilder.InsertData(
                table: "Proveedores",
                columns: new[] { "Id", "Direccion", "Estado", "Nombre", "NombreContacto", "TelefonoContacto" },
                values: new object[,]
                {
                    { 1, "Av. Industrial #120", (byte)1, "Molinos del Sur S.A.", "Carlos Mendoza", "71234561" },
                    { 2, "Calle Comercio #45", (byte)1, "Lácteos del Valle", "Ana Rojas", "71234562" },
                    { 3, "Av. Las Américas #890", (byte)1, "Distribuidora Dulce Hogar", "Luis Paredes", "71234563" }
                });

            migrationBuilder.InsertData(
                table: "Recetas",
                columns: new[] { "Id", "Estado", "Indicaciones", "ProductoId" },
                values: new object[,]
                {
                    { 1, (byte)1, "Amasar 15 min, fermentar 2h y hornear a 200C", 1 },
                    { 2, (byte)1, "Mezclar secos, reposar 1h y hornear a 190C", 2 },
                    { 3, (byte)1, "Estirar masa, rellenar con queso y hornear 20 min", 3 }
                });

            migrationBuilder.InsertData(
                table: "Insumos",
                columns: new[] { "Id", "CategoriaId", "Estado", "Nombre", "StockActual", "UnidadMedida" },
                values: new object[,]
                {
                    { 1, 3, (byte)1, "Harina de Trigo 000", 150, "kg" },
                    { 2, 3, (byte)1, "Mantequilla sin sal", 40, "kg" },
                    { 3, 3, (byte)1, "Azúcar Blanca", 80, "kg" }
                });

            migrationBuilder.InsertData(
                table: "Personas",
                columns: new[] { "Id", "ApellidoMat", "ApellidoPat", "CargoRolId", "Direccion", "Discriminator", "DocumentoIdentidad", "Estado", "FechaFin", "FechaInicio", "Nombre", "Personal_PersonaId", "Telefono", "Turno" },
                values: new object[,]
                {
                    { 1, "Cardozo", "Vargas", 1, "Calle Bolívar #101", "Personal", "71001001", (byte)1, null, new DateOnly(2025, 1, 10), "Pablo", 0, "72900001", "Completo" },
                    { 2, "Carballo", "Flores", 2, "Av. Domingo Paz #202", "Personal", "71001002", (byte)1, null, new DateOnly(2025, 3, 1), "Cristhian", 0, "72900002", "Mañana" },
                    { 3, "Gaite", "Pérez", 3, "Calle Sucre #303", "Personal", "71001003", (byte)1, null, new DateOnly(2025, 6, 15), "Jael", 0, "72900003", "Tarde" }
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "CategoriaId", "Descripcion", "Estado", "Nombre", "PrecioVenta", "StockActual" },
                values: new object[,]
                {
                    { 1, 1, "Pan crujiente tradicional", (byte)1, "Pan Marraqueta", 1.00m, 100 },
                    { 2, 1, "Pan saludable de harina integral", (byte)1, "Pan Integral", 2.50m, 50 },
                    { 3, 2, "Empanada horneada rellena de queso", (byte)1, "Empanada de Queso", 5.00m, 40 }
                });

            migrationBuilder.InsertData(
                table: "Compras",
                columns: new[] { "Id", "Estado", "FechaCompra", "PersonalId", "ProveedorId", "Total", "UsuarioId" },
                values: new object[,]
                {
                    { 1, (byte)1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), 1, 1, 450.00m, "admin" },
                    { 2, (byte)1, new DateTime(2026, 12, 2, 11, 30, 0, 0, DateTimeKind.Utc), 1, 2, 320.00m, "admin" },
                    { 3, (byte)1, new DateTime(2026, 12, 3, 9, 15, 0, 0, DateTimeKind.Utc), 2, 3, 280.00m, "mvargas" }
                });

            migrationBuilder.InsertData(
                table: "Cuentas",
                columns: new[] { "Id", "Email", "Estado", "PasswordHash", "PersonaId", "Usuario" },
                values: new object[,]
                {
                    { 1, "admin@lossauces.com", (byte)1, "HASH_ADMIN_123", 1, "admin" },
                    { 2, "pablo@lossauces.com", (byte)1, "HASH_PANADERO_123", 2, "pvargas" },
                    { 3, "cristhian@lossauces.com", (byte)1, "HASH_CAJERO_123", 3, "cflores" }
                });

            migrationBuilder.InsertData(
                table: "Ventas",
                columns: new[] { "Id", "ClienteId", "Estado", "FechaVenta", "PersonalId", "Total", "UsuarioId" },
                values: new object[,]
                {
                    { 1, 4, (byte)1, new DateTime(2026, 12, 8, 14, 0, 0, 0, DateTimeKind.Utc), 3, 10.00m, "smendez" },
                    { 2, 5, (byte)1, new DateTime(2026, 12, 8, 15, 30, 0, 0, DateTimeKind.Utc), 3, 25.00m, "smendez" },
                    { 3, 6, (byte)1, new DateTime(2026, 12, 8, 16, 45, 0, 0, DateTimeKind.Utc), 1, 15.00m, "admin" }
                });

            migrationBuilder.InsertData(
                table: "DetallesCompra",
                columns: new[] { "Id", "Cantidad", "CompraId", "CostoUnitario", "InsumoId" },
                values: new object[,]
                {
                    { 1, 50.00m, 1, 9.00m, 1 },
                    { 2, 10.00m, 2, 32.00m, 2 },
                    { 3, 40.00m, 3, 7.00m, 3 }
                });

            migrationBuilder.InsertData(
                table: "DetallesVenta",
                columns: new[] { "Id", "Cantidad", "LoteProductoId", "PrecioUnitario", "ProductoId", "Subtotal", "VentaId" },
                values: new object[,]
                {
                    { 1, 10, 1, 1.00m, 1, 10.00m, 1 },
                    { 2, 10, 2, 2.50m, 2, 25.00m, 2 },
                    { 3, 3, 3, 5.00m, 3, 15.00m, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cuentas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Cuentas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Cuentas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
