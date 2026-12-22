using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PanaderiaLosSauces.Migrations
{
    /// <inheritdoc />
    public partial class VentaSinLote : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesVenta_LotesProducto_LoteProductoId",
                table: "DetallesVenta");

            migrationBuilder.AlterColumn<int>(
                name: "LoteProductoId",
                table: "DetallesVenta",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesVenta_LotesProducto_LoteProductoId",
                table: "DetallesVenta",
                column: "LoteProductoId",
                principalTable: "LotesProducto",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetallesVenta_LotesProducto_LoteProductoId",
                table: "DetallesVenta");

            migrationBuilder.AlterColumn<int>(
                name: "LoteProductoId",
                table: "DetallesVenta",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DetallesVenta_LotesProducto_LoteProductoId",
                table: "DetallesVenta",
                column: "LoteProductoId",
                principalTable: "LotesProducto",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
