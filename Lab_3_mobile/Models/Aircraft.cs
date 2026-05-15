using System.ComponentModel.DataAnnotations;

namespace Lab_3_mobile.Models;

public class Aircraft
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Model { get; set; } = string.Empty; 

    [Required]
    [MaxLength(100)]
    public string Manufacturer { get; set; } = string.Empty;

    [Required]
    [Range(1, 1000)]
    public int PassengerCapacity { get; set; }

    [Required]
    [Range(100, 20000)]
    public int RangeKm { get; set; } 

    [Required]
    [Range(1900, 2100)]
    public int YearOfManufacture { get; set; } 

    [Required]
    [MaxLength(20)]
    public string RegistrationNumber { get; set; } = string.Empty;

    [Required]
    public AircraftStatus Status { get; set; } = AircraftStatus.Active; 
}

public enum AircraftStatus
{
    Active, 
    Maintenance,  
    Retired    
}
