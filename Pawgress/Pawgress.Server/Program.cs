using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;

using Pawgress.Server.Data;
using Pawgress.Server.Services;
using Pawgress.Server.Repositories;
using Pawgress.Server.Auth;
using Pawgress.Server.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations
builder.AddServiceDefaults();

// Add services
builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TestDb"));

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

// ✅ Authentication MUST be added BEFORE build
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "Test";
    options.DefaultChallengeScheme = "Test";
})
.AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", _ => {});

builder.Services.AddAuthorization();

// DI
builder.Services.AddScoped<IGameStateRepository, GameStateRepository>();
builder.Services.AddScoped<IGameStateService, GameStateService>();

// 🔥 Build app
var app = builder.Build();



// Custom middleware
app.UseMiddleware<ExceptionMiddleware>();

// ✅ Authentication BEFORE Authorization
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Optional test endpoint
var api = app.MapGroup("/api");

string[] summaries = ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

api.MapGet("weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

// Aspire default endpoints
app.MapDefaultEndpoints();

app.UseFileServer();



// Controllers
app.MapControllers();

app.Run();

// DTO for test endpoint
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

public partial class Program { }