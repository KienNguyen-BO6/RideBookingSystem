
var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    return "UserService is running!";
});

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        service = "UserService",
        status = "Healthy",
        message = "User Service is working normally."
    });
});

app.Run();
