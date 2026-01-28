using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.Extensions.DependencyInjection;
using ride_engine_api;
using ride_engine_application;
using ride_engine_application.enums;
using ride_engine_application.interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Ride Engine API v1");
        c.RoutePrefix = string.Empty; 
    });
}

app.UseHttpsRedirection();
//app.UseAuthorization();

app.MapGet("/", () => "Ride Engine API is running...");
app.AddRideEngineEndpoints();

app.Run();
