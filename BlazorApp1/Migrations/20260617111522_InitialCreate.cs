using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Brand = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Mileage = table.Column<int>(type: "int", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FuelType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cars", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Cars",
                columns: new[] { "Id", "Brand", "Color", "Description", "FuelType", "Mileage", "Model", "Price", "Year" },
                values: new object[,]
                {
                    { 1, "Toyota", "Biały", "Jeden właściciel, serwisowany w ASO", "Benzyna", 45000, "Corolla", 75000m, 2020 },
                    { 2, "BMW", "Czarny", "Pełne wyposażenie, skórzana tapicerka", "Diesel", 60000, "3 Series", 120000m, 2019 },
                    { 3, "Volkswagen", "Srebrny", "Bezwypadkowy", "Benzyna", 30000, "Golf", 89000m, 2021 },
                    { 4, "Audi", "Grafitowy", "Regularnie serwisowany", "Diesel", 95000, "A4", 98000m, 2018 },
                    { 5, "Tesla", "Czerwony", "Long Range, Autopilot", "Elektryczny", 15000, "Model 3", 210000m, 2022 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cars");
        }
    }
}
