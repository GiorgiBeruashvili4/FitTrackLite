using FitTrackLite.API.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// SQLite in-memory database.
// The keeper connection keeps the database alive.
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=FitTrackDb;Mode=Memory;Cache=Shared";

builder.Services.AddSingleton(_ =>
{
    var connection = new SqliteConnection(connectionString);
    connection.Open();

    return connection;
});

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlite(connectionString));

var app = builder.Build();

// Initialize the database.
_ = app.Services.GetRequiredService<SqliteConnection>();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
}

// Health check endpoint.
app.MapGet("/health", () => Results.Ok(new
{
    Status = "Healthy"
}));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "FitTrackLite API v1"));
}

app.MapControllers();

app.Run();

// Required for WebApplicationFactory integration tests.
public partial class Program;
