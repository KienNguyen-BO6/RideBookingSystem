using VehicleService.Models;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var vehicles = new List<Vehicle>
{
    new Vehicle
    {
        VehicleId = 1,
        LicensePlate = "51A-12345",
        VehicleType = "Car",
        Model = "Toyota Vios",
        Status = "Available"
    },
    new Vehicle
    {
        VehicleId = 2,
        LicensePlate = "59A-67890",
        VehicleType = "Motorbike",
        Model = "Honda Vision",
        Status = "Available"
    }
};

app.MapGet("/", () => "VehicleService is running!");

app.MapGet("/vehicles", () =>
{
    return Results.Ok(vehicles);
});

app.MapGet("/vehicles/{id}", (int id) =>
{
    var vehicle = vehicles.FirstOrDefault(v => v.VehicleId == id);

    if (vehicle == null)
        return Results.NotFound();

    return Results.Ok(vehicle);
});

app.MapGet("/vehicles/{id}/status", (int id) =>
{
    var vehicle = vehicles.FirstOrDefault(v => v.VehicleId == id);

    if (vehicle == null)
        return Results.NotFound();

    return Results.Ok(new
    {
        vehicleId = vehicle.VehicleId,
        status = vehicle.Status
    });
});

app.Run();