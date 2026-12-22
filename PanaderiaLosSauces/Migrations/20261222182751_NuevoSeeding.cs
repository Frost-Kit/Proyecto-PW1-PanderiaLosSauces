using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PanaderiaLosSauces.Migrations
{
    /// <inheritdoc />
    public partial class NuevoSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Asegura la presencia de los registros semilla base 1..3 en Ventas y DetallesVenta
            // en caso de que hayan sido eliminados por migraciones o pruebas previas.
            migrationBuilder.Sql("""
                INSERT INTO "Ventas" ("Id", "ClienteId", "Estado", "FechaVenta", "PersonalId", "Total", "UsuarioId")
                VALUES
                    (1, 6, 1, TIMESTAMPTZ '2026-12-08 11:15:00+00', 1, 59.00, 'admin'),
                    (2, 7, 1, TIMESTAMPTZ '2026-12-08 14:30:00+00', 1, 34.00, 'admin'),
                    (3, 8, 1, TIMESTAMPTZ '2026-12-09 12:10:00+00', 1, 118.00, 'admin')
                ON CONFLICT ("Id") DO NOTHING;

                INSERT INTO "DetallesVenta" ("Id", "Cantidad", "LoteProductoId", "PrecioUnitario", "ProductoId", "Subtotal", "VentaId")
                VALUES
                    (1, 12, 1, 1.00, 1, 12.00, 1),
                    (2, 8, 2, 2.50, 2, 20.00, 2),
                    (3, 6, NULL, 5.00, 3, 30.00, 3)
                ON CONFLICT ("Id") DO NOTHING;
                """);

            migrationBuilder.UpdateData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descripcion",
                value: "Control total del sistema, finanzas y gestión general");

            migrationBuilder.UpdateData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "Descripcion",
                value: "Encargado de producción, amasado, recetas y lotes");

            migrationBuilder.UpdateData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "Descripcion",
                value: "Soporte técnico, infraestructura y administración de cuentas");

            migrationBuilder.UpdateData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "Descripcion",
                value: "Gestión del personal, turnos, contratos y asistencias");

            migrationBuilder.UpdateData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "Descripcion",
                value: "Atención al cliente en mostrador y registro de ventas");

            migrationBuilder.InsertData(
                table: "CargoRoles",
                columns: new[] { "Id", "Descripcion", "Estado", "Nombre" },
                values: new object[,]
                {
                    { 6, "Dirección técnica del obrador y control de masa madre", (byte)1, "Maestro Panadero" },
                    { 7, "Elaboración de tortas, pastelería fina y postres fríos", (byte)1, "Maestro Pastelero" },
                    { 8, "Preparación de masas dulces, rellenos y tartas diarias", (byte)1, "Pastelero" },
                    { 9, "Control de temperatura, vapor y tiempos de cocción en hornos", (byte)1, "Hornero" },
                    { 10, "Pesaje de insumos, mezclado y fermentación de masas base", (byte)1, "Amasador" },
                    { 11, "Producción de galletas, alfajores y masitas tradicionales", (byte)1, "Repostero" },
                    { 12, "Acabado artístico, glaseados y pedidos personalizados", (byte)1, "Decorador de Tortas" },
                    { 13, "Apoyo en boleado, estibado de latas y limpieza de obrador", (byte)1, "Ayudante de Panadería" },
                    { 14, "Preparación de ingredientes, frutas y montaje de postres", (byte)1, "Ayudante de Pastelería" },
                    { 15, "Negociación con proveedores y reposición de insumos", (byte)1, "Encargado de Compras" },
                    { 16, "Recepción, almacenamiento FEFO y control de stock de insumos", (byte)1, "Almacenero" },
                    { 17, "Supervisión de inocuidad, fechas de vencimiento y mermas", (byte)1, "Control de Calidad" },
                    { 18, "Empaque de productos terminados y preparación de pedidos", (byte)1, "Despachador" },
                    { 19, "Entrega de pedidos a cafeterías, hoteles y clientes mayoristas", (byte)1, "Repartidor" },
                    { 20, "Coordinación operativa del equipo en madrugada y tarde", (byte)1, "Supervisor de Turno" }
                });

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descripcion",
                value: "Panes de corteza crujiente y miga tradicional horneados al día");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 2,
                column: "Descripcion",
                value: "Empanadas horneadas, facturas y masas dulces o saladas");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 3,
                column: "Descripcion",
                value: "Materia prima general y huevos frescos para producción diaria");

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Descripcion", "Estado", "Nombre" },
                values: new object[,]
                {
                    { 4, "Panes de grano entero, avena, semillas y fermentación lenta", (byte)1, "Panes Integrales y Especiales" },
                    { 5, "Medialunas, croissants, rollos de canela y masas laminadas", (byte)1, "Bollería y Hojaldres" },
                    { 6, "Tortas enteras, bizcochos y pastelería para celebraciones", (byte)1, "Tortas y Pasteles" },
                    { 7, "Alfajores, galletas caseras y masitas tradicionales de mantequilla", (byte)1, "Galletas y Masitas Secas" },
                    { 8, "Cuñapés, salteñas, humintas, rosquetes y empanadas blanqueadas", (byte)1, "Masas Típicas Bolivianas" },
                    { 9, "Panes lactales, integrales de molde y brioche para hamburguesa", (byte)1, "Panes de Molde y Sándwich" },
                    { 10, "Pies, cheesecakes, tartaletas frutales y postres refrigerados", (byte)1, "Postres Fríos y Tartas" },
                    { 11, "Bandejas de bocaditos salados y dulces para reuniones y catering", (byte)1, "Bocaditos para Eventos" },
                    { 12, "Panetones, roscas festivas y especialidades de época", (byte)1, "Panadería de Temporada" },
                    { 13, "Harinas de trigo 000, 0000, integral, almidón de yuca y avena", (byte)1, "Harinas y Cereales" },
                    { 14, "Mantequilla, leche fresca, crema de leche, quesos y dulce de leche", (byte)1, "Lácteos y Derivados" },
                    { 15, "Azúcar blanca, morena, impalpable y miel natural de abeja", (byte)1, "Endulzantes y Azúcares" },
                    { 16, "Levadura fresca prensada, levadura seca y polvo de hornear", (byte)1, "Levaduras y Leudantes" },
                    { 17, "Cacao amargo en polvo y chocolates de cobertura para repostería", (byte)1, "Chocolates y Cacao" },
                    { 18, "Nueces, almendras, pasas y frutas confitadas seleccionadas", (byte)1, "Frutas y Frutos Secos" },
                    { 19, "Manteca vegetal, margarina de hojaldre y aceites refinados", (byte)1, "Grasas y Aceites" },
                    { 20, "Sal yodada, canela molida, anís y esencias naturales", (byte)1, "Especias y Esencias" }
                });

            migrationBuilder.UpdateData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FechaCompra", "Total" },
                values: new object[] { new DateTime(2026, 11, 25, 9, 15, 0, 0, DateTimeKind.Utc), 1310.0000m });

            migrationBuilder.UpdateData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FechaCompra", "Total" },
                values: new object[] { new DateTime(2026, 11, 26, 10, 30, 0, 0, DateTimeKind.Utc), 980.0000m });

            migrationBuilder.UpdateData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FechaCompra", "Total" },
                values: new object[] { new DateTime(2026, 11, 27, 11, 0, 0, 0, DateTimeKind.Utc), 754.0000m });

            migrationBuilder.InsertData(
                table: "Compras",
                columns: new[] { "Id", "Estado", "FechaCompra", "PersonalId", "ProveedorId", "Total", "UsuarioId" },
                values: new object[] { 24, (byte)1, new DateTime(2026, 12, 21, 8, 30, 0, 0, DateTimeKind.Utc), 1, 1, 3115.2000m, "admin" });

            migrationBuilder.UpdateData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cantidad", "CostoUnitario" },
                values: new object[] { 100.00m, 8.50m });

            migrationBuilder.UpdateData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cantidad", "CostoUnitario" },
                values: new object[] { 20.00m, 36.00m });

            migrationBuilder.UpdateData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Cantidad", "CostoUnitario" },
                values: new object[] { 80.00m, 6.80m });

            migrationBuilder.UpdateData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 2,
                column: "CantidadRequerida",
                value: 0.15m);

            migrationBuilder.UpdateData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 3,
                column: "CantidadRequerida",
                value: 0.06m);

            migrationBuilder.InsertData(
                table: "DetallesReceta",
                columns: new[] { "Id", "CantidadRequerida", "InsumoId", "RecetaId" },
                values: new object[,]
                {
                    { 4, 0.02m, 8, 1 },
                    { 5, 0.01m, 11, 1 },
                    { 6, 0.45m, 5, 2 },
                    { 7, 0.02m, 8, 2 },
                    { 8, 0.25m, 1, 3 },
                    { 9, 0.18m, 15, 3 },
                    { 10, 0.45m, 1, 4 },
                    { 11, 0.12m, 15, 4 },
                    { 12, 0.08m, 18, 4 },
                    { 13, 0.45m, 1, 5 },
                    { 14, 0.12m, 18, 5 },
                    { 15, 0.01m, 11, 5 },
                    { 16, 0.48m, 1, 6 },
                    { 17, 0.01m, 9, 6 },
                    { 18, 0.05m, 18, 6 },
                    { 19, 0.35m, 1, 7 },
                    { 20, 0.01m, 8, 7 },
                    { 21, 0.01m, 11, 7 },
                    { 22, 0.35m, 1, 8 },
                    { 23, 0.04m, 20, 8 },
                    { 24, 0.01m, 8, 8 },
                    { 25, 0.30m, 5, 9 },
                    { 26, 0.15m, 7, 9 },
                    { 27, 0.08m, 23, 9 },
                    { 28, 0.35m, 5, 10 },
                    { 29, 0.10m, 7, 10 },
                    { 30, 0.12m, 28, 10 },
                    { 31, 0.55m, 4, 11 },
                    { 32, 0.25m, 13, 11 },
                    { 33, 0.08m, 2, 11 },
                    { 34, 0.50m, 5, 12 },
                    { 35, 0.06m, 23, 12 },
                    { 36, 0.05m, 20, 12 },
                    { 37, 0.40m, 4, 13 },
                    { 38, 0.10m, 2, 13 },
                    { 39, 3.00m, 12, 13 },
                    { 40, 0.45m, 4, 14 },
                    { 41, 0.20m, 19, 14 },
                    { 42, 0.12m, 3, 14 },
                    { 43, 0.50m, 4, 15 },
                    { 44, 0.25m, 2, 15 },
                    { 45, 0.15m, 13, 15 },
                    { 46, 0.40m, 4, 16 },
                    { 47, 0.15m, 21, 16 },
                    { 48, 0.03m, 26, 16 },
                    { 49, 0.50m, 6, 17 },
                    { 50, 0.60m, 15, 17 },
                    { 51, 2.00m, 12, 17 },
                    { 52, 0.35m, 1, 18 },
                    { 53, 0.10m, 18, 18 },
                    { 54, 0.06m, 3, 18 },
                    { 55, 0.35m, 4, 19 },
                    { 56, 0.18m, 22, 19 },
                    { 57, 0.09m, 18, 19 },
                    { 58, 0.30m, 15, 20 },
                    { 59, 0.10m, 2, 20 },
                    { 60, 0.12m, 3, 20 },
                    { 61, 0.40m, 4, 21 },
                    { 62, 6.00m, 12, 21 },
                    { 63, 0.25m, 22, 21 },
                    { 64, 0.30m, 4, 22 },
                    { 65, 0.35m, 17, 22 },
                    { 66, 0.15m, 2, 22 },
                    { 67, 0.30m, 7, 23 },
                    { 68, 0.15m, 28, 23 },
                    { 69, 0.18m, 21, 23 },
                    { 70, 0.35m, 4, 24 },
                    { 71, 0.20m, 2, 24 },
                    { 72, 0.10m, 25, 24 },
                    { 73, 0.40m, 4, 25 },
                    { 74, 6.00m, 12, 25 },
                    { 75, 0.03m, 27, 25 },
                    { 76, 0.45m, 4, 26 },
                    { 77, 0.60m, 13, 26 },
                    { 78, 0.50m, 14, 26 },
                    { 79, 0.18m, 24, 27 },
                    { 80, 0.60m, 14, 27 },
                    { 81, 0.25m, 25, 27 },
                    { 82, 0.20m, 24, 28 },
                    { 83, 0.65m, 17, 28 },
                    { 84, 0.30m, 25, 28 },
                    { 85, 0.30m, 4, 29 },
                    { 86, 0.15m, 2, 29 },
                    { 87, 5.00m, 12, 29 },
                    { 88, 0.60m, 16, 30 },
                    { 89, 0.30m, 14, 30 },
                    { 90, 0.20m, 3, 30 },
                    { 91, 0.55m, 4, 31 },
                    { 92, 0.25m, 19, 31 },
                    { 93, 0.40m, 15, 31 },
                    { 94, 0.50m, 4, 32 },
                    { 95, 0.20m, 2, 32 },
                    { 96, 0.18m, 28, 32 }
                });

            migrationBuilder.UpdateData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cantidad", "Subtotal" },
                values: new object[] { 12, 12.00m });

            migrationBuilder.UpdateData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cantidad", "Subtotal" },
                values: new object[] { 8, 20.00m });

            migrationBuilder.UpdateData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Cantidad", "LoteProductoId", "Subtotal" },
                values: new object[] { 6, null, 30.00m });

            migrationBuilder.UpdateData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CategoriaId", "StockActual" },
                values: new object[] { 13, 320 });

            migrationBuilder.UpdateData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CategoriaId", "StockActual" },
                values: new object[] { 14, 48 });

            migrationBuilder.UpdateData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CategoriaId", "StockActual" },
                values: new object[] { 15, 180 });

            migrationBuilder.InsertData(
                table: "Insumos",
                columns: new[] { "Id", "CategoriaId", "Estado", "Nombre", "StockActual", "UnidadMedida" },
                values: new object[] { 12, 3, (byte)1, "Huevos Frescos de Granja", 900, "unidad" });

            migrationBuilder.UpdateData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CantidadActual", "CantidadInicial", "CostoUnitario", "FechaProduccion", "FechaVencimiento" },
                values: new object[] { 165m, 220m, 0.42m, new DateTime(2026, 12, 21, 5, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 26, 20, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CantidadActual", "CantidadInicial", "CostoUnitario", "FechaProduccion", "FechaVencimiento" },
                values: new object[] { 72m, 100m, 1.10m, new DateTime(2026, 12, 21, 5, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 27, 20, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CantidadActual", "CantidadInicial", "CostoUnitario", "FechaProduccion", "FechaVencimiento" },
                values: new object[] { 58m, 80m, 6.80m, new DateTime(2026, 11, 27, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 11, 27, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "Lotes",
                columns: new[] { "Id", "CantidadActual", "CantidadInicial", "CodigoLote", "CostoUnitario", "Estado", "FechaProduccion", "FechaVencimiento", "TipoLote" },
                values: new object[,]
                {
                    { 4, 62m, 90m, "LOT-PROD-003", 2.30m, (byte)1, new DateTime(2026, 12, 21, 6, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 26, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 5, 150m, 200m, "LOT-PROD-004", 0.45m, (byte)1, new DateTime(2026, 12, 21, 5, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 26, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 6, 140m, 180m, "LOT-PROD-005", 0.44m, (byte)1, new DateTime(2026, 12, 21, 5, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 27, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 7, 190m, 240m, "LOT-PROD-006", 0.35m, (byte)1, new DateTime(2026, 12, 21, 5, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 26, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 8, 32m, 45m, "LOT-PROD-007", 3.60m, (byte)1, new DateTime(2026, 12, 21, 6, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 26, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 9, 26m, 35m, "LOT-PROD-008", 4.30m, (byte)1, new DateTime(2026, 12, 21, 6, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 27, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 10, 58m, 80m, "LOT-PROD-009", 1.55m, (byte)1, new DateTime(2026, 12, 21, 6, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 28, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 11, 48m, 65m, "LOT-PROD-010", 2.10m, (byte)1, new DateTime(2026, 12, 21, 6, 40, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 28, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 12, 28m, 40m, "LOT-PROD-011", 7.80m, (byte)1, new DateTime(2026, 12, 20, 7, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 29, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 13, 24m, 36m, "LOT-PROD-012", 8.90m, (byte)1, new DateTime(2026, 12, 20, 7, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 29, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 14, 105m, 140m, "LOT-PROD-013", 1.15m, (byte)1, new DateTime(2026, 12, 21, 7, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 27, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 15, 78m, 110m, "LOT-PROD-014", 2.05m, (byte)1, new DateTime(2026, 12, 21, 6, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 26, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 16, 52m, 75m, "LOT-PROD-015", 3.20m, (byte)1, new DateTime(2026, 12, 21, 6, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 26, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 17, 42m, 60m, "LOT-PROD-016", 3.80m, (byte)1, new DateTime(2026, 12, 21, 7, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 27, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 18, 94m, 130m, "LOT-PROD-017", 1.85m, (byte)1, new DateTime(2026, 12, 21, 7, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 26, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 19, 66m, 95m, "LOT-PROD-018", 3.90m, (byte)1, new DateTime(2026, 12, 21, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 26, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 20, 64m, 85m, "LOT-PROD-019", 2.00m, (byte)1, new DateTime(2026, 12, 20, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 30, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 21, 38m, 55m, "LOT-PROD-020", 3.40m, (byte)1, new DateTime(2026, 12, 21, 8, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 27, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 22, 92m, 120m, "LOT-PROD-021", 1.50m, (byte)1, new DateTime(2026, 12, 20, 9, 30, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 5, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 23, 76m, 100m, "LOT-PROD-022", 2.40m, (byte)1, new DateTime(2026, 12, 20, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 4, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 24, 38m, 50m, "LOT-PROD-023", 5.40m, (byte)1, new DateTime(2026, 12, 19, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 12, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 25, 34m, 45m, "LOT-PROD-024", 6.80m, (byte)1, new DateTime(2026, 12, 19, 11, 30, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 15, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 26, 20m, 28m, "LOT-PROD-025", 13.50m, (byte)1, new DateTime(2026, 12, 21, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 29, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 27, 10m, 14m, "LOT-PROD-026", 58.00m, (byte)1, new DateTime(2026, 12, 21, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 27, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 28, 9m, 12m, "LOT-PROD-027", 69.00m, (byte)1, new DateTime(2026, 12, 21, 10, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 27, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 29, 11m, 15m, "LOT-PROD-028", 64.00m, (byte)1, new DateTime(2026, 12, 21, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 28, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 30, 12m, 16m, "LOT-PROD-029", 41.00m, (byte)1, new DateTime(2026, 12, 21, 11, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 27, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 31, 10m, 14m, "LOT-PROD-030", 46.00m, (byte)1, new DateTime(2026, 12, 21, 12, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 28, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 32, 16m, 22m, "LOT-PROD-031", 31.00m, (byte)1, new DateTime(2026, 12, 21, 13, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 27, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 33, 29m, 40m, "LOT-PROD-032", 26.50m, (byte)1, new DateTime(2026, 12, 18, 8, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 20, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 34, 160m, 180m, "LOT-PROD-033", 0.42m, (byte)1, new DateTime(2026, 12, 22, 5, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 28, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 35, 135m, 150m, "LOT-PROD-034", 0.45m, (byte)1, new DateTime(2026, 12, 22, 5, 15, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 28, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 36, 60m, 70m, "LOT-PROD-035", 2.30m, (byte)1, new DateTime(2026, 12, 22, 6, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 28, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 37, 82m, 90m, "LOT-PROD-036", 1.85m, (byte)1, new DateTime(2026, 12, 22, 6, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 28, 20, 0, 0, 0, DateTimeKind.Utc), "Producto" },
                    { 38, 72m, 100m, "LOT-INS-002", 8.50m, (byte)1, new DateTime(2026, 11, 25, 9, 15, 0, 0, DateTimeKind.Utc), new DateTime(2027, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 39, 12m, 20m, "LOT-INS-003", 36.00m, (byte)1, new DateTime(2026, 11, 26, 10, 30, 0, 0, DateTimeKind.Utc), new DateTime(2027, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 40, 34m, 50m, "LOT-INS-004", 9.20m, (byte)1, new DateTime(2026, 11, 25, 9, 15, 0, 0, DateTimeKind.Utc), new DateTime(2027, 5, 25, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 41, 18m, 40m, "LOT-INS-005", 6.50m, (byte)1, new DateTime(2026, 11, 26, 10, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 42, 14m, 20m, "LOT-INS-006", 10.50m, (byte)1, new DateTime(2026, 11, 27, 11, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 10, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 43, 31m, 40m, "LOT-INS-007", 7.50m, (byte)1, new DateTime(2026, 11, 28, 8, 45, 0, 0, DateTimeKind.Utc), new DateTime(2027, 11, 28, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 44, 380m, 600m, "LOT-INS-008", 0.90m, (byte)1, new DateTime(2026, 11, 29, 7, 30, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 45, 45m, 60m, "LOT-INS-009", 9.80m, (byte)1, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 46, 22m, 35m, "LOT-INS-010", 28.00m, (byte)1, new DateTime(2026, 12, 2, 10, 15, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 47, 10m, 15m, "LOT-INS-011", 42.00m, (byte)1, new DateTime(2026, 12, 2, 10, 15, 0, 0, DateTimeKind.Utc), new DateTime(2027, 2, 2, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 48, 33m, 45m, "LOT-INS-012", 11.00m, (byte)1, new DateTime(2026, 12, 3, 9, 30, 0, 0, DateTimeKind.Utc), new DateTime(2027, 9, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 49, 21m, 30m, "LOT-INS-013", 12.50m, (byte)1, new DateTime(2026, 12, 3, 9, 30, 0, 0, DateTimeKind.Utc), new DateTime(2027, 8, 3, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 50, 9m, 12m, "LOT-INS-014", 48.00m, (byte)1, new DateTime(2026, 12, 4, 14, 20, 0, 0, DateTimeKind.Utc), new DateTime(2027, 12, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 51, 15m, 20m, "LOT-INS-015", 52.00m, (byte)1, new DateTime(2026, 12, 4, 14, 20, 0, 0, DateTimeKind.Utc), new DateTime(2027, 12, 4, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 52, 29m, 40m, "LOT-INS-016", 18.50m, (byte)1, new DateTime(2026, 12, 5, 11, 10, 0, 0, DateTimeKind.Utc), new DateTime(2027, 9, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 53, 27m, 36m, "LOT-INS-017", 13.00m, (byte)1, new DateTime(2026, 12, 5, 11, 10, 0, 0, DateTimeKind.Utc), new DateTime(2027, 10, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 54, 8m, 12m, "LOT-INS-018", 68.00m, (byte)1, new DateTime(2026, 12, 6, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 7, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 55, 5m, 6m, "LOT-INS-019", 54.00m, (byte)1, new DateTime(2026, 12, 6, 15, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 12, 6, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 56, 9m, 15m, "LOT-INS-020", 24.00m, (byte)1, new DateTime(2026, 12, 7, 8, 20, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 20, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 57, 8m, 10m, "LOT-INS-021", 38.00m, (byte)1, new DateTime(2026, 12, 7, 8, 20, 0, 0, DateTimeKind.Utc), new DateTime(2027, 11, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 58, 8m, 10m, "LOT-INS-022", 22.00m, (byte)1, new DateTime(2026, 12, 7, 8, 20, 0, 0, DateTimeKind.Utc), new DateTime(2027, 12, 7, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 59, 16m, 24m, "LOT-INS-023", 26.00m, (byte)1, new DateTime(2026, 12, 8, 9, 45, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 18, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 60, 22m, 30m, "LOT-INS-024", 23.00m, (byte)1, new DateTime(2026, 12, 8, 9, 45, 0, 0, DateTimeKind.Utc), new DateTime(2027, 6, 8, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 61, 14m, 18m, "LOT-INS-025", 44.00m, (byte)1, new DateTime(2026, 12, 9, 10, 30, 0, 0, DateTimeKind.Utc), new DateTime(2028, 6, 9, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" },
                    { 62, 26m, 35m, "LOT-INS-026", 22.00m, (byte)1, new DateTime(2026, 12, 15, 10, 40, 0, 0, DateTimeKind.Utc), new DateTime(2027, 6, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Insumo" }
                });

            migrationBuilder.UpdateData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 4,
                column: "Direccion",
                value: "Calle 6 de Agosto #313");

            migrationBuilder.UpdateData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Direccion", "Telefono" },
                values: new object[] { "Calle Cochabamba #234", "72912315" });

            migrationBuilder.UpdateData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 6,
                column: "PuntosFidelidad",
                value: 140);

            migrationBuilder.UpdateData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 7,
                column: "PuntosFidelidad",
                value: 280);

            migrationBuilder.UpdateData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 8,
                column: "PuntosFidelidad",
                value: 195);

            migrationBuilder.InsertData(
                table: "Personas",
                columns: new[] { "Id", "ApellidoMat", "ApellidoPat", "CargoRolId", "Direccion", "Discriminator", "DocumentoIdentidad", "Estado", "FechaFin", "FechaInicio", "Nombre", "Personal_PersonaId", "Telefono", "Turno" },
                values: new object[,]
                {
                    { 14, "Ortega", "Soliz", 5, "Calle Corrado #310", "Personal", "71002111", (byte)1, null, new DateOnly(2025, 2, 1), "Valeria", 0, "72914011", "Mañana" },
                    { 15, "Tapia", "Bejarano", 5, "Barrio Fátima #65", "Personal", "71002112", (byte)1, null, new DateOnly(2025, 3, 20), "Andrés", 0, "72914012", "Tarde" }
                });

            migrationBuilder.InsertData(
                table: "Personas",
                columns: new[] { "Id", "ApellidoMat", "ApellidoPat", "Direccion", "Discriminator", "DocumentoIdentidad", "Estado", "Nombre", "NotasPedido", "PersonaId", "PuntosFidelidad", "Telefono" },
                values: new object[,]
                {
                    { 24, "Salinas", "Arce", "Calle La Madrid #210", "Cliente", "82002004", (byte)1, "Ricardo", "Encarga marraquetas calientes a las 7:00", 0, 160, "71821004" },
                    { 25, "Cano", "Subieta", "Barrio Juan XXIII #134", "Cliente", "82002005", (byte)1, "Mónica", "Tortas con poco azúcar para eventos familiares", 0, 210, "71821005" },
                    { 26, "Méndez", "Orozco", "Av. Víctor Paz #680", "Cliente", "82002006", (byte)1, "Alberto", "Pedido diario de pan de molde para cafetería", 0, 420, "71821006" },
                    { 27, "Trigo", "Lema", "Calle Virginio Lema #305", "Cliente", "82002007", (byte)1, "Cecilia", "Cliente frecuente de cuñapés y rosquetes", 0, 175, "71821007" },
                    { 28, "Durán", "Bellido", "Barrio Las Panosas #490", "Cliente", "82002008", (byte)1, "Mauricio", "Retira pan brioche viernes y sábados", 0, 310, "71821008" },
                    { 29, "Roca", "Miranda", "Calle Santa Cruz #119", "Cliente", "82002009", (byte)1, "Fabiola", "Empaque individual para bocaditos de oficina", 0, 125, "71821009" },
                    { 30, "Cossío", "Peñaranda", "Av. Belgrano #820", "Cliente", "82002010", (byte)1, "Gustavo", "Hotel Los Parrales - entrega 6:30 AM", 0, 540, "71821010" },
                    { 31, "Ruiz", "Valdez", "Barrio El Tejar #27", "Cliente", "82002011", (byte)1, "Adriana", "Prefiere empanadas de queso recién salidas", 0, 90, "71821011" },
                    { 32, "Flores", "Ibarra", "Calle Campero #514", "Cliente", "82002012", (byte)1, "Rodrigo", "Compra salteñas para reuniones los lunes", 0, 155, "71821012" },
                    { 33, "Chávez", "Vázquez", "Barrio Tabladita #83", "Cliente", "82002013", (byte)1, "Daniela", "Encarga tortas tres leches con dedicatoria", 0, 230, "71821013" },
                    { 34, "Rivera", "Cortez", "Av. Circunvalación #940", "Cliente", "82002014", (byte)1, "Esteban", "Pedido semanal de baguettes y ciabattas", 0, 295, "71821014" },
                    { 35, "Núñez", "Salazar", "Calle Bolívar #765", "Cliente", "82002015", (byte)1, "Lorena", "Prefiere facturas con crema pastelera", 0, 110, "71821015" },
                    { 36, "Pacheco", "Ávila", "Barrio San Jorge #162", "Cliente", "82002016", (byte)1, "Hugo", "Factura a nombre de Restaurante El Rincón", 0, 390, "71821016" },
                    { 37, "Molina", "Tardío", "Calle Sucre #812", "Cliente", "82002017", (byte)1, "Ximena", "Sin maní ni almendras por alergia familiar", 0, 145, "71821017" },
                    { 38, "Gómez", "Sánchez", "Barrio Fátima #301", "Cliente", "82002018", (byte)1, "Víctor", "Compra pan sarnita y coliza todas las tardes", 0, 130, "71821018" },
                    { 39, "Lozano", "Bautista", "Av. La Banda #140", "Cliente", "82002019", (byte)1, "Carolina", "Colegio La Salle - refrigerios escolares", 0, 460, "71821019" },
                    { 40, "Cabrera", "Jiménez", "Barrio Guadalquivir #58", "Cliente", "82002020", (byte)1, "Óscar", "Lleva pan integral y avena cada dos días", 0, 185, "71821020" },
                    { 41, "Reyes", "Poveda", "Calle 15 de Abril #432", "Cliente", "82002021", (byte)1, "Jimena", "Pedidos de cheesecake los fines de semana", 0, 205, "71821021" },
                    { 42, "Serrudo", "Delgado", "Barrio Abaroa #71", "Cliente", "82002022", (byte)1, "Marco", "Cliente mayorista de pan para hamburguesa", 0, 350, "71821022" },
                    { 43, "Suárez", "Camacho", "Calle General Trigo #295", "Cliente", "82002023", (byte)1, "Tatiana", "Prefiere alfajores en caja de regalo", 0, 115, "71821023" },
                    { 44, "Mealla", "Quinteros", "Barrio San Martín #220", "Cliente", "82002024", (byte)1, "Iván", "Encarga humintas y empanadas blanqueadas", 0, 165, "71821024" },
                    { 45, "Navarro", "Echazú", "Av. Domingo Paz #640", "Cliente", "82002025", (byte)1, "Rosario", "Encargos navideños de panetones artesanales", 0, 270, "71821025" }
                });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descripcion",
                value: "Pan crujiente tradicional de corteza dorada y miga aireada");

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CategoriaId", "Descripcion" },
                values: new object[] { 4, "Pan saludable de harina integral de trigo y fermentación natural" });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3,
                column: "Descripcion",
                value: "Empanada horneada de masa suave rellena con queso chaqueño");

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "CategoriaId", "Descripcion", "Estado", "Nombre", "PrecioVenta" },
                values: new object[,]
                {
                    { 4, 1, "Pan redondo tierno cubierto con queso rallado ligeramente gratinado", (byte)1, "Pan Sarnita", 1.00m },
                    { 5, 1, "Pan cuadrado hojaldrado tradicional de manteca y miga laminada", (byte)1, "Pan Coliza", 1.00m },
                    { 6, 1, "Pan clásico de mesa horneado en piso, ideal para el desayuno diario", (byte)1, "Pan de Batalla", 0.80m },
                    { 7, 1, "Barra francesa de fermentación lenta, corteza crocante y alveolado abierto", (byte)1, "Pan Baguette Artesanal", 8.00m },
                    { 8, 1, "Pan rústico de alta hidratación con aceite vegetal y corteza enharinada", (byte)1, "Pan Ciabatta de Masa Madre", 9.50m }
                });

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 1,
                column: "Direccion",
                value: "Av. Industrial #120, Zona Parque Industrial");

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 2,
                column: "Direccion",
                value: "Calle Comercio #45, Barrio Central");

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 3,
                column: "Direccion",
                value: "Av. Las Américas #890, Zona Mercado Campesino");

            migrationBuilder.InsertData(
                table: "Proveedores",
                columns: new[] { "Id", "Direccion", "Estado", "Nombre", "NombreContacto", "TelefonoContacto" },
                values: new object[,]
                {
                    { 4, "Av. Circunvalación #415, Barrio Fátima", (byte)1, "Ingenio Azucarero Bermejo Distribución", "Roberto Aramayo", "72941012" },
                    { 5, "Carretera a San Lorenzo Km 4", (byte)1, "Avícola San Lorenzo S.R.L.", "María Elena Gutiérrez", "72955820" },
                    { 6, "Av. Víctor Paz Estenssoro #1420", (byte)1, "Molino Harinero La Victoria", "Fernando Quiroga", "71863210" },
                    { 7, "Calle Virginio Lema #618", (byte)1, "Quesería Artesanal El Puente", "Silvia Torrez", "72980415" },
                    { 8, "Av. La Banda #305, Zona El Molino", (byte)1, "Importadora El Trigo Dorado S.R.L.", "Héctor Castellanos", "71890244" },
                    { 9, "Calle General Trigo #740", (byte)1, "Cacao y Chocolates Alto Beni Ltda.", "Patricia Zeballos", "72914780" },
                    { 10, "Av. Panamericana #1120, Barrio Juan XXIII", (byte)1, "Distribuidora de Aceites y Mantecas Sur", "Gonzalo Morales", "71834590" },
                    { 11, "Calle Domingo Paz #512", (byte)1, "Frutos Secos y Especias Los Andes", "Carmen Rosa Claure", "72967123" },
                    { 12, "Av. Integración #230, Barrio San Jorge", (byte)1, "Levaduras y Fermentos del Altiplano", "Marcelo Camacho", "71872319" },
                    { 13, "Av. Belgrano #910, Barrio Las Panosas", (byte)1, "Agencia Lácteos Pil Tarija", "Verónica Salinas", "72933418" },
                    { 14, "Calle 15 de Abril #845", (byte)1, "Apícola y Mieles del Chaco", "Eduardo Baldiviezo", "71849502" },
                    { 15, "Av. Jaime Paz Zamora #1540", (byte)1, "Harinera San Bernardo S.R.L.", "Raúl Antezana", "72971204" },
                    { 16, "Camino a Tolomosa Grande Km 2", (byte)1, "Frutícola del Guadalquivir", "Beatriz Oña", "71856091" },
                    { 17, "Calle Colón #388, Zona Central", (byte)1, "Insumos Pasteleros La Receta S.R.L.", "Daniela Méndez", "72928876" },
                    { 18, "Calle Daniel Campos #920", (byte)1, "Salinas y Condimentos del Sur", "Óscar Velásquez", "71819432" },
                    { 19, "Av. Potosí #670, Barrio Moto Méndez", (byte)1, "Empaques y Cajas Tarija S.R.L.", "Sandra Vilte", "72946311" },
                    { 20, "Comunidad San Andrés, Av. Principal s/n", (byte)1, "Cooperativa Lechera San Andrés", "Javier Portal", "71864728" },
                    { 21, "Av. Froilán Tejerina #485", (byte)1, "Margarinas y Grasas Oriente Ltda.", "Claudia Serrano", "72959014" },
                    { 22, "Calle Alejandro del Carpio #715", (byte)1, "Cereales y Semillas Valle Alto", "Mauricio Lema", "71883105" }
                });

            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 1,
                column: "Indicaciones",
                value: "Amasar 15 min, fermentar 2h y hornear con vapor a 210C");

            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 2,
                column: "Indicaciones",
                value: "Mezclar harinas, fermentar 90 min y hornear a 190C por 25 min");

            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 3,
                column: "Indicaciones",
                value: "Estirar masa, rellenar con queso chaqueño y hornear a 200C");

            migrationBuilder.InsertData(
                table: "Recetas",
                columns: new[] { "Id", "Estado", "Indicaciones", "ProductoId" },
                values: new object[,]
                {
                    { 4, (byte)1, "Bolear masa tierna, cubrir con queso rallado y hornear a 195C", 4 },
                    { 5, (byte)1, "Dar 3 dobleces con manteca, cortar en cuadros y hornear a 200C", 5 },
                    { 6, (byte)1, "Amasar masa firme, reposar 75 min y hornear en piso a 210C", 6 },
                    { 7, (byte)1, "Autólisis 40 min, fermentación fría 12h y hornear a 230C", 7 },
                    { 8, (byte)1, "Masa hidratada al 78%, pliegues cada 30 min y hornear a 225C", 8 },
                    { 9, (byte)1, "Hidratar avena en leche, incorporar miel y hornear a 185C", 9 },
                    { 10, (byte)1, "Amasar integral con nueces tostadas, leudar 1h y hornear a 190C", 10 },
                    { 11, (byte)1, "Amasar con leche y mantequilla, moldear y hornear 35 min a 180C", 11 },
                    { 12, (byte)1, "Amasar integral con miel, fermentar en molde y hornear a 180C", 12 },
                    { 13, (byte)1, "Incorporar mantequilla fría en cubos, pintar huevo y hornear 185C", 13 },
                    { 14, (byte)1, "Empastar con margarina, dar 3 vueltas, enrollar y hornear a 195C", 14 },
                    { 15, (byte)1, "Laminar con mantequilla fría, fermentar 2h y hornear a 200C", 15 },
                    { 16, (byte)1, "Extender brioche, untar canela y azúcar morena, hornear y glasear", 16 },
                    { 17, (byte)1, "Mezclar almidón de yuca y queso fresco, formar y hornear a 210C", 17 },
                    { 18, (byte)1, "Repulgar masa con jigote frío, pintar y hornear 14 min a 220C", 18 },
                    { 19, (byte)1, "Hornear empanadas dulces a 190C y bañar en glaseado blanco", 19 },
                    { 20, (byte)1, "Batir masa con queso y azúcar, hornear en molde 35 min a 185C", 20 },
                    { 21, (byte)1, "Amasar con yemas, hervir brevemente, hornear y glasear al frío", 21 },
                    { 22, (byte)1, "Hornear tapas 10 min a 170C, rellenar dulce de leche y espolvorear", 22 },
                    { 23, (byte)1, "Cremar mantequilla con azúcar morena, añadir avena y hornear 12m", 23 },
                    { 24, (byte)1, "Manguear masa sablee de mantequilla, hornear 11 min y bañar cacao", 24 },
                    { 25, (byte)1, "Batir huevos y azúcar a punto letra, añadir harina y hornear 40m", 25 },
                    { 26, (byte)1, "Hornear bizcochuelo, embeber con leches y decorar con crema batida", 26 },
                    { 27, (byte)1, "Hornear capas de cacao, intercalar chantilly y cubrir chocolate", 27 },
                    { 28, (byte)1, "Hornear torta de cacao, rellenar dulce de leche y bañar ganache", 28 },
                    { 29, (byte)1, "Hornear base sablee, llenar crema, coronar merengue y gratinar", 29 },
                    { 30, (byte)1, "Batir queso crema suave, verter sobre base y hornear baño maría", 30 },
                    { 31, (byte)1, "Armar mini hojaldres y empanaditas de queso, hornear a 200C", 31 },
                    { 32, (byte)1, "Fermentar masa enriquecida en pirotín 4h y hornear a 170C 45m", 32 }
                });

            migrationBuilder.UpdateData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FechaVenta", "Total" },
                values: new object[] { new DateTime(2026, 12, 8, 11, 15, 0, 0, DateTimeKind.Utc), 59.00m });

            migrationBuilder.UpdateData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FechaVenta", "Total" },
                values: new object[] { new DateTime(2026, 12, 8, 14, 30, 0, 0, DateTimeKind.Utc), 34.00m });

            migrationBuilder.UpdateData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FechaVenta", "Total" },
                values: new object[] { new DateTime(2026, 12, 9, 12, 10, 0, 0, DateTimeKind.Utc), 118.00m });

            migrationBuilder.InsertData(
                table: "Ventas",
                columns: new[] { "Id", "ClienteId", "Estado", "FechaVenta", "PersonalId", "Total", "UsuarioId" },
                values: new object[] { 27, 8, (byte)1, new DateTime(2026, 12, 22, 12, 20, 0, 0, DateTimeKind.Utc), 5, 98.00m, "jdelariva" });

            migrationBuilder.InsertData(
                table: "Compras",
                columns: new[] { "Id", "Estado", "FechaCompra", "PersonalId", "ProveedorId", "Total", "UsuarioId" },
                values: new object[,]
                {
                    { 6, (byte)1, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Utc), 1, 6, 1260.0000m, "admin" },
                    { 9, (byte)1, new DateTime(2026, 12, 4, 14, 20, 0, 0, DateTimeKind.Utc), 1, 9, 1616.0000m, "admin" },
                    { 13, (byte)1, new DateTime(2026, 12, 8, 9, 45, 0, 0, DateTimeKind.Utc), 1, 13, 1548.0000m, "admin" },
                    { 15, (byte)1, new DateTime(2026, 12, 10, 8, 50, 0, 0, DateTimeKind.Utc), 1, 15, 1736.0000m, "admin" },
                    { 19, (byte)1, new DateTime(2026, 12, 15, 10, 40, 0, 0, DateTimeKind.Utc), 1, 21, 1310.0000m, "admin" },
                    { 22, (byte)1, new DateTime(2026, 12, 18, 14, 30, 0, 0, DateTimeKind.Utc), 1, 9, 1732.0000m, "admin" }
                });

            migrationBuilder.InsertData(
                table: "DetallesCompra",
                columns: new[] { "Id", "Cantidad", "CompraId", "CostoUnitario", "InsumoId" },
                values: new object[,]
                {
                    { 51, 150.00m, 24, 8.45m, 1 },
                    { 54, 50.00m, 24, 6.70m, 3 }
                });

            migrationBuilder.InsertData(
                table: "Insumos",
                columns: new[] { "Id", "CategoriaId", "Estado", "Nombre", "StockActual", "UnidadMedida" },
                values: new object[,]
                {
                    { 4, 13, (byte)1, "Harina de Trigo 0000", 160, "kg" },
                    { 5, 13, (byte)1, "Harina Integral de Trigo", 95, "kg" },
                    { 6, 13, (byte)1, "Almidón de Yuca", 65, "kg" },
                    { 7, 13, (byte)1, "Avena en Hojuelas", 40, "kg" },
                    { 8, 16, (byte)1, "Levadura Fresca Prensada", 18, "kg" },
                    { 9, 16, (byte)1, "Levadura Seca Instantánea", 14, "kg" },
                    { 10, 16, (byte)1, "Polvo de Hornear", 12, "kg" },
                    { 11, 20, (byte)1, "Sal Yodada Fina", 50, "kg" },
                    { 13, 14, (byte)1, "Leche Entera Fresca", 85, "l" },
                    { 14, 14, (byte)1, "Crema de Leche para Batir", 36, "l" },
                    { 15, 14, (byte)1, "Queso Chaqueño Fresco", 55, "kg" },
                    { 16, 14, (byte)1, "Queso Crema", 24, "kg" },
                    { 17, 14, (byte)1, "Dulce de Leche Repostero", 45, "kg" },
                    { 18, 19, (byte)1, "Manteca Vegetal Hidrogenada", 70, "kg" },
                    { 19, 19, (byte)1, "Margarina para Hojaldre", 42, "kg" },
                    { 20, 19, (byte)1, "Aceite Vegetal Refinado", 60, "l" },
                    { 21, 15, (byte)1, "Azúcar Morena", 50, "kg" },
                    { 22, 15, (byte)1, "Azúcar Impalpable", 38, "kg" },
                    { 23, 15, (byte)1, "Miel de Abeja Pura", 20, "l" },
                    { 24, 17, (byte)1, "Cacao Amargo en Polvo", 16, "kg" },
                    { 25, 17, (byte)1, "Chocolate Cobertura Semiamargo", 28, "kg" },
                    { 26, 20, (byte)1, "Canela Molida", 8, "kg" },
                    { 27, 20, (byte)1, "Esencia de Vainilla", 10, "l" },
                    { 28, 18, (byte)1, "Nueces Peladas", 15, "kg" }
                });

            migrationBuilder.InsertData(
                table: "LotesInsumo",
                columns: new[] { "Id", "DetalleCompraId", "InsumoId", "LoteId" },
                values: new object[,]
                {
                    { 38, 1, 1, 38 },
                    { 39, 2, 2, 39 },
                    { 44, 9, 12, 44 }
                });

            migrationBuilder.InsertData(
                table: "LotesProducto",
                columns: new[] { "Id", "LoteId", "ProductoId" },
                values: new object[,]
                {
                    { 4, 4, 3 },
                    { 5, 5, 4 },
                    { 6, 6, 5 },
                    { 7, 7, 6 },
                    { 8, 8, 7 },
                    { 9, 9, 8 },
                    { 34, 34, 1 },
                    { 35, 35, 4 },
                    { 36, 36, 3 }
                });

            migrationBuilder.InsertData(
                table: "Personas",
                columns: new[] { "Id", "ApellidoMat", "ApellidoPat", "CargoRolId", "Direccion", "Discriminator", "DocumentoIdentidad", "Estado", "FechaFin", "FechaInicio", "Nombre", "Personal_PersonaId", "Telefono", "Turno" },
                values: new object[,]
                {
                    { 9, "Quispe", "Choque", 6, "Barrio La Pampa #118", "Personal", "71002106", (byte)1, null, new DateOnly(2024, 2, 12), "Ramiro", 0, "72914006", "Madrugada" },
                    { 10, "Vaca", "Justiniano", 7, "Calle Madrid #420", "Personal", "71002107", (byte)1, null, new DateOnly(2024, 4, 3), "Paola", 0, "72914007", "Mañana" },
                    { 11, "Peralta", "Guzmán", 9, "Barrio El Molino #87", "Personal", "71002108", (byte)1, null, new DateOnly(2024, 6, 18), "Diego", 0, "72914008", "Madrugada" },
                    { 12, "Ríos", "Alarcón", 8, "Av. Las Américas #512", "Personal", "71002109", (byte)1, null, new DateOnly(2024, 9, 1), "Mariela", 0, "72914009", "Mañana" },
                    { 13, "Cruz", "Mamani", 10, "Barrio Lourdes #204", "Personal", "71002110", (byte)1, null, new DateOnly(2024, 11, 15), "Ernesto", 0, "72914010", "Madrugada" },
                    { 16, "Pinto", "Romero", 11, "Calle Ingavi #550", "Personal", "71002113", (byte)1, null, new DateOnly(2025, 4, 10), "Sofía", 0, "72914013", "Mañana" },
                    { 17, "Arce", "Tejerina", 12, "Barrio Las Panosas #190", "Personal", "71002114", (byte)1, null, new DateOnly(2025, 5, 5), "Camila", 0, "72914014", "Tarde" },
                    { 18, "Vidal", "Herrera", 13, "Barrio San Bernardo #44", "Personal", "71002115", (byte)1, null, new DateOnly(2025, 6, 1), "Lucas", 0, "72914015", "Madrugada" },
                    { 19, "Lara", "Céspedes", 14, "Av. La Paz #730", "Personal", "71002116", (byte)1, null, new DateOnly(2025, 7, 14), "Natalia", 0, "72914016", "Mañana" },
                    { 20, "Siles", "Montaño", 15, "Calle O'Connor #280", "Personal", "71002117", (byte)1, null, new DateOnly(2025, 1, 20), "Gabriel", 0, "72914017", "Completo" },
                    { 21, "Vega", "Zenteno", 16, "Barrio Moto Méndez #91", "Personal", "71002118", (byte)1, null, new DateOnly(2025, 2, 18), "Miguel", 0, "72914018", "Mañana" },
                    { 22, "Navajas", "Paz", 17, "Calle Méndez #415", "Personal", "71002119", (byte)1, null, new DateOnly(2025, 5, 12), "Alejandra", 0, "72914019", "Completo" },
                    { 23, "Galván", "Rojas", 19, "Barrio Senac #308", "Personal", "71002120", (byte)1, null, new DateOnly(2025, 9, 2), "Sebastián", 0, "72914020", "Mañana" }
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "CategoriaId", "Descripcion", "Estado", "Nombre", "PrecioVenta" },
                values: new object[,]
                {
                    { 9, 4, "Bollo suave enriquecido con hojuelas de avena y miel pura de abeja", (byte)1, "Pan de Avena y Miel", 3.50m },
                    { 10, 4, "Pan rústico integral con avena y trozos de nuez tostada", (byte)1, "Pan Multicereal con Nueces", 4.50m },
                    { 11, 9, "Pan lactal rebanado de miga esponjosa para sándwiches y tostadas", (byte)1, "Pan de Molde Blanco", 16.00m },
                    { 12, 9, "Pan de molde alto en fibra elaborado con harina integral y miel", (byte)1, "Pan de Molde Integral", 18.00m },
                    { 13, 9, "Pan tierno enriquecido con mantequilla, leche y huevo", (byte)1, "Pan Brioche de Hamburguesa", 2.50m },
                    { 14, 5, "Factura dulce laminada y pintada con almíbar ligero al salir del horno", (byte)1, "Medialuna de Mantequilla", 4.50m },
                    { 15, 5, "Pieza de masa hojaldrada con 27 capas crujientes y aroma a mantequilla", (byte)1, "Croissant Francés Hojaldrado", 7.00m },
                    { 16, 5, "Espiral de masa brioche con azúcar morena, canela y glaseado de vainilla", (byte)1, "Rollo de Canela Glaseado", 8.50m },
                    { 17, 8, "Bollo horneado de almidón de yuca y abundante queso fresco", (byte)1, "Cuñapé Tradicional", 4.00m },
                    { 18, 8, "Empanada boliviana de masa ligeramente dulce con jigote especiado", (byte)1, "Salteña de Carne Jugosa", 8.00m },
                    { 19, 8, "Empanada típica de Tarija rellena de dulce y cubierta con glaseado blanco", (byte)1, "Empanada Blanqueada Tarijeña", 4.50m },
                    { 20, 8, "Masa tierna de maíz con queso fresco y anís horneada hasta dorar", (byte)1, "Huminta al Horno", 7.50m },
                    { 21, 8, "Rosca crujiente tradicional bañada en merengue blanco seco", (byte)1, "Rosquete Tarijeño Glaseado", 3.50m },
                    { 22, 7, "Dos tapas suaves unidas con dulce de leche repostero y azúcar impalpable", (byte)1, "Alfajor de Dulce de Leche", 5.50m },
                    { 23, 7, "Paquete de 8 galletas artesanales crocantes de avena, azúcar morena y nuez", (byte)1, "Galletas de Avena y Nueces", 12.00m },
                    { 24, 7, "Surtido de masitas finas de mantequilla con detalles de chocolate", (byte)1, "Masitas de Mantequilla (250g)", 15.00m },
                    { 25, 6, "Queque esponjoso de vainilla y mantequilla, ideal para la merienda", (byte)1, "Bizcocho Casero de Vainilla", 28.00m },
                    { 26, 6, "Bizcochuelo embebido en tres leches cubierto con crema batida suave", (byte)1, "Torta Tres Leches Entera", 120.00m },
                    { 27, 6, "Bizcochuelo de cacao relleno de crema chantilly y virutas de chocolate", (byte)1, "Torta Selva Negra", 145.00m },
                    { 28, 6, "Torta húmeda de cacao con doble relleno de dulce de leche y cobertura", (byte)1, "Torta Chocolate y Dulce Leche", 135.00m },
                    { 29, 10, "Base crocante de masa quebrada con crema cítrica y merengue dorado", (byte)1, "Pie de Limón Merengado", 85.00m },
                    { 30, 10, "Tarta suave de queso crema y vainilla sobre base de galleta", (byte)1, "Cheesecake Cremoso al Horno", 95.00m },
                    { 31, 11, "Surtido de mini empanadas de queso, hojaldres y pancitos rellenos", (byte)1, "Bandeja Bocaditos Salados 24u", 65.00m },
                    { 32, 12, "Pan dulce navideño de larga fermentación con mantequilla, miel y nueces", (byte)1, "Panetón Artesanal de Nueces", 55.00m }
                });

            migrationBuilder.InsertData(
                table: "Ventas",
                columns: new[] { "Id", "ClienteId", "Estado", "FechaVenta", "PersonalId", "Total", "UsuarioId" },
                values: new object[,]
                {
                    { 4, 24, (byte)1, new DateTime(2026, 12, 9, 16, 45, 0, 0, DateTimeKind.Utc), 15, 45.00m, "jdelariva" },
                    { 5, 25, (byte)1, new DateTime(2026, 12, 10, 15, 20, 0, 0, DateTimeKind.Utc), 1, 153.00m, "admin" },
                    { 6, 26, (byte)1, new DateTime(2026, 12, 10, 18, 0, 0, 0, DateTimeKind.Utc), 14, 192.00m, "admin" },
                    { 7, 27, (byte)1, new DateTime(2026, 12, 11, 13, 30, 0, 0, DateTimeKind.Utc), 5, 119.00m, "jdelariva" },
                    { 8, 28, (byte)1, new DateTime(2026, 12, 11, 19, 15, 0, 0, DateTimeKind.Utc), 15, 90.00m, "jdelariva" },
                    { 9, 29, (byte)1, new DateTime(2026, 12, 12, 14, 50, 0, 0, DateTimeKind.Utc), 1, 160.00m, "admin" },
                    { 10, 30, (byte)1, new DateTime(2026, 12, 12, 10, 30, 0, 0, DateTimeKind.Utc), 14, 235.00m, "admin" },
                    { 11, 31, (byte)1, new DateTime(2026, 12, 13, 12, 40, 0, 0, DateTimeKind.Utc), 5, 74.00m, "jdelariva" },
                    { 12, 32, (byte)1, new DateTime(2026, 12, 14, 14, 15, 0, 0, DateTimeKind.Utc), 14, 141.00m, "admin" },
                    { 13, 33, (byte)1, new DateTime(2026, 12, 14, 19, 30, 0, 0, DateTimeKind.Utc), 1, 205.00m, "admin" },
                    { 14, 34, (byte)1, new DateTime(2026, 12, 15, 13, 0, 0, 0, DateTimeKind.Utc), 5, 97.00m, "jdelariva" },
                    { 15, 35, (byte)1, new DateTime(2026, 12, 15, 20, 10, 0, 0, DateTimeKind.Utc), 15, 106.50m, "jdelariva" },
                    { 16, 36, (byte)1, new DateTime(2026, 12, 16, 11, 45, 0, 0, DateTimeKind.Utc), 14, 138.00m, "admin" },
                    { 17, 37, (byte)1, new DateTime(2026, 12, 16, 17, 25, 0, 0, DateTimeKind.Utc), 5, 51.00m, "jdelariva" },
                    { 18, 38, (byte)1, new DateTime(2026, 12, 17, 19, 0, 0, 0, DateTimeKind.Utc), 15, 57.00m, "jdelariva" },
                    { 19, 39, (byte)1, new DateTime(2026, 12, 18, 12, 30, 0, 0, DateTimeKind.Utc), 1, 286.00m, "admin" },
                    { 20, 40, (byte)1, new DateTime(2026, 12, 18, 18, 40, 0, 0, DateTimeKind.Utc), 5, 60.00m, "jdelariva" },
                    { 21, 41, (byte)1, new DateTime(2026, 12, 19, 16, 15, 0, 0, DateTimeKind.Utc), 14, 125.00m, "admin" },
                    { 22, 42, (byte)1, new DateTime(2026, 12, 19, 20, 0, 0, 0, DateTimeKind.Utc), 15, 123.00m, "jdelariva" },
                    { 23, 43, (byte)1, new DateTime(2026, 12, 20, 15, 35, 0, 0, DateTimeKind.Utc), 1, 200.00m, "admin" },
                    { 24, 44, (byte)1, new DateTime(2026, 12, 20, 19, 20, 0, 0, DateTimeKind.Utc), 5, 133.00m, "jdelariva" },
                    { 25, 45, (byte)1, new DateTime(2026, 12, 21, 14, 10, 0, 0, DateTimeKind.Utc), 1, 355.00m, "admin" },
                    { 26, 7, (byte)1, new DateTime(2026, 12, 21, 18, 50, 0, 0, DateTimeKind.Utc), 14, 40.00m, "admin" },
                    { 28, 45, (byte)1, new DateTime(2026, 12, 22, 15, 10, 0, 0, DateTimeKind.Utc), 1, 165.00m, "admin" }
                });

            migrationBuilder.InsertData(
                table: "Compras",
                columns: new[] { "Id", "Estado", "FechaCompra", "PersonalId", "ProveedorId", "Total", "UsuarioId" },
                values: new object[,]
                {
                    { 4, (byte)1, new DateTime(2026, 11, 28, 8, 45, 0, 0, DateTimeKind.Utc), 20, 4, 950.0000m, "admin" },
                    { 5, (byte)1, new DateTime(2026, 11, 29, 7, 30, 0, 0, DateTimeKind.Utc), 21, 5, 540.0000m, "admin" },
                    { 7, (byte)1, new DateTime(2026, 12, 2, 10, 15, 0, 0, DateTimeKind.Utc), 20, 7, 1610.0000m, "admin" },
                    { 8, (byte)1, new DateTime(2026, 12, 3, 9, 30, 0, 0, DateTimeKind.Utc), 20, 8, 870.0000m, "admin" },
                    { 10, (byte)1, new DateTime(2026, 12, 5, 11, 10, 0, 0, DateTimeKind.Utc), 20, 10, 1208.0000m, "admin" },
                    { 11, (byte)1, new DateTime(2026, 12, 6, 15, 0, 0, 0, DateTimeKind.Utc), 20, 11, 1140.0000m, "admin" },
                    { 12, (byte)1, new DateTime(2026, 12, 7, 8, 20, 0, 0, DateTimeKind.Utc), 21, 12, 960.0000m, "admin" },
                    { 14, (byte)1, new DateTime(2026, 12, 9, 10, 30, 0, 0, DateTimeKind.Utc), 20, 14, 792.0000m, "admin" },
                    { 16, (byte)1, new DateTime(2026, 12, 11, 14, 10, 0, 0, DateTimeKind.Utc), 20, 17, 664.0000m, "admin" },
                    { 17, (byte)1, new DateTime(2026, 12, 12, 11, 25, 0, 0, DateTimeKind.Utc), 21, 18, 333.0000m, "admin" },
                    { 18, (byte)1, new DateTime(2026, 12, 14, 8, 15, 0, 0, DateTimeKind.Utc), 20, 20, 1712.5000m, "admin" },
                    { 20, (byte)1, new DateTime(2026, 12, 16, 9, 30, 0, 0, DateTimeKind.Utc), 20, 22, 1104.0000m, "admin" },
                    { 21, (byte)1, new DateTime(2026, 12, 17, 7, 45, 0, 0, DateTimeKind.Utc), 21, 5, 633.6000m, "admin" },
                    { 23, (byte)1, new DateTime(2026, 12, 19, 9, 20, 0, 0, DateTimeKind.Utc), 20, 13, 1931.0000m, "admin" }
                });

            migrationBuilder.InsertData(
                table: "DetallesCompra",
                columns: new[] { "Id", "Cantidad", "CompraId", "CostoUnitario", "InsumoId" },
                values: new object[,]
                {
                    { 4, 50.00m, 1, 9.20m, 4 },
                    { 5, 40.00m, 2, 6.50m, 13 },
                    { 6, 20.00m, 3, 10.50m, 22 },
                    { 10, 60.00m, 6, 9.80m, 5 },
                    { 11, 80.00m, 6, 8.40m, 1 },
                    { 16, 12.00m, 9, 48.00m, 24 },
                    { 17, 20.00m, 9, 52.00m, 25 },
                    { 25, 24.00m, 13, 26.00m, 14 },
                    { 26, 30.00m, 13, 23.00m, 17 },
                    { 27, 36.00m, 13, 6.50m, 13 },
                    { 29, 120.00m, 15, 8.40m, 1 },
                    { 30, 80.00m, 15, 9.10m, 4 },
                    { 38, 35.00m, 19, 22.00m, 19 },
                    { 39, 30.00m, 19, 18.00m, 18 },
                    { 44, 16.00m, 22, 51.00m, 25 },
                    { 45, 8.00m, 22, 47.50m, 24 },
                    { 46, 8.00m, 22, 67.00m, 28 },
                    { 52, 70.00m, 24, 9.15m, 4 },
                    { 53, 10.00m, 24, 23.80m, 8 },
                    { 55, 24.00m, 24, 12.80m, 20 },
                    { 56, 15.00m, 24, 21.80m, 19 }
                });

            migrationBuilder.InsertData(
                table: "DetallesVenta",
                columns: new[] { "Id", "Cantidad", "LoteProductoId", "PrecioUnitario", "ProductoId", "Subtotal", "VentaId" },
                values: new object[,]
                {
                    { 4, 4, 4, 5.00m, 3, 20.00m, 1 },
                    { 9, 20, 1, 1.00m, 1, 20.00m, 4 },
                    { 10, 15, 5, 1.00m, 4, 15.00m, 4 },
                    { 11, 10, 6, 1.00m, 5, 10.00m, 4 },
                    { 16, 5, 8, 8.00m, 7, 40.00m, 6 },
                    { 21, 6, 4, 5.00m, 3, 30.00m, 8 },
                    { 24, 40, 1, 1.00m, 1, 40.00m, 10 },
                    { 27, 8, 4, 5.00m, 3, 40.00m, 11 },
                    { 33, 4, 8, 8.00m, 7, 32.00m, 14 },
                    { 34, 4, 9, 9.50m, 8, 38.00m, 14 },
                    { 39, 50, 7, 0.80m, 6, 40.00m, 16 },
                    { 40, 6, 8, 8.00m, 7, 48.00m, 16 },
                    { 42, 6, 2, 2.50m, 2, 15.00m, 17 },
                    { 44, 18, 5, 1.00m, 4, 18.00m, 18 },
                    { 45, 15, 6, 1.00m, 5, 15.00m, 18 },
                    { 47, 20, 4, 5.00m, 3, 100.00m, 19 },
                    { 50, 6, 2, 2.50m, 2, 15.00m, 20 },
                    { 64, 25, 34, 1.00m, 1, 25.00m, 26 },
                    { 65, 15, 35, 1.00m, 4, 15.00m, 26 },
                    { 66, 10, 36, 5.00m, 3, 50.00m, 27 }
                });

            migrationBuilder.InsertData(
                table: "LotesInsumo",
                columns: new[] { "Id", "DetalleCompraId", "InsumoId", "LoteId" },
                values: new object[,]
                {
                    { 40, 4, 4, 40 },
                    { 41, 5, 13, 41 },
                    { 42, 6, 22, 42 },
                    { 43, 8, 21, 43 },
                    { 45, 10, 5, 45 },
                    { 46, 12, 15, 46 },
                    { 47, 13, 16, 47 },
                    { 48, 14, 6, 48 },
                    { 49, 15, 7, 49 },
                    { 50, 16, 24, 50 },
                    { 51, 17, 25, 51 },
                    { 52, 18, 18, 52 },
                    { 53, 19, 20, 53 },
                    { 54, 20, 28, 54 },
                    { 55, 21, 26, 55 },
                    { 56, 22, 8, 56 },
                    { 57, 23, 9, 57 },
                    { 58, 24, 10, 58 },
                    { 59, 25, 14, 59 },
                    { 60, 26, 17, 60 },
                    { 61, 28, 23, 61 },
                    { 62, 38, 19, 62 }
                });

            migrationBuilder.InsertData(
                table: "LotesProducto",
                columns: new[] { "Id", "LoteId", "ProductoId" },
                values: new object[,]
                {
                    { 10, 10, 9 },
                    { 11, 11, 10 },
                    { 12, 12, 11 },
                    { 13, 13, 12 },
                    { 14, 14, 13 },
                    { 15, 15, 14 },
                    { 16, 16, 15 },
                    { 17, 17, 16 },
                    { 18, 18, 17 },
                    { 19, 19, 18 },
                    { 20, 20, 19 },
                    { 21, 21, 20 },
                    { 22, 22, 21 },
                    { 23, 23, 22 },
                    { 24, 24, 23 },
                    { 25, 25, 24 },
                    { 26, 26, 25 },
                    { 27, 27, 26 },
                    { 28, 28, 27 },
                    { 29, 29, 28 },
                    { 30, 30, 29 },
                    { 31, 31, 30 },
                    { 32, 32, 31 },
                    { 33, 33, 32 },
                    { 37, 37, 17 }
                });

            migrationBuilder.InsertData(
                table: "DetallesCompra",
                columns: new[] { "Id", "Cantidad", "CompraId", "CostoUnitario", "InsumoId" },
                values: new object[,]
                {
                    { 7, 100.00m, 4, 6.50m, 3 },
                    { 8, 40.00m, 4, 7.50m, 21 },
                    { 9, 600.00m, 5, 0.90m, 12 },
                    { 12, 35.00m, 7, 28.00m, 15 },
                    { 13, 15.00m, 7, 42.00m, 16 },
                    { 14, 45.00m, 8, 11.00m, 6 },
                    { 15, 30.00m, 8, 12.50m, 7 },
                    { 18, 40.00m, 10, 18.50m, 18 },
                    { 19, 36.00m, 10, 13.00m, 20 },
                    { 20, 12.00m, 11, 68.00m, 28 },
                    { 21, 6.00m, 11, 54.00m, 26 },
                    { 22, 15.00m, 12, 24.00m, 8 },
                    { 23, 10.00m, 12, 38.00m, 9 },
                    { 24, 10.00m, 12, 22.00m, 10 },
                    { 28, 18.00m, 14, 44.00m, 23 },
                    { 31, 8.00m, 16, 35.00m, 27 },
                    { 32, 25.00m, 16, 10.20m, 22 },
                    { 33, 6.00m, 16, 21.50m, 10 },
                    { 34, 50.00m, 17, 2.50m, 11 },
                    { 35, 4.00m, 17, 52.00m, 26 },
                    { 36, 25.00m, 18, 35.50m, 2 },
                    { 37, 30.00m, 18, 27.50m, 15 },
                    { 40, 50.00m, 20, 9.60m, 5 },
                    { 41, 25.00m, 20, 12.00m, 7 },
                    { 42, 30.00m, 20, 10.80m, 6 },
                    { 43, 720.00m, 21, 0.88m, 12 },
                    { 47, 20.00m, 23, 26.00m, 14 },
                    { 48, 14.00m, 23, 41.50m, 16 },
                    { 49, 25.00m, 23, 22.80m, 17 },
                    { 50, 40.00m, 23, 6.50m, 13 }
                });

            migrationBuilder.InsertData(
                table: "DetallesVenta",
                columns: new[] { "Id", "Cantidad", "LoteProductoId", "PrecioUnitario", "ProductoId", "Subtotal", "VentaId" },
                values: new object[,]
                {
                    { 5, 6, 15, 4.50m, 14, 27.00m, 1 },
                    { 6, 4, 10, 3.50m, 9, 14.00m, 2 },
                    { 7, 3, 12, 16.00m, 11, 48.00m, 3 },
                    { 8, 10, 18, 4.00m, 17, 40.00m, 3 },
                    { 12, 1, 27, 120.00m, 26, 120.00m, 5 },
                    { 13, 6, 23, 5.50m, 22, 33.00m, 5 },
                    { 14, 5, 12, 16.00m, 11, 80.00m, 6 },
                    { 15, 4, 13, 18.00m, 12, 72.00m, 6 },
                    { 17, 12, 18, 4.00m, 17, 48.00m, 7 },
                    { 18, 10, 22, 3.50m, 21, 35.00m, 7 },
                    { 19, 8, 20, 4.50m, 19, 36.00m, 7 },
                    { 20, 24, 14, 2.50m, 13, 60.00m, 8 },
                    { 22, 2, 32, 65.00m, 31, 130.00m, 9 },
                    { 23, 2, 25, 15.00m, 24, 30.00m, 9 },
                    { 25, 20, 15, 4.50m, 14, 90.00m, 10 },
                    { 26, 15, 16, 7.00m, 15, 105.00m, 10 },
                    { 28, 4, 17, 8.50m, 16, 34.00m, 11 },
                    { 29, 12, 19, 8.00m, 18, 96.00m, 12 },
                    { 30, 6, 21, 7.50m, 20, 45.00m, 12 },
                    { 31, 1, 27, 120.00m, 26, 120.00m, 13 },
                    { 32, 1, 30, 85.00m, 29, 85.00m, 13 },
                    { 35, 6, 11, 4.50m, 10, 27.00m, 14 },
                    { 36, 8, 15, 4.50m, 14, 36.00m, 15 },
                    { 37, 5, 17, 8.50m, 16, 42.50m, 15 },
                    { 38, 1, 26, 28.00m, 25, 28.00m, 15 },
                    { 41, 20, 14, 2.50m, 13, 50.00m, 16 },
                    { 43, 2, 13, 18.00m, 12, 36.00m, 17 },
                    { 46, 6, 18, 4.00m, 17, 24.00m, 18 },
                    { 48, 15, 19, 8.00m, 18, 120.00m, 19 },
                    { 49, 12, 23, 5.50m, 22, 66.00m, 19 },
                    { 51, 6, 10, 3.50m, 9, 21.00m, 20 },
                    { 52, 2, 24, 12.00m, 23, 24.00m, 20 },
                    { 53, 1, 31, 95.00m, 30, 95.00m, 21 },
                    { 54, 2, 25, 15.00m, 24, 30.00m, 21 },
                    { 55, 30, 14, 2.50m, 13, 75.00m, 22 },
                    { 56, 3, 12, 16.00m, 11, 48.00m, 22 },
                    { 57, 10, 23, 5.50m, 22, 55.00m, 23 },
                    { 58, 1, 28, 145.00m, 27, 145.00m, 23 },
                    { 59, 10, 20, 4.50m, 19, 45.00m, 24 },
                    { 60, 8, 21, 7.50m, 20, 60.00m, 24 },
                    { 61, 8, 22, 3.50m, 21, 28.00m, 24 },
                    { 62, 4, 33, 55.00m, 32, 220.00m, 25 },
                    { 63, 1, 29, 135.00m, 28, 135.00m, 25 },
                    { 67, 12, 37, 4.00m, 17, 48.00m, 27 },
                    { 68, 3, 33, 55.00m, 32, 165.00m, 28 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.UpdateData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descripcion",
                value: "Control total del sistema y finanzas");

            migrationBuilder.UpdateData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "Descripcion",
                value: "Encargado de producción, recetas y lotes");

            migrationBuilder.UpdateData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 3,
                column: "Descripcion",
                value: "lo que hace sistemas");

            migrationBuilder.UpdateData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 4,
                column: "Descripcion",
                value: "Los panas de recursos humanos");

            migrationBuilder.UpdateData(
                table: "CargoRoles",
                keyColumn: "Id",
                keyValue: 5,
                column: "Descripcion",
                value: "Atención al cliente y registro de ventas");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descripcion",
                value: "Panes horneados diariamente");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 2,
                column: "Descripcion",
                value: "Tortas, empanadas y facturas");

            migrationBuilder.UpdateData(
                table: "Categorias",
                keyColumn: "Id",
                keyValue: 3,
                column: "Descripcion",
                value: "Materia prima para producción");

            migrationBuilder.UpdateData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FechaCompra", "Total" },
                values: new object[] { new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), 450.00m });

            migrationBuilder.UpdateData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FechaCompra", "Total" },
                values: new object[] { new DateTime(2026, 12, 2, 11, 30, 0, 0, DateTimeKind.Utc), 320.00m });

            migrationBuilder.UpdateData(
                table: "Compras",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FechaCompra", "Total" },
                values: new object[] { new DateTime(2026, 12, 3, 9, 15, 0, 0, DateTimeKind.Utc), 280.00m });

            migrationBuilder.UpdateData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cantidad", "CostoUnitario" },
                values: new object[] { 50.00m, 9.00m });

            migrationBuilder.UpdateData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cantidad", "CostoUnitario" },
                values: new object[] { 10.00m, 32.00m });

            migrationBuilder.UpdateData(
                table: "DetallesCompra",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Cantidad", "CostoUnitario" },
                values: new object[] { 40.00m, 7.00m });

            migrationBuilder.UpdateData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 2,
                column: "CantidadRequerida",
                value: 0.60m);

            migrationBuilder.UpdateData(
                table: "DetallesReceta",
                keyColumn: "Id",
                keyValue: 3,
                column: "CantidadRequerida",
                value: 0.15m);

            migrationBuilder.UpdateData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Cantidad", "Subtotal" },
                values: new object[] { 10, 10.00m });

            migrationBuilder.UpdateData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Cantidad", "Subtotal" },
                values: new object[] { 10, 25.00m });

            migrationBuilder.UpdateData(
                table: "DetallesVenta",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Cantidad", "LoteProductoId", "Subtotal" },
                values: new object[] { 3, 3, 15.00m });

            migrationBuilder.UpdateData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CategoriaId", "StockActual" },
                values: new object[] { 3, 150 });

            migrationBuilder.UpdateData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CategoriaId", "StockActual" },
                values: new object[] { 3, 40 });

            migrationBuilder.UpdateData(
                table: "Insumos",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CategoriaId", "StockActual" },
                values: new object[] { 3, 80 });

            migrationBuilder.UpdateData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CantidadActual", "CantidadInicial", "CostoUnitario", "FechaProduccion", "FechaVencimiento" },
                values: new object[] { 80.00m, 100.00m, 0.45m, new DateTime(2026, 12, 8, 6, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 11, 6, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CantidadActual", "CantidadInicial", "CostoUnitario", "FechaProduccion", "FechaVencimiento" },
                values: new object[] { 40.00m, 50.00m, 1.20m, new DateTime(2026, 12, 8, 6, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 12, 12, 6, 30, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CantidadActual", "CantidadInicial", "CostoUnitario", "FechaProduccion", "FechaVencimiento" },
                values: new object[] { 45.00m, 50.00m, 9.00m, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 6, 1, 10, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 4,
                column: "Direccion",
                value: "Calle 6 de agosto #313");

            migrationBuilder.UpdateData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Direccion", "Telefono" },
                values: new object[] { "Calle 'Por alla' #23", "729123153" });

            migrationBuilder.UpdateData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 6,
                column: "PuntosFidelidad",
                value: 120);

            migrationBuilder.UpdateData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 7,
                column: "PuntosFidelidad",
                value: 250);

            migrationBuilder.UpdateData(
                table: "Personas",
                keyColumn: "Id",
                keyValue: 8,
                column: "PuntosFidelidad",
                value: 85);

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1,
                column: "Descripcion",
                value: "Pan crujiente tradicional");

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CategoriaId", "Descripcion" },
                values: new object[] { 1, "Pan saludable de harina integral" });

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3,
                column: "Descripcion",
                value: "Empanada horneada rellena de queso");

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 1,
                column: "Direccion",
                value: "Av. Industrial #120");

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 2,
                column: "Direccion",
                value: "Calle Comercio #45");

            migrationBuilder.UpdateData(
                table: "Proveedores",
                keyColumn: "Id",
                keyValue: 3,
                column: "Direccion",
                value: "Av. Las Américas #890");

            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 1,
                column: "Indicaciones",
                value: "Amasar 15 min, fermentar 2h y hornear a 200C");

            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 2,
                column: "Indicaciones",
                value: "Mezclar secos, reposar 1h y hornear a 190C");

            migrationBuilder.UpdateData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 3,
                column: "Indicaciones",
                value: "Estirar masa, rellenar con queso y hornear 20 min");

            migrationBuilder.UpdateData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FechaVenta", "Total" },
                values: new object[] { new DateTime(2026, 12, 8, 14, 0, 0, 0, DateTimeKind.Utc), 10.00m });

            migrationBuilder.UpdateData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FechaVenta", "Total" },
                values: new object[] { new DateTime(2026, 12, 8, 15, 30, 0, 0, DateTimeKind.Utc), 25.00m });

            migrationBuilder.UpdateData(
                table: "Ventas",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "FechaVenta", "Total" },
                values: new object[] { new DateTime(2026, 12, 8, 16, 45, 0, 0, DateTimeKind.Utc), 15.00m });
        }
    }
}
