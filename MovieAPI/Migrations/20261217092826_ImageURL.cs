using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieAPI.Migrations
{
    /// <inheritdoc />
    public partial class ImageURL : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageURL",
                table: "Movies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ImageURL", "ReleaseDate", "Title" },
                values: new object[] { "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTwIBD4v3-aa6rNJ69KaaLp--xlx2lrM91ffX2Z5vvZU2Tglde2TOHSuWs&s=10", new DateTime(2026, 12, 17, 15, 28, 25, 313, DateTimeKind.Local).AddTicks(9210), "Inesteller" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ImageURL", "ReleaseDate", "Title" },
                values: new object[] { "https://image.tmdb.org/t/p/original/jSziioSwPVrOy9Yow3XhWIBDjq1.jpg", new DateTime(2026, 12, 17, 15, 28, 25, 313, DateTimeKind.Local).AddTicks(9224), "Fight Club" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ImageURL", "ReleaseDate", "Title" },
                values: new object[] { "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRe9pV-De1DIX3NoGsIcOwhSttTp1Y59ri6bBDsnfJrSV2vmy_SJLi-A4o&s=10", new DateTime(2026, 12, 17, 15, 28, 25, 313, DateTimeKind.Local).AddTicks(9226), "The Matrix" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ImageURL", "ReleaseDate", "Title" },
                values: new object[] { "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSxY15VO2DGSxS9p-W24SlqJsU8-AnaALIrrUFH8jDDNg&s=10", new DateTime(2026, 12, 17, 15, 28, 25, 313, DateTimeKind.Local).AddTicks(9228), "Ninja Assassin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageURL",
                table: "Movies");

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ReleaseDate", "Title" },
                values: new object[] { new DateTime(2026, 12, 16, 10, 27, 50, 833, DateTimeKind.Local).AddTicks(7712), " Movie 1" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ReleaseDate", "Title" },
                values: new object[] { new DateTime(2026, 12, 16, 10, 27, 50, 833, DateTimeKind.Local).AddTicks(7735), " Movie 1" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ReleaseDate", "Title" },
                values: new object[] { new DateTime(2026, 12, 16, 10, 27, 50, 833, DateTimeKind.Local).AddTicks(7737), " Movie 3" });

            migrationBuilder.UpdateData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ReleaseDate", "Title" },
                values: new object[] { new DateTime(2026, 12, 16, 10, 27, 50, 833, DateTimeKind.Local).AddTicks(7739), " Movie 4" });
        }
    }
}
