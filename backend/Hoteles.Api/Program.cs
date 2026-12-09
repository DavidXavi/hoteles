using System.Globalization;
using System.Security.Claims;
using Hoteles.Api.Middleware;
using Hoteles.Api.Seguridad;
using Hoteles.Application.Comun;
using Hoteles.Application.Empresas;
using Hoteles.Infrastructure;
using Hoteles.Infrastructure.Datos;
using Scalar.AspNetCore;
using Serilog;

// Logger de arranque: escribe en consola mientras se lee la configuración
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture)
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddSerilog((servicios, configuracion) => configuracion
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(servicios));

    var motor = builder.Configuration["BaseDatos:Motor"]
        ?? throw new InvalidOperationException("Falta BaseDatos:Motor en appsettings.json.");
    var cadena = builder.Configuration.GetConnectionString(motor)
        ?? throw new InvalidOperationException($"Falta la cadena de conexión ConnectionStrings:{motor}.");

    builder.Services.AddInfrastructure(motor, cadena);
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();
    builder.Services.AddProblemDetails();                        // fase 8
    builder.Services.AddExceptionHandler<ManejadorReglas>();     // fase 8

    builder.Services.AddSingleton(TimeProvider.System);
    builder.Services.AddScoped<IContextoAuditoria, ContextoAuditoriaHttp>();
    builder.Services.AddExceptionHandler<ManejadorBaseDatos>();

    builder.Services.AddAuthentication().AddJwtBearer(o => o.MapInboundClaims = false);   // fase 8
    builder.Services.AddHttpContextAccessor();                   // fase 8
    builder.Services.AddScoped<IUsuarioActual, UsuarioActual>(); // fase 8
    builder.Services.AddScoped<CrearHotel>();                    // fase 8
    builder.Services.AddScoped<ListarHoteles>();                 // fase 12
    builder.Services.AddScoped<EditarHotel>();                   // fase 12
    builder.Services.AddScoped<CambiarEstadoHotel>();            // fase 12

    var app = builder.Build();

    app.UseExceptionHandler();                                   // fase 8
    app.UseSerilogRequestLogging(opciones =>
        opciones.EnrichDiagnosticContext = (diagnostico, http) =>
            diagnostico.Set("IdUsuario", http.User.FindFirstValue("sub") ?? "anonimo"));

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
        await DatosDemo.CargarAsync(app.Services);               // fase 7
    }

    app.UseHttpsRedirection();
    app.UseAuthentication();                                     // fase 8
    app.UseAuthorization();
    app.MapControllers();

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "La API no pudo arrancar");
    Environment.ExitCode = 1;
}
finally
{
    Log.CloseAndFlush();
}
