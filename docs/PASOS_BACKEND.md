# Pasos del backend

Aquí está solo lo que haces en el proyecto, en orden. Si quieres saber por
qué se hace algo, cada paso tiene un enlace a su explicación en
[GUIA_BACKEND.md](GUIA_BACKEND.md).

- El código de cada archivo está en GUIA_BACKEND: el enlace te lleva
  directo al bloque que copias. Lo que no tiene un bloque propio allá
  (`Program.cs` y el controller de la fase 8) está escrito aquí completo.
- Si un comando o un archivo no aparece aquí, no lo haces todavía, aunque
  lo veas en GUIA_BACKEND.
- Marca cada casilla al terminar. Al cerrar cada fase, haz un commit.

Estado: fases 0 a 7 hechas. Sigue la fase 8.

## Fases 0 a 6 (hechas)

- [x] [Fase 0](GUIA_BACKEND.md#fase-0-instalar-las-herramientas): herramientas, PostgreSQL y el usuario `hoteles_app`.
- [x] [Fase 1](GUIA_BACKEND.md#fase-1-crear-la-solución-y-los-proyectos): la solución, los 7 proyectos, `Directory.Build.props` y `.editorconfig`.
- [x] [Fase 2](GUIA_BACKEND.md#fase-2-referenciar-las-capas): referencias entre capas.
- [x] [Fase 3](GUIA_BACKEND.md#fase-3-instalar-los-paquetes-nuget): paquetes NuGet.
- [x] [Fase 4](GUIA_BACKEND.md#fase-4-las-primeras-entidades-domain): `Texto`, `ReglaException`, `EntidadAuditable`, `Cuenta`, `Empresa` y `Hotel`.
- [x] [Fase 5](GUIA_BACKEND.md#fase-5-el-dbcontext): `IAppDbContext`, `AppDbContext` y las tres configuraciones.
- [x] [Fase 6](GUIA_BACKEND.md#fase-6-registrar-servicios-y-elegir-el-motor): `DependencyInjection`, `Program.cs`, `appsettings.json`, secretos de usuario, `MedirTiempoMiddleware`, y `IUsuarioActual` y `UsuarioActual` con `IdCuenta`.

## Fase 7. La primera migración (hecha)

En la Consola del Administrador de paquetes:

- [x] Generar y aplicar la de PostgreSQL:
  ```powershell
  Add-Migration Inicial -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
  Update-Database -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
  ```
- [x] Generar la de SQL Server (no se aplica):
  ```powershell
  Add-Migration Inicial -Project Hoteles.Migrations.SqlServer -StartupProject Hoteles.Api -Args "--BaseDatos:Motor=SqlServer"
  ```
- [x] Crear [`Hoteles.Infrastructure/Datos/DatosDemo.cs`](GUIA_BACKEND.md#hotelesinfrastructuredatosdatosdemocs-escribir-opcional) y sus dos líneas en `Program.cs` (están en el `Program.cs` completo de la fase 8).

No hagas: `crear-superadmin` ni `DatosIniciales.cs`. Van en la parte de Seguridad.

Explicación: [qué se creó](GUIA_BACKEND.md#qué-se-creó-solo-lectura), [errores comunes](GUIA_BACKEND.md#errores-comunes-solo-lectura), [datos iniciales](GUIA_BACKEND.md#datos-iniciales-solo-lectura-salvo-datosdemo).

## Fase 8. El primer endpoint

### Paso 1. Listar hoteles

- [ ] Crear `Hoteles.Api/Controllers/HotelesController.cs` con el código del paso 2 de abajo (ya trae `Listar` y `Crear`; no hace falta escribirlo dos veces).

### Paso 2. Crear hoteles

- [ ] Crear [`Hoteles.Application/Comun/Resultado.cs`](GUIA_BACKEND.md#hotelesapplicationcomunresultadocs-escribir).
- [ ] Crear [`Hoteles.Application/Empresas/CrearHotel.cs`](GUIA_BACKEND.md#hotelesapplicationempresascrearhotelcs-escribir).
- [ ] Crear [`Hoteles.Api/Middleware/ManejadorReglas.cs`](GUIA_BACKEND.md#hotelesapimiddlewaremanejadorreglascs-escribir).
- [ ] Si ya creaste `Hoteles.Api/Seguridad/UsuarioDesarrollo.cs`, bórralo: ya no se usa.
- [ ] Instalar el paquete `Microsoft.AspNetCore.Authentication.JwtBearer` 11.0.0 en `Hoteles.Api`.
- [ ] En la terminal, dentro de `backend/Hoteles.Api`, crear el token de desarrollo y copiar el `Token:` que imprime ([explicación](GUIA_BACKEND.md#el-token-de-desarrollo-hacer)):

```powershell
dotnet user-jwts create --name 1 --claim cta=1 --claim rol=1
```

- [ ] `Hoteles.Api/Controllers/HotelesController.cs` completo:

```csharp
using Hoteles.Application.Comun;
using Hoteles.Application.Empresas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/hoteles")]
public sealed class HotelesController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) =>
        Ok(await db.Hoteles.AsNoTracking().Select(h => new { h.Id, h.Nombre, h.Direccion }).ToListAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Crear(CrearHotelPedido pedido, CrearHotel crear, CancellationToken ct)
    {
        var resultado = await crear.Ejecutar(pedido, ct);
        return resultado.Exito
            ? Created($"/api/hoteles/{resultado.Valor!.Id}", resultado.Valor)
            : Problem(title: resultado.Error, statusCode: resultado.Estado,
                extensions: new Dictionary<string, object?> { ["codigo"] = resultado.Codigo });
    }
}
```

- [ ] `Hoteles.Api/Program.cs` completo (tu versión actual más las líneas de esta fase):

```csharp
using Hoteles.Api.Middleware;
using Hoteles.Api.Seguridad;
using Hoteles.Application.Comun;
using Hoteles.Application.Empresas;
using Hoteles.Infrastructure;
using Hoteles.Infrastructure.Datos;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var motor = builder.Configuration["BaseDatos:Motor"]
    ?? throw new InvalidOperationException("Falta BaseDatos:Motor en appsettings.json.");
var cadena = builder.Configuration.GetConnectionString(motor)
    ?? throw new InvalidOperationException($"Falta la cadena de conexión ConnectionStrings:{motor}.");

builder.Services.AddInfrastructure(motor, cadena);
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorReglas>();
builder.Services.AddAuthentication().AddJwtBearer(o => o.MapInboundClaims = false);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioActual>();
builder.Services.AddScoped<CrearHotel>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
    await DatosDemo.CargarAsync(app.Services);

app.UseMiddleware<MedirTiempoMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

### Probar

- [ ] Reemplazar `Hoteles.Api/Hoteles.Api.http` con [este](GUIA_BACKEND.md#paso-2-crear-hoteles-escribir) (busca "Para mandar el token") y pegar tu token en `@token`.
- [ ] F5 y, en el `.http`, "Enviar solicitud" sobre cada petición.
- [ ] `GET /api/hoteles` sin el header `Authorization` responde 401.
- [ ] `GET /api/hoteles` con el token responde 200 con los 3 hoteles de la demo.
- [ ] `POST /api/hoteles` con estos cuerpos:

| Cuerpo | Debe responder |
|---|---|
| `{"idEmpresa":1,"nombre":"Hotel Norte","direccion":"Av. Peru 1"}` | 201 |
| `{"idEmpresa":2,"nombre":"  Hotel   Norte","direccion":"x"}` | 409, "Ya existe un hotel llamado Hotel Norte." |
| `{"idEmpresa":99,"nombre":"Hotel X","direccion":"x"}` | 404, la empresa no existe |
| `{"idEmpresa":1,"nombre":"","direccion":"x"}` | 400, falta el nombre |

- [ ] Commit.

Explicación: [el controller](GUIA_BACKEND.md#hotelesapicontrollershotelescontrollercs), [métodos HTTP](GUIA_BACKEND.md#métodos-http-solo-lectura), [códigos de estado](GUIA_BACKEND.md#códigos-de-estado-solo-lectura), [JSON, DTO y OWASP](GUIA_BACKEND.md#json-dto-y-owasp-solo-lectura), [Resultado y CrearHotel](GUIA_BACKEND.md#paso-2-crear-hoteles-escribir).

## Fase 9. Logs con Serilog

- [ ] Instalar el paquete, desde cualquier terminal en la carpeta `backend`:
  ```powershell
  dotnet add Hoteles.Api package Serilog.AspNetCore
  ```
  `Install-Package ... -ProjectName` solo funciona dentro de Visual Studio, en la Consola del Administrador de paquetes. En una PowerShell normal, `Install-Package` es otro comando de Windows y da error.
- [ ] Reemplazar [`Hoteles.Api/Program.cs`](GUIA_BACKEND.md#hotelesapiprogramcs-1) completo.
- [ ] Borrar `Hoteles.Api/Middleware/MedirTiempoMiddleware.cs`. Serilog lo reemplaza.
- [ ] Reemplazar [`Hoteles.Api/appsettings.json`](GUIA_BACKEND.md#hotelesapiappsettingsjson-1).
- [ ] En [`Hoteles.Api/appsettings.Development.json`](GUIA_BACKEND.md#hotelesapiappsettingsdevelopmentjson), cambiar `Logging` por `Serilog`. No borres la sección `Authentication` de la fase 8.
- [ ] Probar: F5, llama `GET /api/hoteles` desde Scalar. En la consola sale el SQL y una línea `HTTP GET /api/hoteles responded 200 in ... ms`, y existe el archivo `Hoteles.Api\logs\hoteles-AAAAMMDD.json`.
- [ ] Commit.

No hagas: `DesactivarHotel` (paso 4 de la guía). Es un ejemplo de cómo se escribe un log en un caso de uso.

Explicación: [qué es un log y por qué Serilog](GUIA_BACKEND.md#qué-es-un-log-y-por-qué-serilog), [escribir logs desde tu código](GUIA_BACKEND.md#paso-4-escribir-logs-desde-tu-código), [más pruebas](GUIA_BACKEND.md#paso-5-probarlo).

## Fase 10. Filtro por cuenta, auditoría y errores de la base

- [ ] Crear [`Hoteles.Domain/Comun/IPerteneceACuenta.cs`](GUIA_BACKEND.md#hotelesdomaincomuniperteneceacuentacs).
- [ ] En `Empresa.cs` y `Hotel.cs`, agregar la interfaz: `: EntidadAuditable, IPerteneceACuenta`.
- [ ] Reemplazar [`Hoteles.Infrastructure/Datos/AppDbContext.cs`](GUIA_BACKEND.md#hotelesinfrastructuredatosappdbcontextcs-1).
- [ ] Crear [`Hoteles.Application/Comun/IContextoAuditoria.cs`](GUIA_BACKEND.md#hotelesapplicationcomunicontextoauditoriacs).
- [ ] Crear [`Hoteles.Api/Seguridad/ContextoAuditoriaHttp.cs`](GUIA_BACKEND.md#hotelesapiseguridadcontextoauditoriahttpcs).
- [ ] Crear [`Hoteles.Infrastructure/Jobs/ContextoAuditoriaSistema.cs`](GUIA_BACKEND.md#hotelesinfrastructurejobscontextoauditoriasistemacs).
- [ ] Crear [`Hoteles.Infrastructure/Datos/Auditoria/AuditoriaCambio.cs`](GUIA_BACKEND.md#hotelesinfrastructuredatosauditoriaauditoriacambiocs).
- [ ] Crear [`Hoteles.Infrastructure/Datos/Interceptores/AuditoriaInterceptor.cs`](GUIA_BACKEND.md#hotelesinfrastructuredatosinterceptoresauditoriainterceptorcs).
- [ ] Instalar los paquetes (terminal, en la carpeta `backend`):
  ```powershell
  dotnet add Hoteles.Infrastructure package EntityFrameworkCore.Exceptions.PostgreSQL
  dotnet add Hoteles.Infrastructure package EntityFrameworkCore.Exceptions.SqlServer
  ```
- [ ] Crear [`Hoteles.Api/Middleware/ManejadorBaseDatos.cs`](GUIA_BACKEND.md#hotelesapimiddlewaremanejadorbasedatoscs).
- [ ] Cambiar `AddDbContext` en `DependencyInjection.cs` y agregar las líneas de `Program.cs`, como dice el [paso 7](GUIA_BACKEND.md#paso-7-registrar-todo). `ManejadorReglas` ya está registrado desde la fase 8: no lo repitas.
- [ ] Migración (Consola del Administrador de paquetes):
  ```powershell
  Add-Migration Auditoria -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
  Add-Migration Auditoria -Project Hoteles.Migrations.SqlServer -StartupProject Hoteles.Api -Args "--BaseDatos:Motor=SqlServer"
  ```
- [ ] En `Hoteles.Migrations.PostgreSql/Migrations/..._Auditoria.cs`, dentro de `Down`, mover el bloque `migrationBuilder.AlterDatabase() .OldAnnotation("Npgsql:CollationDefinition:sin_mayusculas", ...)` al final, después de todos los `AlterColumn`. EF lo genera en mal orden y `Update-Database 0` falla con `2BP01` ([por qué](GUIA_BACKEND.md#paso-8-la-migración)).
- [ ] Vaciar las tablas y aplicar todo de nuevo, para que la demo se cargue con la auditoría llena. `Update-Database 0` deshace todas las migraciones (borra las tablas, no la base: `hoteles_app` no tiene permiso para crear bases):
  ```powershell
  Update-Database 0 -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
  Update-Database -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
  ```

  `Add-Migration` y `Update-Database` solo existen en Visual Studio (Herramientas, Administrador de paquetes NuGet, Consola del Administrador de paquetes). En una PowerShell normal, desde `backend`, son estos:
  ```powershell
  dotnet ef migrations add Auditoria --project Hoteles.Migrations.PostgreSql --startup-project Hoteles.Api
  dotnet ef migrations add Auditoria --project Hoteles.Migrations.SqlServer --startup-project Hoteles.Api -- --BaseDatos:Motor=SqlServer
  dotnet ef database update 0 --project Hoteles.Migrations.PostgreSql --startup-project Hoteles.Api
  dotnet ef database update --project Hoteles.Migrations.PostgreSql --startup-project Hoteles.Api
  ```
- [ ] Probar: F5, crea un hotel desde Scalar. En la base, `usuario_crea` y `fecha_crea` ya no están en 0 ni en `-infinity`, y un nombre repetido da 409.
- [ ] Probar el filtro: con un token de otra cuenta (`dotnet user-jwts create --name 9 --claim cta=2 --claim rol=1`), `GET /api/hoteles` no debe traer los hoteles de la cuenta 1. Si los trae, a `Hotel` o `Empresa` les falta `IPerteneceACuenta`.
- [ ] Commit.

Explicación: [cómo lo hacía zenda](GUIA_BACKEND.md#cómo-lo-hacía-zenda-y-por-qué-aquí-no), [filtro por cuenta](GUIA_BACKEND.md#paso-1-el-filtro-global-por-cuenta), [mayúsculas en los dos motores](GUIA_BACKEND.md#mayúsculas-iguales-en-los-dos-motores), [más pruebas](GUIA_BACKEND.md#paso-9-probarlo), [qué no audita](GUIA_BACKEND.md#qué-no-audita-el-interceptor).

## Fase 11. Consultas rápidas con millones de filas

Todavía no. Necesita la entidad `Reserva`, que llega con el módulo de
reservas. Por ahora es [solo lectura](GUIA_BACKEND.md#fase-11-consultas-rápidas-con-millones-de-filas).

## Fase 12. CRUD completo de hoteles

- [ ] Revisar que `Hotel.cs` y `Empresa.cs` digan `: EntidadAuditable, IPerteneceACuenta` ([por qué](GUIA_BACKEND.md#antes-de-empezar-el-filtro-por-cuenta-hacer)). Sin eso, una cuenta ve los hoteles de otra.
- [ ] En `Hotel.cs`, agregar [`Editar`, `Desactivar` y `Restablecer`](GUIA_BACKEND.md#paso-1-los-métodos-del-hotel-escribir).
- [ ] En `CrearHotel.cs`, [agregar `Activo` a `HotelDto`](GUIA_BACKEND.md#paso-2-activo-en-hoteldto-escribir) y al `new HotelDto(...)` del `return`.
- [ ] Crear [`Hoteles.Application/Empresas/ListarHoteles.cs`](GUIA_BACKEND.md#hotelesapplicationempresaslistarhotelescs).
- [ ] Crear [`Hoteles.Application/Empresas/EditarHotel.cs`](GUIA_BACKEND.md#hotelesapplicationempresaseditarhotelcs).
- [ ] Crear [`Hoteles.Application/Empresas/CambiarEstadoHotel.cs`](GUIA_BACKEND.md#hotelesapplicationempresascambiarestadohotelcs).
- [ ] Reemplazar [`Hoteles.Api/Controllers/HotelesController.cs`](GUIA_BACKEND.md#hotelesapicontrollershotelescontrollercs-1) completo.
- [ ] En `Program.cs`, debajo de `AddScoped<CrearHotel>()`:
  ```csharp
  builder.Services.AddScoped<ListarHoteles>();
  builder.Services.AddScoped<EditarHotel>();
  builder.Services.AddScoped<CambiarEstadoHotel>();
  ```
- [ ] Sin migración: no cambia ninguna tabla.
- [ ] Crear el token de la cuenta 2 y su hotel de prueba ([paso 8](GUIA_BACKEND.md#paso-8-probarlo-hacer)).
- [ ] Probar con el `.http` cada fila de la tabla del paso 8. Lo más importante: con el token de la cuenta 2 no aparece ningún hotel de la cuenta 1, y al editar queda una fila en `auditoria_cambio`.
- [ ] Commit.

## Después

La parte de Seguridad (usuarios, roles, login con JWT, `crear-superadmin`)
y los módulos del negocio todavía no tienen guía. Se agregan aquí cuando
estén.

Pendiente: hora peruana, como `DateTimePeru.cs` de zenda pero guardando en
UTC y convirtiendo con `America/Lima` donde importa el día local
([diseño pendiente](GUIA_BACKEND.md#siguientes-partes-pendientes)).
