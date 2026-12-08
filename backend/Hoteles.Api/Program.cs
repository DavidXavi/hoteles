using Hoteles.Api.Middleware;
using Hoteles.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var motor = builder.Configuration["BaseDatos:Motor"]
    ?? throw new InvalidOperationException("Falta BaseDatos:Motor en appsettings.json.");
var cadena = builder.Configuration.GetConnectionString(motor)
    ?? throw new InvalidOperationException($"Falta la cadena de conexión ConnectionStrings:{motor}.");

builder.Services.AddInfrastructure(motor, cadena);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<MedirTiempoMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
