using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PanaderiaLosSauces.Migrations
{
    /// <inheritdoc />
    public partial class ActualizacionClavesCuentas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cuentas",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9");

            migrationBuilder.UpdateData(
                table: "Cuentas",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "14ce7ffc6dd4084768104eea507d37b3f99601b0cbe6a55517f799208fe87c4f");

            migrationBuilder.UpdateData(
                table: "Cuentas",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "1ed4353e845e2e537e017c0fac3a0d402d231809b7989e90da15191c1148a93f");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Cuentas",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "HASH_ADMIN_123");

            migrationBuilder.UpdateData(
                table: "Cuentas",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "HASH_PANADERO_123");

            migrationBuilder.UpdateData(
                table: "Cuentas",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "HASH_CAJERO_123");
        }
    }
}
