using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitiaDataseeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "Rating",
                table: "Movies",
                type: "float",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real");

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Rating", "ReleaseDate", "Title" },
                values: new object[,]
                {
                    { 1, 4.5, new DateTime(2026, 12, 16, 10, 27, 50, 833, DateTimeKind.Local).AddTicks(7712), " Movie 1" },
                    { 2, 2.5, new DateTime(2026, 12, 16, 10, 27, 50, 833, DateTimeKind.Local).AddTicks(7735), " Movie 1" },
                    { 3, 3.5, new DateTime(2026, 12, 16, 10, 27, 50, 833, DateTimeKind.Local).AddTicks(7737), " Movie 3" },
                    { 4, 4.5, new DateTime(2026, 12, 16, 10, 27, 50, 833, DateTimeKind.Local).AddTicks(7739), " Movie 4" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.AlterColumn<float>(
                name: "Rating",
                table: "Movies",
                type: "real",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");
        }
    }
}
