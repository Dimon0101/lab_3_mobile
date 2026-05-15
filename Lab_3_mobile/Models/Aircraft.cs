using System.ComponentModel.DataAnnotations;

namespace Lab_3_mobile.Models;

public class Aircraft
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Model { get; set; } = string.Empty;          // Модель

    [Required]
    [MaxLength(100)]
    public string Manufacturer { get; set; } = string.Empty;   // Виробник

    [Required]
    [Range(1, 1000)]
    public int PassengerCapacity { get; set; }                 // Місткість (пасажирів)

    [Required]
    [Range(100, 20000)]
    public int RangeKm { get; set; }                           // Дальність польоту (км)

    [Required]
    [Range(1900, 2100)]
    public int YearOfManufacture { get; set; }                 // Рік виробництва

    [Required]
    [MaxLength(20)]
    public string RegistrationNumber { get; set; } = string.Empty; // Реєстраційний номер

    [Required]
    public AircraftStatus Status { get; set; } = AircraftStatus.Active; // Статус
}

public enum AircraftStatus
{
    Active,        // Активний
    Maintenance,   // На обслуговуванні
    Retired        // Виведений з експлуатації
}
