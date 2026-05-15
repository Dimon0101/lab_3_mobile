using Lab_3_mobile.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab_3_mobile.Data;

public class AirlineDbContext : DbContext
{
    public DbSet<Aircraft> Aircrafts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "airline.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed початкових даних
        modelBuilder.Entity<Aircraft>().HasData(
            new Aircraft
            {
                Id = 1,
                Model = "Boeing 737-800",
                Manufacturer = "Boeing",
                PassengerCapacity = 189,
                RangeKm = 5765,
                YearOfManufacture = 2018,
                RegistrationNumber = "UR-PSA",
                Status = AircraftStatus.Active
            },
            new Aircraft
            {
                Id = 2,
                Model = "Airbus A320neo",
                Manufacturer = "Airbus",
                PassengerCapacity = 165,
                RangeKm = 6300,
                YearOfManufacture = 2020,
                RegistrationNumber = "UR-WRK",
                Status = AircraftStatus.Active
            },
            new Aircraft
            {
                Id = 3,
                Model = "Antonov An-148",
                Manufacturer = "Антонов",
                PassengerCapacity = 75,
                RangeKm = 3500,
                YearOfManufacture = 2010,
                RegistrationNumber = "UR-NTK",
                Status = AircraftStatus.Maintenance
            }
        );
    }
}
