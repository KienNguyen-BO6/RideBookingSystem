using UserService.Models;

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

var users = new List<User>
{
    new User
    {
        UserId = 1,
        FullName = "Nguyen Van A",
        Email = "a@example.com",
        Phone = "0123456789",
        Role = "Customer"
    }
};

app.MapGet("/users", () =>
{
    return Results.Ok(users);
});

app.MapGet("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.UserId == id);

    if (user == null)
        return Results.NotFound();

    return Results.Ok(user);
});

app.MapPost("/users", (User newUser) =>
{
    newUser.UserId = users.Count == 0
        ? 1
        : users.Max(u => u.UserId) + 1;

    users.Add(newUser);

    return Results.Created($"/users/{newUser.UserId}", newUser);
});

RouteHandlerBuilder routeHandlerBuilder = app.MapPut("/users/{id}", (int id, User updatedUser) =>
{
    var user = users.FirstOrDefault(u => u.UserId == id);

    if (user == null)
        return Results.NotFound();

    user.FullName = updatedUser.FullName;
    user.Email = updatedUser.Email;
    user.Phone = updatedUser.Phone;
    user.Role = updatedUser.Role;

    return Results.Ok(user);
});

app.MapDelete("/users/{id}", (int id) =>
{
    var user = users.FirstOrDefault(u => u.UserId == id);

    if (user == null)
        return Results.NotFound();

    users.Remove(user);

    return Results.Ok(new
    {
        message = "User deleted successfully"
    });
});

app.Run();