using ride_engine_application;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddApplicationServices();
// Add services for Minimal API + Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger UI in Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();       // JSON endpoint: /swagger/v1/swagger.json
    app.UseSwaggerUI();     // Interactive UI: /swagger
}

app.UseHttpsRedirection();

// Root endpoint
app.MapGet("/", () => "Ride Engine API is running 🚀");

// Sample WeatherForecast endpoint
var summaries = new[]
{
    "Freezing","Bracing","Chilly","Cool","Mild","Warm","Balmy","Hot","Sweltering","Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    return Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        )
    ).ToArray();
})
.WithName("GetWeatherForecast");

app.Run();

// Record for weather
record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
