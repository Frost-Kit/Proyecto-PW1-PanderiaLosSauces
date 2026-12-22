using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PanaderiaLosSauces.Migrations
{
    /// <inheritdoc />
    public partial class LoteProductoStockFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StockActual",
                table: "Productos");

            migrationBuilder.CreateIndex(
                name: "IX_LotesProducto_ProductoId",
                table: "LotesProducto",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_LotesInsumo_InsumoId",
                table: "LotesInsumo",
                column: "InsumoId");

            migrationBuilder.AddForeignKey(
                name: "FK_LotesInsumo_Insumos_InsumoId",
                table: "LotesInsumo",
                column: "InsumoId",
                principalTable: "Insumos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LotesProducto_Productos_ProductoId",
                table: "LotesProducto",
                column: "ProductoId",
                principalTable: "Productos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LotesInsumo_Insumos_InsumoId",
                table: "LotesInsumo");

            migrationBuilder.DropForeignKey(
                name: "FK_LotesProducto_Productos_ProductoId",
                table: "LotesProducto");

            migrationBuilder.DropIndex(
                name: "IX_LotesProducto_ProductoId",
                table: "LotesProducto");

            migrationBuilder.DropIndex(
                name: "IX_LotesInsumo_InsumoId",
                table: "LotesInsumo");

            migrationBuilder.AddColumn<int>(
                name: "StockActual",
                table: "Productos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1,
                column: "StockActual",
                value: 100);

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2,
                column: "StockActual",
                value: 50);

            migrationBuilder.UpdateData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3,
                column: "StockActual",
                value: 40);
        }
    }
}
