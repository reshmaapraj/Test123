var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Banking API Running");

app.MapGet("/api/customers", () =>
    new[]
    {
        new { Id = 1, Name = "Rahul" },
        new { Id = 2, Name = "Priya" }
    });

app.Run();