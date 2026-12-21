using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PanaderiaLosSauces.Migrations
{
    /// <inheritdoc />
    public partial class RelacionLotesInsumoProducto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Lotes" DROP CONSTRAINT IF EXISTS "FK_Lotes_Insumos_InsumoId";
                ALTER TABLE "Lotes" DROP CONSTRAINT IF EXISTS "FK_Lotes_Productos_ProductoId";
                DROP INDEX IF EXISTS "IX_Lotes_InsumoId";
                DROP INDEX IF EXISTS "IX_Lotes_ProductoId";
                ALTER TABLE "Lotes" DROP COLUMN IF EXISTS "InsumoId";
                ALTER TABLE "Lotes" DROP COLUMN IF EXISTS "ProductoId";
                ALTER TABLE "LotesProducto"
                    ADD COLUMN IF NOT EXISTS "LoteId" integer NOT NULL DEFAULT 0;
                ALTER TABLE "LotesInsumo"
                    ADD COLUMN IF NOT EXISTS "LoteId" integer NOT NULL DEFAULT 0;
                """);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.Sql("""
                UPDATE "LotesProducto"
                SET "LoteId" = "Id";

                UPDATE "LotesInsumo"
                SET "LoteId" = "Id";

                DELETE FROM "LotesProducto" AS loteProducto
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM "Lotes" AS lote
                    WHERE lote."Id" = loteProducto."LoteId"
                      AND lote."TipoLote" = 'Producto'
                );

                DELETE FROM "LotesInsumo" AS loteInsumo
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM "Lotes" AS lote
                    WHERE lote."Id" = loteInsumo."LoteId"
                      AND lote."TipoLote" = 'Insumo'
                );
                """);

            migrationBuilder.UpdateData(
                table: "LotesInsumo",
                keyColumn: "Id",
                keyValue: 3,
                column: "LoteId",
                value: 3);

            migrationBuilder.UpdateData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 1,
                column: "LoteId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "LotesProducto",
                keyColumn: "Id",
                keyValue: 2,
                column: "LoteId",
                value: 2);

            migrationBuilder.Sql("""
                CREATE UNIQUE INDEX IF NOT EXISTS "IX_LotesProducto_LoteId"
                    ON "LotesProducto" ("LoteId");
                CREATE UNIQUE INDEX IF NOT EXISTS "IX_LotesInsumo_LoteId"
                    ON "LotesInsumo" ("LoteId");

                DO $$
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1 FROM pg_constraint
                        WHERE conname = 'FK_LotesInsumo_Lotes_LoteId'
                          AND conrelid = '"LotesInsumo"'::regclass
                    ) THEN
                        ALTER TABLE "LotesInsumo"
                            ADD CONSTRAINT "FK_LotesInsumo_Lotes_LoteId"
                            FOREIGN KEY ("LoteId") REFERENCES "Lotes" ("Id") ON DELETE CASCADE;
                    END IF;

                    IF NOT EXISTS (
                        SELECT 1 FROM pg_constraint
                        WHERE conname = 'FK_LotesProducto_Lotes_LoteId'
                          AND conrelid = '"LotesProducto"'::regclass
                    ) THEN
                        ALTER TABLE "LotesProducto"
                            ADD CONSTRAINT "FK_LotesProducto_Lotes_LoteId"
                            FOREIGN KEY ("LoteId") REFERENCES "Lotes" ("Id") ON DELETE CASCADE;
                    END IF;
                END $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LotesInsumo_Lotes_LoteId",
                table: "LotesInsumo");

            migrationBuilder.DropForeignKey(
                name: "FK_LotesProducto_Lotes_LoteId",
                table: "LotesProducto");

            migrationBuilder.DropIndex(
                name: "IX_LotesProducto_LoteId",
                table: "LotesProducto");

            migrationBuilder.DropIndex(
                name: "IX_LotesInsumo_LoteId",
                table: "LotesInsumo");

            migrationBuilder.DropColumn(
                name: "LoteId",
                table: "LotesProducto");

            migrationBuilder.DropColumn(
                name: "LoteId",
                table: "LotesInsumo");

            migrationBuilder.AddColumn<int>(
                name: "InsumoId",
                table: "Lotes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductoId",
                table: "Lotes",
                type: "integer",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "InsumoId", "ProductoId" },
                values: new object[] { null, 1 });

            migrationBuilder.UpdateData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "InsumoId", "ProductoId" },
                values: new object[] { null, 2 });

            migrationBuilder.UpdateData(
                table: "Lotes",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "InsumoId", "ProductoId" },
                values: new object[] { 3, null });

            migrationBuilder.InsertData(
                table: "LotesInsumo",
                columns: new[] { "Id", "DetalleCompraId", "InsumoId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 2 }
                });

            migrationBuilder.InsertData(
                table: "LotesProducto",
                columns: new[] { "Id", "ProductoId" },
                values: new object[] { 3, 3 });

            migrationBuilder.CreateIndex(
                name: "IX_Lotes_InsumoId",
                table: "Lotes",
                column: "InsumoId");

            migrationBuilder.CreateIndex(
                name: "IX_Lotes_ProductoId",
                table: "Lotes",
                column: "ProductoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lotes_Insumos_InsumoId",
                table: "Lotes",
                column: "InsumoId",
                principalTable: "Insumos",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Lotes_Productos_ProductoId",
                table: "Lotes",
                column: "ProductoId",
                principalTable: "Productos",
                principalColumn: "Id");
        }
    }
}
