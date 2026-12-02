using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shelter_Hervas.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAnimalDetailsAndImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Care",
                table: "Animal",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Animal",
                type: "varchar(2000)",
                maxLength: 2000,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Image",
                table: "Animal",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Intro",
                table: "Animal",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Animal",
                type: "varchar(250)",
                maxLength: 250,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Animal",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Animal",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Care", "Description", "Image", "Intro", "Location", "Type" },
                values: new object[] { null, null, null, null, null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Care",
                table: "Animal");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Animal");

            migrationBuilder.DropColumn(
                name: "Image",
                table: "Animal");

            migrationBuilder.DropColumn(
                name: "Intro",
                table: "Animal");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Animal");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Animal");
        }
    }
}
