namespace VehicleService.Models;

public class Vehicle
{
    public int VehicleId { get; set; }

    public string LicensePlate { get; set; } = string.Empty;

    public string VehicleType { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string Status { get; set; } = "Available";
}