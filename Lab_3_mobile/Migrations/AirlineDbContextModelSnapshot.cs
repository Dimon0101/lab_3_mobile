using Lab_3_mobile.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace Lab_3_mobile.Migrations;

[DbContext(typeof(AirlineDbContext))]
partial class AirlineDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "9.0.0");

        modelBuilder.Entity("Lab_3_mobile.Models.Aircraft", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd()
                .HasColumnType("INTEGER");
            b.Property<string>("Manufacturer").IsRequired()
                .HasMaxLength(100).HasColumnType("TEXT");
            b.Property<string>("Model").IsRequired()
                .HasMaxLength(100).HasColumnType("TEXT");
            b.Property<int>("PassengerCapacity").HasColumnType("INTEGER");
            b.Property<int>("RangeKm").HasColumnType("INTEGER");
            b.Property<string>("RegistrationNumber").IsRequired()
                .HasMaxLength(20).HasColumnType("TEXT");
            b.Property<int>("Status").HasColumnType("INTEGER");
            b.Property<int>("YearOfManufacture").HasColumnType("INTEGER");
            b.HasKey("Id");
            b.ToTable("Aircrafts");

            b.HasData(
                new { Id = 1, Manufacturer = "Boeing", Model = "Boeing 737-800",
                      PassengerCapacity = 189, RangeKm = 5765, RegistrationNumber = "UR-PSA",
                      Status = 0, YearOfManufacture = 2018 },
                new { Id = 2, Manufacturer = "Airbus", Model = "Airbus A320neo",
                      PassengerCapacity = 165, RangeKm = 6300, RegistrationNumber = "UR-WRK",
                      Status = 0, YearOfManufacture = 2020 },
                new { Id = 3, Manufacturer = "Антонов", Model = "Antonov An-148",
                      PassengerCapacity = 75, RangeKm = 3500, RegistrationNumber = "UR-NTK",
                      Status = 1, YearOfManufacture = 2010 });
        });
#pragma warning restore 612, 618
    }
}
