using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lab_3_mobile.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Aircrafts",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Model = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Manufacturer = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                PassengerCapacity = table.Column<int>(type: "INTEGER", nullable: false),
                RangeKm = table.Column<int>(type: "INTEGER", nullable: false),
                YearOfManufacture = table.Column<int>(type: "INTEGER", nullable: false),
                RegistrationNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                Status = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Aircrafts", x => x.Id);
            });

        // Seed data
        migrationBuilder.InsertData(
            table: "Aircrafts",
            columns: new[] { "Id", "Manufacturer", "Model", "PassengerCapacity", "RangeKm", "RegistrationNumber", "Status", "YearOfManufacture" },
            values: new object[,]
            {
                { 1, "Boeing", "Boeing 737-800", 189, 5765, "UR-PSA", 0, 2018 },
                { 2, "Airbus", "Airbus A320neo", 165, 6300, "UR-WRK", 0, 2020 },
                { 3, "Антонов", "Antonov An-148", 75, 3500, "UR-NTK", 1, 2010 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Aircrafts");
    }
}
