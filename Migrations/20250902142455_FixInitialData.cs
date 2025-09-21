using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgenciaViagensApp.Migrations
{
    /// <inheritdoc />
    public partial class FixInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Transportes",
                keyColumn: "Id",
                keyValue: 1,
                column: "DataCadastro",
                value: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Transportes",
                keyColumn: "Id",
                keyValue: 2,
                column: "DataCadastro",
                value: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Transportes",
                keyColumn: "Id",
                keyValue: 3,
                column: "DataCadastro",
                value: new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Transportes",
                keyColumn: "Id",
                keyValue: 1,
                column: "DataCadastro",
                value: new DateTime(2025, 9, 2, 10, 24, 17, 588, DateTimeKind.Local).AddTicks(5197));

            migrationBuilder.UpdateData(
                table: "Transportes",
                keyColumn: "Id",
                keyValue: 2,
                column: "DataCadastro",
                value: new DateTime(2025, 9, 2, 10, 24, 17, 588, DateTimeKind.Local).AddTicks(5501));

            migrationBuilder.UpdateData(
                table: "Transportes",
                keyColumn: "Id",
                keyValue: 3,
                column: "DataCadastro",
                value: new DateTime(2025, 9, 2, 10, 24, 17, 588, DateTimeKind.Local).AddTicks(5509));
        }
    }
}
