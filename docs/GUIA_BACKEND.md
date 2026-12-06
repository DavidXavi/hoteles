# Guía del backend: sistema de hoteles (parte 1, la base)

Esta guía es para escribir el backend a mano en Visual Studio y entender cada
paso. No copies y pegues sin leer: cada fase explica qué haces y por qué, y
cierra con preguntas de entrevista para que te pongas a prueba.

Cada fase tiene:

- Qué vas a hacer y por qué.
- Los pasos en Visual Studio.
- El mismo paso por consola, para cuando no tengas Visual Studio a mano o te
  pidan hacerlo en una entrevista con la terminal.
- "Listo cuando": cómo sabes que funcionó antes de seguir.
- Errores comunes.
- Preguntas de entrevista con su respuesta escondida. Intenta responder antes
  de abrirla.

Todo lo de esta guía se probó con el SDK 11.0.100 y los paquetes 11.0.0
(diciembre de 2026).

## Mapa: qué vas a construir

Los 6 proyectos de la aplicación:

```
hoteles/
  backend/
    Hoteles.slnx                      la solución: agrupa los proyectos
    Hoteles.Domain/                   reglas del negocio, sin dependencias
    Hoteles.Application/              casos de uso
    Hoteles.Infrastructure/           base de datos y servicios externos
    Hoteles.Migrations.PostgreSql/    migraciones para PostgreSQL
    Hoteles.Migrations.SqlServer/     migraciones para SQL Server
    Hoteles.Api/                      controllers, arranque y configuración
```

### Cómo debe ir quedando el repositorio

Úsalo como plano: cada vez que crees un archivo, revisa que caiga en su
lugar. Al lado va la fase o la guía que lo crea; "después" es lo que viene en
las partes siguientes. Lo que no existe todavía no se crea vacío "para
después": aparece cuando llegues a esa parte.

```
hoteles/                                   un repositorio de Git propio
  reglas.md                                requisitos del sistema
  .gitignore                               qué no va a Git (GUIA_GIT)
  Dockerfile                               imagen de la API (GUIA_DESPLIEGUE, C)
  .dockerignore                            (GUIA_DESPLIEGUE, C)
  .github/
    workflows/
      hoteles.yml                          pipeline de CI/CD (GUIA_DESPLIEGUE, D)
  docs/
    GUIA_BACKEND.md                        esta guía
    GUIA_CATALOGOS.md
    GUIA_DESPLIEGUE.md
    GUIA_GIT.md                            subir el repositorio a GitHub
    GUIA_PRUEBAS.md                        después
    GUIA_FRONTEND.md                       después
  scripts/
    nuevo_catalogo.py                      agrega un catálogo simple (GUIA_CATALOGOS)
  deploy/                                  servidor Linux (GUIA_DESPLIEGUE, C)
    docker-compose.yml
    Caddyfile
    init-db.sh
    .env.example                           el .env real nunca va a Git
    .gitattributes
  backend/
    Hoteles.slnx                           (fase 1)
    Directory.Build.props                  reglas de calidad de todos los proyectos (fase 1, paso 5)
    .editorconfig                          estilo y analizadores (fase 1, paso 5)

    Hoteles.Domain/                        (fase 1)
      Comun/
        EntidadAuditable.cs                (fase 4)
      Empresas/
        Empresa.cs                         (fase 4)
        Hotel.cs                           (fase 4)
      Catalogos/
        Catalogo.cs                        (GUIA_CATALOGOS)
        Catalogos.cs                       (GUIA_CATALOGOS)
      Seguridad/                           Usuario, Rol, RolPermiso (después)
      Habitaciones/                        Habitacion, EstadoHabitacion (después)
      Reservas/                            Reserva, ReservaNoche (después)
      Almacen/                             Producto, MovimientoAlmacen (después)
      Ventas/                              Venta, VentaDetalle (después)
      Limpieza/                            Limpieza (después)

    Hoteles.Application/                   (fase 1)
      Comun/
        IAppDbContext.cs                   (fase 5)
        IUsuarioActual.cs                  (después)
        Result.cs                          (después)
      Catalogos/
        CatalogoServicio.cs                (GUIA_CATALOGOS)
        RegistroCatalogos.cs               (GUIA_CATALOGOS)
      Reservas/                            un archivo por caso de uso (después)
        RegistrarReserva.cs
        CancelarReserva.cs
        ListarReservas.cs
      Seguridad/                           (después)
        PermisosDeRol.cs                   lee los permisos del rol, con caché
        EditarPermisosRol.cs               guarda y borra esa caché
        IniciarSesion.cs
      Habitaciones/  Almacen/  Ventas/  Limpieza/  Kpi/   (después)

    Hoteles.Infrastructure/                (fase 1)
      DependencyInjection.cs               (fase 6)
      Datos/
        AppDbContext.cs                    (fase 5)
        CatalogosModelo.cs                 (GUIA_CATALOGOS)
        Configuraciones/
          EmpresaConfiguracion.cs          (fase 5)
          HotelConfiguracion.cs            (fase 5)
        Interceptores/
          AuditoriaInterceptor.cs          (después)
      Reportes/
        PostgreSql/  SqlServer/            consultas Dapper por motor (después)
      Seguridad/                           (después)
        GeneradorTokens.cs                 token de acceso (JWT) y de refresco
        HasherContrasenas.cs               BCrypt

    Hoteles.Migrations.PostgreSql/         (fase 1)
      Migrations/                          la genera Add-Migration (fase 7)
    Hoteles.Migrations.SqlServer/          (fase 1)
      Migrations/                          (fase 7)

    Hoteles.Api/                           (fase 1)
      Program.cs                           (fase 6; con Serilog en la fase 9)
      appsettings.json                     sin contraseñas (fase 6; sección Serilog en la fase 9)
      appsettings.Development.json
      logs/                                archivos de Serilog, uno por día (fase 9); no va a Git
      Controllers/
        HotelesController.cs               (fase 8)
        CatalogosController.cs             (GUIA_CATALOGOS)
      Middleware/                          middlewares propios; los permisos no van aquí
        MedirTiempoMiddleware.cs           (fase 6, ejercicio; se borra en la fase 9)
      Seguridad/                           verificación de permisos (después)
        PermisoRequisito.cs                módulo y acción que pide el endpoint
        PermisoPolicyProvider.cs           arma la política "reservas.crear" al vuelo
        PermisoHandler.cs                  lee el rol del token y decide si pasa
        UsuarioActual.cs                   implementa IUsuarioActual con los claims
      Hubs/
        HotelHub.cs                        SignalR (después)
      wwwroot/                             el frontend compilado (GUIA_DESPLIEGUE, A)

    Hoteles.UnitTests/                     pruebas sin base de datos (GUIA_PRUEBAS)
      Domain/
        EmpresaPruebas.cs
      Application/
        RegistrarReservaPruebas.cs
    Hoteles.IntegrationTests/              API completa con PostgreSQL en Docker (GUIA_PRUEBAS)
      Reservas/
        ReservasEndpointPruebas.cs

  frontend/                                React (GUIA_FRONTEND, después)
    src/
      catalogos/
        catalogos.ts                       (GUIA_CATALOGOS)
        CatalogoPage.tsx                   (GUIA_CATALOGOS)
```

Algunas reglas que salen del árbol:

- Los proyectos van directo en `backend`, sin carpeta `src`. Las rutas del
  script de catálogos, del `Dockerfile` y del pipeline asumen eso.
- Las pruebas son proyectos aparte, no una capa. Referencian a las capas que
  prueban y nunca al revés, así xUnit no llega a producción: solo se publica
  `Hoteles.Api`. En Visual Studio van en la carpeta de solución `Pruebas`.
- Dentro de cada proyecto se agrupa por módulo de negocio (`Reservas`,
  `Almacen`), no por tipo de archivo (`Services`, `Models`, `Dtos`). Todo lo
  de reservas está junto.
- `Comun` guarda solo lo que usan varios módulos. Si algo lo usa un solo
  módulo, va en la carpeta de ese módulo.
- Los nombres de módulos en `Domain`, `Application` e `Infrastructure` son los
  mismos. Si buscas algo de almacén, ya sabes en qué carpeta está en cada
  capa.

### Dónde se verifica el permiso del rol

No es un middleware propio. Se usa la autorización de ASP.NET Core, que ya es
un middleware (`UseAuthorization`), y tú solo escribes la regla, en
`Hoteles.Api/Seguridad`. El recorrido de una petición a
`POST /api/reservas`:

1. `UseAuthentication` (middleware de .NET) valida el JWT y llena
   `User` con sus claims: id del usuario, empresa y rol.
2. `UseAuthorization` (middleware de .NET) ve que el endpoint tiene
   `[Authorize(Policy = "reservas.crear")]`.
3. `PermisoPolicyProvider` convierte ese texto en un `PermisoRequisito`
   con módulo `reservas` y acción `crear`. Así no registras una política por
   cada módulo y acción en `Program.cs`.
4. `PermisoHandler` toma el rol del claim y le pide a `PermisosDeRol` los
   permisos de ese rol. La primera vez se leen de la tabla `rol_permiso`; las
   siguientes, de la caché.
5. Si el rol tiene `crear` en `reservas`, la petición llega al controller.
   Si no, responde 403 y el controller ni se entera.

Por qué así y no un middleware propio:

| | Middleware propio | Política de autorización |
|---|---|---|
| Cómo sabe qué permiso pide | Tienes que mapear URL a módulo con textos, y se rompe al cambiar una ruta | Lo dice el atributo en el mismo endpoint |
| Endpoints públicos (login, reserva web) | Tienes que excluirlos a mano | Llevan `[AllowAnonymous]` |
| Respuestas 401 y 403 | Las escribes tú | Las da .NET |
| Scalar y las pruebas | No saben que existe | Leen los atributos |

Dos decisiones que te van a preguntar:

- Los permisos no van dentro del JWT, solo el rol. Si el administrador le
  quita un permiso a un rol, un token que ya está en circulación seguiría
  sirviendo hasta que venza. Leyéndolos de la base con caché, el cambio vale
  en la siguiente petición: `EditarPermisosRol` borra la caché de ese rol al
  guardar.
- La caché existe porque en zenda-backend los permisos se leían de la base en
  cada petición. Son pocos datos y cambian casi nunca: guardarlos en memoria
  ahorra una consulta por petición.

`PermisosDeRol` va en Application porque es un caso de uso que también usa
`EditarPermisosRol`. El handler va en Api porque depende de la autorización
de ASP.NET Core. El código completo está en la parte de Seguridad.

Quién referencia a quién (la flecha se lee "conoce a"):

```
Hoteles.Api --> Hoteles.Infrastructure --> Hoteles.Application --> Hoteles.Domain
Hoteles.Api --> Hoteles.Migrations.PostgreSql --> Hoteles.Infrastructure
Hoteles.Api --> Hoteles.Migrations.SqlServer  --> Hoteles.Infrastructure
```

La regla de oro: las flechas apuntan hacia adentro, hacia el dominio. El
dominio no conoce a nadie. Así puedes cambiar la base de datos o el framework
web sin tocar las reglas del negocio.

## Arquitectura y patrones de diseño

### Arquitectura

No es una sola arquitectura: son cuatro decisiones que se combinan, cada una
para un problema distinto.

| Decisión | Qué es | Por qué aquí |
|---|---|---|
| Monolito modular | Una sola aplicación que se despliega junta, pero dividida por módulos de negocio (Seguridad, Habitaciones, Reservas, Almacén, Limpieza, Ventas), cada uno en su carpeta y sin meterse en los datos del otro. | Un sistema de hoteles con un equipo chico no necesita microservicios: traerían red entre servicios, transacciones distribuidas y varios despliegues. Si un módulo crece mucho, ya está separado y se puede sacar después. |
| Clean Architecture | Capas Domain, Application, Infrastructure y Api, con las dependencias apuntando hacia el dominio. | Las reglas pueden cambiar de base de datos (PostgreSQL o SQL Server) y de framework sin tocar el negocio. El dominio se prueba solo, sin base ni HTTP. |
| Vertical slice | Dentro de Application, un archivo por caso de uso (`RegistrarReserva.cs`, `CancelarReserva.cs`), no un `ReservaService` con 40 métodos. | Un cambio toca un archivo. En zenda-backend los servicios por entidad crecieron hasta mezclar todo; esto lo evita. |
| CQRS ligero | Las lecturas (listados, KPI, reportes) van separadas de las escrituras (comandos con reglas). La misma base para las dos. | Las lecturas se optimizan solas (`AsNoTracking`, proyecciones, Dapper en reportes) sin arriesgar las reglas de las escrituras. No es CQRS con dos bases ni con eventos: eso sería exagerado aquí. |
| Multiempresa por columna | Una sola base; las tablas de cada empresa llevan `id_empresa` y las operativas `id_hotel`, y las consultas filtran por ellas. | Un administrador maneja varios hoteles. Una base por empresa multiplicaría las migraciones y los respaldos. |

Onion y Hexagonal (puertos y adaptadores) son la misma idea con otros
nombres: el centro no depende de los bordes. Aquí se usa la forma de Clean
Architecture porque es la más conocida en .NET y la que suelen pedir en
entrevistas.

### Patrones de diseño

Solo los que resuelven algo concreto. La columna "Dónde" dice en qué guía
aparecen.

| Patrón | Dónde | Por qué |
|---|---|---|
| Inyección de dependencias | `Program.cs`, `DependencyInjection.cs` (fase 6) | Las clases piden lo que necesitan (`IAppDbContext`) y el contenedor se lo entrega. Se cambian implementaciones y se prueban con dobles sin tocar el código. |
| Puertos y adaptadores | `IAppDbContext` en Application, `AppDbContext` en Infrastructure (fase 5); después `ICorreo`, `IPasarelaPago` | Application dice qué necesita; Infrastructure decide cómo. Cambiar de motor o de pasarela de pago es cambiar el adaptador. |
| Unit of Work | `DbContext` y `SaveChangesAsync` (fase 5) | Una venta, su detalle y la salida de stock se guardan juntos o no se guarda nada. EF Core ya lo trae. |
| Repository (solo donde hace falta) | Stock y reservas, en partes siguientes | `DbContext` ya es un repositorio. Se escribe uno propio solo para operaciones delicadas que se repiten, como descontar stock con un UPDATE condicional. Un repositorio genérico encima de EF Core solo duplica código. |
| Modelo de dominio rico | `Empresa`, `Hotel` (fase 4); después `Reserva.Cancelar()` | La entidad protege sus datos y valida al cambiar. Es imposible crear una empresa con un RUC de 8 dígitos. |
| Template Method | `CatalogoServicio<T>` (GUIA_CATALOGOS) | El algoritmo del CRUD es uno solo; la versión de empresa sobrescribe dos pasos (filtrar y asignar empresa). |
| Registro con lista blanca | `RegistroCatalogos` (GUIA_CATALOGOS) | La URL elige el catálogo, pero solo entre los registrados: el texto de la URL nunca llega a la base. |
| Interceptor | Auditoría en EF Core, en partes siguientes | Llena `usuario_crea` y `fecha_edita` en un solo lugar, sin repetirlo en cada caso de uso. |
| Result | Errores de negocio, en partes siguientes | "Habitación ocupada" es un resultado esperado, no una excepción. Las excepciones quedan para lo que de verdad falla. |
| Publicar y suscribir | SignalR por grupos de hotel y rol, en partes siguientes | El check-out avisa al grupo de limpieza sin saber quién está conectado. |
| Clave de idempotencia | Reserva web y webhook de pago, en partes siguientes | Si el pedido llega dos veces (doble clic, reintento de la pasarela), no se crea dos veces. |
| Outbox | Correos y comprobantes, cuando lleguen | El mensaje se graba en la misma transacción y se envía después. Si el correo falla, no se pierde ni deshace la venta. |

Patrones que ya trae .NET y que conviene saber nombrar en una entrevista:
Builder (`WebApplication.CreateBuilder`, `ModelBuilder`), cadena de
responsabilidad (el pipeline de middleware), Options (`IOptions<T>` para la
configuración) y Factory (`IHttpClientFactory`).

### Lo que no se usa, y por qué

| Librería o patrón | Motivo |
|---|---|
| MediatR | Comercial desde la versión 13. Además agrega un salto indirecto: el controller puede llamar directo al caso de uso. |
| AutoMapper | Comercial desde la versión 15. Oculta errores de mapeo hasta tiempo de ejecución; un `Select` o un constructor se revisan al compilar. |
| Repositorio genérico (`IRepository<T>`) | Duplica lo que `DbContext` ya hace y esconde LINQ. |
| Microservicios | Ver la tabla de arquitectura. |

### SOLID en este proyecto

| Principio | Dónde se ve |
|---|---|
| S, responsabilidad única | Un archivo por caso de uso; una configuración de EF Core por entidad. |
| O, abierto a extensión y cerrado a modificación | Un catálogo nuevo es una clase y una línea en el registro, sin tocar el controller. `ApplyConfigurationsFromAssembly` toma configuraciones nuevas sin tocar el `DbContext`. |
| L, sustitución de Liskov | `CatalogoDeEmpresaServicio<T>` se usa donde se espera un `ICatalogo` y cumple el mismo contrato. |
| I, segregación de interfaces | `IAppDbContext` expone solo lo que Application usa, no todo `DbContext`. |
| D, inversión de dependencias | Application define las interfaces; Infrastructure las implementa. |

<details><summary>Preguntas de entrevista</summary>

1. ¿Por qué monolito modular y no microservicios?
   Por el tamaño del equipo y del sistema. Los microservicios resuelven
   problemas de escala de equipos y de despliegue independiente, a cambio de
   red, consistencia eventual y más operación. Un monolito modular se puede
   partir después si un módulo lo necesita.
2. ¿Qué diferencia hay entre Clean Architecture y vertical slice? ¿Se
   contradicen?
   No. Clean Architecture separa por capas técnicas (dominio, aplicación,
   infraestructura); vertical slice organiza por funcionalidad dentro de una
   capa. Aquí las capas son de Clean y Application se organiza por casos de
   uso.
3. ¿Qué es CQRS? ¿Necesita dos bases de datos?
   Separar el modelo de lectura del de escritura. No necesita dos bases: la
   forma ligera solo separa el código y optimiza cada lado.
4. ¿Usarías el patrón repositorio con EF Core?
   No uno genérico: `DbSet` ya es un repositorio y `DbContext` una unidad de
   trabajo. Sí uno específico para operaciones con reglas que se repiten.
5. ¿Por qué no MediatR?
   Licencia comercial desde la v13 y una indirección que aquí no aporta. Sus
   ventajas (pipelines de validación y logs) se logran con filtros o
   decoradores.
6. ¿Qué patrón usa el pipeline de ASP.NET Core?
   Cadena de responsabilidad: cada middleware decide si atiende la petición o
   la pasa al siguiente.

</details>

## Calidad de software: qué normas aplican

No existe una "prueba ISO" que apruebe un manual o un código. Las normas ISO
de software son de dos tipos, y ninguno certifica un programa:

| Norma | Qué es | ¿Se certifica? |
|---|---|---|
| ISO/IEC 25010:2023 | Modelo de calidad del producto: nueve características que debe tener un buen software | No. Se usa para evaluar y para escribir requisitos de calidad. La evaluación se hace con ISO/IEC 25040 |
| ISO/IEC/IEEE 12207 | Procesos del ciclo de vida: requisitos, diseño, construcción, pruebas, despliegue, mantenimiento | Se audita el proceso de una organización, no el producto. Las entidades públicas del Perú trabajan con la NTP-ISO/IEC 12207 |
| ISO/IEC 29110 | La versión de 12207 para equipos de hasta 25 personas: dos procesos (gestión del proyecto e implementación) y la lista de documentos que deben existir | Sí, a la organización. Es la que suele pedir una empresa pequeña |
| ISO 9001 | Sistema de gestión de la calidad de cualquier empresa | Sí, a la organización |
| ISO/IEC 27001 | Sistema de gestión de seguridad de la información | Sí, a la organización |

Para el código de una API, el estándar que sí se verifica punto por punto es
OWASP ASVS (Application Security Verification Standard), y esta guía sigue
OWASP en autenticación, tokens, permisos y paquetes.

Lo que esta guía puede hacer es que el producto cumpla ISO/IEC 25010 y que
el proceso deje la evidencia que pide ISO/IEC 29110. Lo primero está en el
código; lo segundo, en documentos que tienes que escribir tú.

### El producto según ISO/IEC 25010

Algunas piezas de la tercera columna llegan en partes siguientes de la guía
(ProblemDetails, auditoría, idempotencia, SignalR).

| Característica | Qué pide | Cómo lo cumple este sistema |
|---|---|---|
| Adecuación funcional | Hace lo que se pidió, completo y correcto | Requisitos en `reglas.md`; reglas del negocio en el dominio (fase 4); pruebas por caso de uso (`GUIA_PRUEBAS.md`) |
| Eficiencia de desempeño | Tiempos y uso de recursos razonables | `AsNoTracking` y proyecciones en lecturas, índices en la base, caché de permisos, KPI resumidos en una tabla, SignalR agrupado cada pocos segundos, `[LoggerMessage]` |
| Compatibilidad | Convive e intercambia datos con otros sistemas | API REST con OpenAPI (Scalar), JSON, PostgreSQL o SQL Server con el mismo código |
| Capacidad de interacción (antes usabilidad) | Fácil de aprender y usar, accesible | `GUIA_FRONTEND.md`; mensajes de error con ProblemDetails, en español y sin datos internos |
| Fiabilidad | Funciona sin fallas y se recupera | Transacciones (Unit of Work), idempotencia en reservas y pagos, outbox para correos, concurrencia con columna `version`, restricciones en la base |
| Seguridad | Confidencialidad, integridad, no repudio, autenticidad, rendición de cuentas | JWT de 15 min y refresco rotado con detección de reutilización, permisos por rol, empresa tomada del token, auditoría `usuario_crea`/`fecha_edita`, secretos fuera de Git, auditoría de paquetes NuGet, logs de seguridad con Serilog (fase 9), OWASP |
| Mantenibilidad | Fácil de entender, cambiar y probar | Clean Architecture con referencias que el compilador hace cumplir, vertical slice, SOLID, analizadores y estilo obligatorios (fase 1, paso 5), pruebas automáticas |
| Flexibilidad (antes portabilidad) | Se adapta a otro entorno o se instala en otro | Motor de base intercambiable, despliegue en IIS o en Linux con Docker (`GUIA_DESPLIEGUE.md`), configuración por variables de entorno |
| Protección (safety) | No pone en riesgo a personas ni bienes | No aplica en la práctica a un sistema de hoteles; lo más cercano es no perder reservas ni ventas, que cubre Fiabilidad |

### La evidencia del proceso según ISO/IEC 29110

Un auditor no lee el código: pide los documentos y comprueba que se siguen.

| Lo que pide | Dónde está | Estado |
|---|---|---|
| Especificación de requisitos, con identificador y criterio de aceptación por requisito | `reglas.md` | Incompleto: son requisitos en prosa, sin numerar, y faltan los permisos de vendedor, almacén y limpieza |
| Diseño de la arquitectura y de la base | El Mapa y la sección Arquitectura de esta guía, y los scripts de tablas | Hecho |
| Registro de decisiones de diseño (por qué se eligió cada cosa) | Tablas "Por qué" de cada fase | Hecho dentro de las guías. Un auditor prefiere también una carpeta `docs/adr/` con un archivo por decisión |
| Estándar de código | `Directory.Build.props` y `.editorconfig` (fase 1, paso 5) | Hecho |
| Control de versiones y revisión de cambios | Git; ramas y pull request antes de `main` | Falta acordar la regla: nadie sube directo a `main` |
| Plan y registro de pruebas | `GUIA_PRUEBAS.md`, resultados en el pipeline | Pendiente: la guía aún no existe |
| Integración continua: compilar, revisar formato, probar | `.github/workflows/hoteles.yml` (`GUIA_DESPLIEGUE.md`, parte D) | Hecho |
| Trazabilidad: qué requisito cubre cada cambio y cada prueba | Identificador del requisito en el commit y en el nombre de la prueba | Pendiente: depende de numerar los requisitos |
| Registro de versiones entregadas | `CHANGELOG.md` y etiquetas Git (`v1.0.0`) | Pendiente: al primer despliegue |
| Manual de instalación y operación | `GUIA_DESPLIEGUE.md` | Hecho, falta el procedimiento de respaldo y restauración probado |

Con lo que hay hoy, el código pasaría una revisión de calidad técnica, pero
una auditoría de 29110 pediría los pendientes de esta tabla. Los requisitos
numerados son lo primero, porque la trazabilidad y el plan de pruebas se
apoyan en ellos.

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué es ISO/IEC 25010?
   El modelo de calidad del producto de software. Define nueve
   características (adecuación funcional, eficiencia de desempeño,
   compatibilidad, capacidad de interacción, fiabilidad, seguridad,
   mantenibilidad, flexibilidad y protección) para evaluarlo y para escribir
   requisitos no funcionales medibles.
2. ¿Se puede certificar un software con ISO?
   No el software en sí. Se certifica el sistema de gestión o los procesos de
   la organización (ISO 9001, ISO/IEC 27001, ISO/IEC 29110). El producto se
   evalúa con ISO/IEC 25010 y 25040, y la seguridad de una API se verifica
   con OWASP ASVS.
3. ¿Qué es un requisito no funcional? Da un ejemplo de este sistema.
   Uno que dice cómo debe comportarse el sistema y no qué hace. Por ejemplo:
   "la sesión dura como máximo 12 horas", "el token de acceso vence a los 15
   minutos", "una reserva repetida con la misma clave de idempotencia no crea
   otra".
4. ¿Qué es la trazabilidad de requisitos?
   Poder seguir cada requisito hasta el código que lo implementa y la prueba
   que lo verifica, y al revés. Sirve para saber qué se rompe si cambia un
   requisito y para demostrar que todo lo pedido se probó.

</details>

## Conceptos antes de empezar

| Concepto | Qué es |
|---|---|
| Solución (`.slnx`) | Un archivo que agrupa proyectos para abrirlos juntos en Visual Studio. No se compila ni se despliega. `.slnx` es el formato nuevo en XML; reemplaza al `.sln`. |
| Proyecto (`.csproj`) | Una unidad que se compila. Cada proyecto produce un ensamblado. |
| Ensamblado (DLL) | El resultado de compilar un proyecto: `Hoteles.Domain.dll`. Contiene el código compilado a IL, que el runtime de .NET convierte a código de máquina al ejecutarse (JIT). |
| Referencia de proyecto | "Este proyecto usa las clases de ese otro". Visual Studio compila primero el referenciado. |
| Referencia transitiva | Si Api referencia a Infrastructure, y Infrastructure a Application, Api también ve Application sin referenciarlo directo. |
| Paquete NuGet | Una librería de terceros (o de Microsoft) que se descarga de nuget.org. Ejemplo: EF Core. |
| SDK | Las herramientas para compilar (`dotnet build`). El runtime solo ejecuta. En tu PC va el SDK; en el servidor basta el runtime. |
| Target framework | La versión de .NET para la que compila un proyecto: `net11.0`. |

### Lo que genera la compilación (y el caso de subir una sola DLL)

Al compilar, cada proyecto deja su DLL en `bin/Debug/net11.0/`. Al publicar
(`dotnet publish`), todas las DLL, las de los paquetes NuGet y
`Hoteles.Api.deps.json` (la lista de dependencias) quedan en una carpeta lista
para el servidor.

Como cada capa es una DLL, si cambias un archivo de Application puedes
reemplazar solo `Hoteles.Application.dll` en el servidor. Funciona solo si:

1. No cambiaste nada público que otra capa use (un método, sus parámetros, una
   clase). Si no, la aplicación falla en tiempo de ejecución con
   `MissingMethodException`.
2. No cambiaste el valor de un `const`. El compilador copia el valor de un
   `const` dentro de las DLL que lo usan; las otras DLL seguirían con el valor
   viejo. Con `static readonly` no pasa.
3. No agregaste ni actualizaste paquetes NuGet (el `deps.json` no cambiaría).
4. Detienes la aplicación al copiar (en IIS, con un `app_offline.htm`).

Sirve como parche urgente. Lo normal es publicar todo desde el pipeline, para
saber siempre qué versión está en producción.

---

## Fase 0. Instalar las herramientas

### Dónde ejecutar los comandos

En PowerShell: tecla Windows, escribe `PowerShell`, abre "Windows PowerShell".
No hace falta abrirlo como administrador: cuando un instalador necesita
permisos, Windows muestra la ventana de confirmación (UAC) y aceptas.

Después de instalar algo, cierra y vuelve a abrir PowerShell. La consola lee
el PATH al abrirse; si no la reabres, dirá que el comando no existe aunque ya
esté instalado.

### winget

`winget` es el instalador de paquetes de Windows. Viene con Windows 11.

```powershell
winget --version
```

Si dice que no existe: abre Microsoft Store, busca "Instalador de aplicación"
(App Installer) e instálalo o actualízalo.

### Herramientas

Revisa primero si ya la tienes (columna "Comprobar"). Instala solo lo que
falte.

| Herramienta | Para qué | Instalar | Comprobar |
|---|---|---|---|
| Git | Control de versiones | `winget install --id Git.Git -e` | `git --version` |
| SDK de .NET 11 | Compilar y ejecutar | `winget install --id Microsoft.DotNet.SDK.11 -e` | `dotnet --list-sdks` (debe salir una línea `11.0.x`) |
| Visual Studio Community 2026 | El editor | `winget install --id Microsoft.VisualStudio.Community -e --override "--add Microsoft.VisualStudio.Workload.NetWeb --includeRecommended --passive"` | Abrirlo; en Ayuda, Acerca de, versión 18.x |
| PostgreSQL 18 | La base de datos | `winget install --id PostgreSQL.PostgreSQL.18 -e` | `psql --version` |
| Herramienta de EF Core por consola | Migraciones sin Visual Studio | `dotnet tool install --global dotnet-ef` | `dotnet ef --version` (debe decir 11.x) |

Notas:

- Visual Studio: el `--override` agrega la carga de trabajo "Desarrollo de
  ASP.NET y web". Si ya tenías Visual Studio 2026, abre el Visual Studio
  Installer, pulsa Actualizar y, en Modificar, revisa que esa carga de trabajo
  esté marcada. Si al crear un proyecto no aparece .NET 11 en la lista de
  frameworks, es porque falta actualizar Visual Studio.
- `dotnet-ef`: si ya la tenías en una versión anterior, actualízala con
  `dotnet tool update --global dotnet-ef`. Debe ser de la misma versión mayor
  que EF Core (11).
- PostgreSQL: el instalador pide una contraseña para el usuario `postgres`.
  Guárdala, la necesitas en el siguiente paso. Deja el puerto 5432. Si
  `psql --version` no funciona después de reabrir la consola, agrega
  `C:\Program Files\PostgreSQL\18\bin` al PATH: tecla Windows, "Editar las
  variables de entorno del sistema", Variables de entorno, en "Path" de tu
  usuario, Nuevo, pegar la ruta.

### Certificado de desarrollo HTTPS

La API corre con HTTPS también en tu PC. Una sola vez:

```powershell
dotnet dev-certs https --trust
```

Acepta la ventana que aparece.

### Base de datos y usuario de la aplicación

En PowerShell:

```powershell
psql -U postgres
```

Pide la contraseña de `postgres`. Dentro de `psql`:

```sql
CREATE ROLE hoteles_app LOGIN PASSWORD 'pon_aqui_una_clave_larga';
CREATE DATABASE hoteles OWNER hoteles_app;
\q
```

Por qué un usuario propio y no `postgres`: `postgres` es superusuario y puede
borrar cualquier base del servidor. Si alguien encuentra la cadena de conexión
de la aplicación, solo tendría acceso a la base `hoteles`. Es el principio de
mínimo privilegio, y OWASP lo pide.

Listo cuando: `psql -U hoteles_app -d hoteles` entra con la clave nueva.

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué diferencia hay entre el SDK y el runtime de .NET?
   El SDK trae el compilador y las herramientas (`dotnet build`, `dotnet new`).
   El runtime solo ejecuta aplicaciones ya compiladas. En el servidor de
   producción basta el runtime (ASP.NET Core Runtime para una API).
2. ¿Qué es una versión LTS y una STS?
   LTS (soporte largo) son las versiones pares: 3 años de parches. STS son las
   impares: 2 años. .NET 10 es LTS y .NET 11 es STS; las dos tienen soporte
   hasta noviembre de 2028.
3. ¿Por qué la aplicación no se conecta con el usuario `postgres`?
   Mínimo privilegio: si roban la cadena de conexión, el daño queda limitado a
   una base.

</details>

---

## Fase 1. Crear la solución y los proyectos

### Por qué varios proyectos y no uno solo

Con un solo proyecto nada impide que un controller escriba SQL o que una regla
del negocio dependa de HTTP. Con proyectos separados, el compilador impone las
reglas: si Domain no referencia a EF Core, es imposible usar EF Core dentro de
Domain. Es Clean Architecture, y es lo que revisa un auditor o un entrevistador.

| Proyecto | Plantilla | Qué va ahí |
|---|---|---|
| `Hoteles.Domain` | Biblioteca de clases | Entidades y reglas del negocio: `Reserva`, `Habitacion`, "no se puede reservar en el pasado". |
| `Hoteles.Application` | Biblioteca de clases | Casos de uso: "registrar reserva", "listar hoteles". Define interfaces que implementa Infrastructure. |
| `Hoteles.Infrastructure` | Biblioteca de clases | EF Core, el `DbContext`, correo, pasarela de pago. Todo lo que habla con el exterior. |
| `Hoteles.Migrations.PostgreSql` | Biblioteca de clases | Las migraciones generadas para PostgreSQL. |
| `Hoteles.Migrations.SqlServer` | Biblioteca de clases | Las migraciones generadas para SQL Server. |
| `Hoteles.Api` | API web de ASP.NET Core | Controllers, `Program.cs`, configuración. Es el que se ejecuta. |

Las migraciones van en proyectos aparte porque el SQL que generan es distinto
para cada motor (`nvarchar` en SQL Server, `character varying` en
PostgreSQL). Un solo proyecto de migraciones no sirve para los dos.

### Qué plantilla elegir para cada proyecto

| Proyecto | Escribe en el buscador de "Agregar un nuevo proyecto" | Cuándo |
|---|---|---|
| La solución | No se crea por ventana (paso 1 explica por qué) | Ahora |
| `Hoteles.Domain`, `Hoteles.Application`, `Hoteles.Infrastructure`, `Hoteles.Migrations.PostgreSql`, `Hoteles.Migrations.SqlServer` | `Biblioteca de clases` | Ahora (paso 2) |
| `Hoteles.Api` | `API web de ASP.NET Core` | Ahora (paso 3) |
| `Hoteles.UnitTests`, `Hoteles.IntegrationTests` | `xUnit`, y eliges "Proyecto de prueba xUnit" | Más adelante, con `GUIA_PRUEBAS.md` |

Las tres trampas de la ventana de plantillas:

- Hay varias "Biblioteca de clases". Cada una muestra etiquetas debajo del
  nombre (C#, Windows, Linux, Biblioteca). Elige la de C#; la de Visual
  Basic tiene otro lenguaje y no te sirve.
- La que dice "Biblioteca de clases (.NET Framework)" es para el .NET antiguo
  (4.8) y solo funciona en Windows. No ofrece .NET 11.
- Si la lista es muy larga, usa los tres filtros de arriba: Lenguaje `C#`,
  Plataforma `Todas las plataformas`, Tipo de proyecto `Biblioteca`. Para la
  API, Tipo de proyecto `Web` o `API`.

### Paso 1. Abrir Visual Studio y crear la solución

¿Por qué no "Archivo, Nuevo, Proyecto, Solución en blanco"? Porque Visual
Studio crea la solución dentro de una carpeta nueva con su nombre. Con
ubicación `hoteles` quedaría `hoteles\Hoteles\Hoteles.slnx`, y con ubicación
`backend` quedaría `backend\Hoteles\Hoteles.slnx`. Queremos
`backend\Hoteles.slnx`, con los proyectos al lado (el árbol del Mapa). Por
eso la solución se crea con un comando, pero sin salir de Visual Studio:

1. Abre Visual Studio. En la ventana de inicio, a la derecha, están "Clonar
   un repositorio", "Abrir un proyecto o una solución", "Abrir una carpeta
   local" y "Crear un proyecto". No elijas ninguno: abajo, en letras
   pequeñas, haz clic en "Continuar sin código".
2. Menú Ver, Terminal. Se abre abajo una consola "PowerShell
   para desarrolladores": es PowerShell con las herramientas de .NET ya
   cargadas.
3. Escribe:

   ```powershell
   cd C:\Users\User\source\repo-javier\hoteles\backend
   dotnet new sln -n Hoteles
   ```

   Responde `La plantilla "Archivo de la solución" se creó correctamente.`
   Desde el SDK 10 el archivo es `.slnx` (XML, más corto y fácil de leer
   en un merge que el `.sln` antiguo).
4. Menú Archivo, Abrir, Proyecto o solución (`Ctrl+Mayús+O`). Ve a
   `hoteles\backend`, elige `Hoteles.slnx` y Abrir. También vale doble clic
   sobre el archivo desde el Explorador de Windows.
5. Si no ves el Explorador de soluciones a la derecha: menú Ver, Explorador
   de soluciones (`Ctrl+Alt+L`). Debe decir "Solución 'Hoteles' (0 de 0
   proyectos)".

Listo cuando: el Explorador de soluciones muestra la solución "Hoteles"
vacía.

### Paso 2. Las bibliotecas de clases (5 proyectos)

Repite estos pasos para cada uno de `Hoteles.Domain`, `Hoteles.Application`,
`Hoteles.Infrastructure`, `Hoteles.Migrations.PostgreSql` y
`Hoteles.Migrations.SqlServer`:

1. En el Explorador de soluciones, clic derecho sobre "Solución 'Hoteles'",
   Agregar, Nuevo proyecto. Se abre la ventana "Agregar un nuevo proyecto".
2. En el buscador de arriba escribe `Biblioteca de clases`. Elige la que
   tiene la etiqueta C# y no dice ".NET Framework". Siguiente.
3. Ventana "Configure su nuevo proyecto":
   - Nombre del proyecto: `Hoteles.Domain` (con mayúsculas y el punto).
   - Ubicación: debe terminar en `hoteles\backend`. Visual Studio propone la
     carpeta de la solución; si muestra otra, corrígela con el botón de los
     tres puntos.
   - Debajo verás la ruta final, por ejemplo
     `...\hoteles\backend\Hoteles.Domain\`. Revísala antes de seguir.

   Siguiente.
4. Ventana "Información adicional": Framework `.NET 11.0` (el texto entre
   paréntesis que lo acompaña cambia según la versión de Visual Studio).
   Crear.
5. Borra `Class1.cs`: en el Explorador de soluciones, clic derecho sobre el
   archivo, Eliminar, Aceptar. Es un archivo de ejemplo.

Para comprobar que quedó bien, haz doble clic sobre el proyecto
`Hoteles.Domain` (no sobre un archivo). Se abre su `.csproj` y debe decir
`<TargetFramework>net11.0</TargetFramework>`.

Si en "Información adicional" no aparece .NET 11: Visual Studio no encuentra
el SDK 11. Cierra Visual Studio, ejecuta `dotnet --list-sdks` en PowerShell
(fase 0) y comprueba que esté la 11. Si está, actualiza Visual Studio desde
el Visual Studio Installer, porque cada versión de .NET pide una versión
mínima de Visual Studio.

Si te equivocas de plantilla o de nombre: clic derecho sobre el proyecto,
Quitar. Eso lo saca de la solución pero deja la carpeta en el disco: bórrala
también desde el Explorador de Windows y vuelve a crearlo.

### Paso 3. La API

1. Clic derecho sobre "Solución 'Hoteles'", Agregar, Nuevo proyecto.
2. En el buscador escribe `API web de ASP.NET Core` o `ASP.NET Core Web API` y elige la que tiene la
   etiqueta C#. Ojo, no elijas "API web de ASP.NET Core (AOT nativo)" ni
   "ASP.NET Core vacío": la primera quita funciones que usa EF Core y la
   segunda no trae controllers. Siguiente.
3. Nombre: `Hoteles.Api`. Ubicación: termina en `hoteles\backend`, igual que
   en el paso 2. Siguiente.
4. En "Información adicional" deja todo así:

   ![Información adicional de ASP.NET Core Web API](img/paso3.png)

   | Opción | Valor | Por qué |
   |---|---|---|
   | Framework | .NET 11.0 | La versión de toda la solución |
   | Tipo de autenticación (en algunas versiones sale mal traducido como "Authentication de campo") | Ninguno | La autenticación con JWT la escribes tú en la fase 6, para entenderla. Las otras opciones (cuentas individuales, Microsoft Entra) traen Identity o servicios de Microsoft que no usa este sistema |
   | Configurar para HTTPS | Marcado | Crea el perfil HTTPS de desarrollo y `UseHttpsRedirection`. Los tokens nunca viajan sin cifrar |
   | Habilitar compatibilidad con el contenedor | Sin marcar | Crearía un `Dockerfile` dentro de `Hoteles.Api`. El de este proyecto va en la carpeta `hoteles` y lo escribes en `GUIA_DESPLIEGUE.md`. "SO del contenedor" y "Tipo de compilación de contenedor" quedan desactivados |
   | Habilitar compatibilidad con OpenAPI | Marcado | Instala `Microsoft.AspNetCore.OpenApi`, que genera el documento `/openapi/v1.json` que leen Scalar y Swagger (fase 3) |
   | No usar instrucciones de nivel superior | Sin marcar | `Program.cs` sin `class Program` ni `Main`, como en toda la guía |
   | Utilizar controladores | Marcado | Crea la carpeta `Controllers`. Sin marcar, la plantilla usa minimal APIs |
   | Inscribirse en la orquestación de Aspire | Sin marcar | Aspire crea dos proyectos más (AppHost y ServiceDefaults) para orquestar varios servicios. Aquí hay una sola API. "Versión Aspire" queda desactivada |

   Si Framework dice ".NET 11.0 (Versión preliminar)" aunque
   `dotnet --list-sdks` muestre `11.0.100` o superior, el SDK es el estable:
   la etiqueta sale porque Visual Studio es anterior al lanzamiento de
   .NET 11. Puedes seguir igual, o actualizar Visual Studio desde el Visual
   Studio Installer para que desaparezca.
5. Crear.
6. Borra `WeatherForecast.cs` y `Controllers/WeatherForecastController.cs`.
   Son de ejemplo.
7. Clic derecho en `Hoteles.Api`, "Establecer como proyecto de inicio". Es el
   que se ejecuta con F5.

### Paso 4. Agrupar los proyectos en carpetas de solución

Con seis proyectos (y más adelante los de pruebas) el Explorador de
soluciones se llena. Una carpeta de solución los agrupa:

1. Clic derecho sobre la solución, Agregar, Nueva carpeta de solución. Nombre:
   `Capas`.
2. Otra más: `Migraciones`.
3. Arrastra `Hoteles.Domain`, `Hoteles.Application`,
   `Hoteles.Infrastructure` y `Hoteles.Api` a `Capas`, y los dos de
   migraciones a `Migraciones`.

Una carpeta de solución es solo visual: vive dentro del `.slnx` y no mueve
nada en el disco. Los proyectos siguen en `backend\Hoteles.Domain`, etc.

### Carpeta de solución o carpeta física

| | Carpeta de solución | Carpeta física |
|---|---|---|
| Dónde existe | Solo dentro de `Hoteles.slnx` | En el disco (`backend\src\...`) |
| Para qué | Ordenar el Explorador de soluciones | Ordenar el repositorio |
| Mover un proyecto | Arrastrar, no rompe nada | Cambia rutas: hay que corregir las referencias de los `.csproj`, el `.slnx` y el `Dockerfile` |

En esta guía los proyectos van directo en `backend`, sin `src`: el script de
catálogos y el `Dockerfile` usan esas rutas. Si prefieres `src`, decídelo
ahora, antes de crear nada, y ajusta esas rutas.

### Lo mismo por consola

Desde `hoteles\backend`. `-n` es el nombre del proyecto y `-o` la carpeta
donde se crea (si no la pones, usa una con el mismo nombre):

```powershell
dotnet new classlib -n Hoteles.Domain -o Hoteles.Domain
dotnet new classlib -n Hoteles.Application -o Hoteles.Application
dotnet new classlib -n Hoteles.Infrastructure -o Hoteles.Infrastructure
dotnet new classlib -n Hoteles.Migrations.PostgreSql -o Hoteles.Migrations.PostgreSql
dotnet new classlib -n Hoteles.Migrations.SqlServer -o Hoteles.Migrations.SqlServer
dotnet new webapi -n Hoteles.Api -o Hoteles.Api --use-controllers
```

Sin `-f`, `dotnet new` usa el framework del SDK más nuevo instalado (11). Para
fijarlo: `-f net11.0`.

Borrar los archivos de ejemplo:

```powershell
Remove-Item Hoteles.Domain\Class1.cs, Hoteles.Application\Class1.cs, Hoteles.Infrastructure\Class1.cs, Hoteles.Migrations.PostgreSql\Class1.cs, Hoteles.Migrations.SqlServer\Class1.cs
Remove-Item Hoteles.Api\WeatherForecast.cs, Hoteles.Api\Controllers\WeatherForecastController.cs
```

Agregar los proyectos a la solución, cada grupo en su carpeta de solución:

```powershell
dotnet sln add --solution-folder Capas Hoteles.Domain Hoteles.Application Hoteles.Infrastructure Hoteles.Api
dotnet sln add --solution-folder Migraciones Hoteles.Migrations.PostgreSql Hoteles.Migrations.SqlServer
```

El `.slnx` queda así (ábrelo con el Bloc de notas: es XML legible):

```xml
<Solution>
  <Folder Name="/Capas/">
    <Project Path="Hoteles.Api/Hoteles.Api.csproj" />
    <Project Path="Hoteles.Application/Hoteles.Application.csproj" />
    <Project Path="Hoteles.Domain/Hoteles.Domain.csproj" />
    <Project Path="Hoteles.Infrastructure/Hoteles.Infrastructure.csproj" />
  </Folder>
  <Folder Name="/Migraciones/">
    <Project Path="Hoteles.Migrations.PostgreSql/Hoteles.Migrations.PostgreSql.csproj" />
    <Project Path="Hoteles.Migrations.SqlServer/Hoteles.Migrations.SqlServer.csproj" />
  </Folder>
</Solution>
```

Comprobar qué proyectos tiene la solución:

```powershell
dotnet sln list
```

Si usas una carpeta física (`-o src\Hoteles.Domain`), ojo:
`dotnet sln add src\Hoteles.Domain` crea sola una carpeta de solución `src`
igual a la física. Para que no lo haga, usa `--in-root`; para elegir otra,
`--solution-folder`.

Para quitar un proyecto de la solución (no lo borra del disco):
`dotnet sln remove Hoteles.Domain`.

### Qué hay dentro de un .csproj

Abre `Hoteles.Domain.csproj` con doble clic sobre el proyecto:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

- `Sdk="Microsoft.NET.Sdk"`: biblioteca normal. El de la API dice
  `Microsoft.NET.Sdk.Web`, que agrega ASP.NET Core.
- `ImplicitUsings`: ya no necesitas escribir `using System;`,
  `using System.Linq;` y otros comunes en cada archivo.
- `Nullable`: el compilador te avisa si una variable puede ser `null` y la usas
  sin revisar. Evita la mayoría de los `NullReferenceException`.

### Paso 5. Reglas de calidad para toda la solución

Un aviso (warning) que nadie lee es un error que llega a producción. Aquí
pones las reglas una sola vez, en dos archivos dentro de `backend`, y valen
para los proyectos que ya existen y para los que crees después:

- `Directory.Build.props`: MSBuild lo busca solo, subiendo de carpeta en
  carpeta desde cada `.csproj`, y aplica sus propiedades a todos. Es como si
  las escribieras en cada `.csproj`.
- `.editorconfig`: reglas de estilo y de los analizadores. Visual Studio las
  respeta al escribir y al formatear (`Ctrl+K, Ctrl+D`).

Créalos desde la terminal de Visual Studio (Ver, Terminal), en la carpeta
`backend`:

```powershell
New-Item Directory.Build.props, .editorconfig
```

Luego ábrelos (Archivo, Abrir, Archivo) y pega el contenido:

#### Directory.Build.props

```xml
<Project>
  <PropertyGroup>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <AnalysisLevel>latest-recommended</AnalysisLevel>
    <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
    <NuGetAuditMode>all</NuGetAuditMode>
    <NuGetAuditLevel>low</NuGetAuditLevel>
  </PropertyGroup>
</Project>
```

| Propiedad | Qué hace | Por qué |
|---|---|---|
| `Nullable`, `ImplicitUsings` | Las mismas del `.csproj` | Así ningún proyecto nuevo se queda sin ellas |
| `TreatWarningsAsErrors` | Todo aviso detiene la compilación | Nadie puede subir código con avisos. El pipeline de CI falla y no se despliega |
| `AnalysisLevel` = `latest-recommended` | Activa las reglas recomendadas de los analizadores de .NET (CA1xxx a CA5xxx): rendimiento, globalización, seguridad, diseño | Encuentran errores que compilan pero fallan en producción |
| `EnforceCodeStyleInBuild` | Las reglas de estilo del `.editorconfig` (IDExxxx) también se revisan al compilar, no solo en el editor | El estilo no depende de quién tenga qué configurado |
| `NuGetAuditMode` = `all` y `NuGetAuditLevel` = `low` | Revisa todos los paquetes, también los que llegan de rebote, contra la base de vulnerabilidades de GitHub | Con `TreatWarningsAsErrors`, un paquete con una vulnerabilidad conocida rompe la compilación (error NU1901 a NU1904). Es el punto A06 de OWASP: componentes vulnerables |

#### .editorconfig

```ini
root = true

[*]
charset = utf-8
indent_style = space
insert_final_newline = true
trim_trailing_whitespace = true

[*.{json,xml,csproj,props,slnx,yml}]
indent_size = 2

[*.cs]
indent_size = 4
csharp_style_namespace_declarations = file_scoped:warning
# CA1716 protege a quien use la biblioteca desde Visual Basic (Set es palabra
# reservada allí). Este proyecto es solo C#, y Set<T>() es el nombre de EF Core.
dotnet_diagnostic.CA1716.severity = none

# Las migraciones las genera EF Core: no se revisan como código propio
[**/Migrations/*.cs]
generated_code = true

# En las pruebas el nombre lleva guiones bajos: Metodo_Caso_Resultado
[*Tests/**.cs]
dotnet_diagnostic.CA1707.severity = none
```

- `root = true`: Visual Studio no sigue buscando otro `.editorconfig` en las
  carpetas de arriba.
- `file_scoped:warning`: obliga a `namespace Hoteles.Domain;` (una línea) en
  vez de las llaves que meten todo el archivo un nivel adentro.
- Cada regla que se apaga lleva su motivo en un comentario. Apagar reglas sin
  explicar por qué es lo primero que observa una revisión de código.

Compila la solución (`Ctrl+Mayús+B`): con los proyectos vacíos no hay nada que
revisar y termina sin errores. Desde ahora, todo el código de esta guía
compila con estas reglas (probado con .NET 11). Cuando te salga un error
CAxxxx en tu propio código, el enlace del mensaje explica la regla y cómo
corregirla: corrígelo, no lo apagues.

Prueba que la auditoría funciona. Agrega a `Hoteles.Domain` un paquete viejo
con una vulnerabilidad conocida:

```powershell
dotnet add Hoteles.Domain package System.Text.Json --version 8.0.0
dotnet build
```

Desde el `dotnet add` ya avisa, y el build falla con
`error NU1903: Advertencia como error: El paquete "System.Text.Json" 8.0.0
tiene una vulnerabilidad de gravedad alta conocida`, con el enlace al aviso de
GitHub. También sale `NU1510`: el paquete ya viene incluido en .NET 11 y no
hace falta referenciarlo. Quítalo:

```powershell
dotnet remove Hoteles.Domain package System.Text.Json
```

Y la revisión de formato que corre el pipeline (`GUIA_DESPLIEGUE.md`, parte D):

```powershell
dotnet format Hoteles.slnx --verify-no-changes
```

No cambia nada: si algún archivo no respeta el `.editorconfig`, lista dónde y
termina con código 2. Sin `--verify-no-changes`, corrige los archivos.

Listo cuando: Compilar, Compilar solución (Ctrl+Mayús+B) termina sin errores y
el Explorador de soluciones muestra los 6 proyectos.

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué es Clean Architecture y qué problema resuelve?
   Organiza el código en capas donde las dependencias apuntan hacia el dominio.
   Las reglas del negocio no dependen de la base de datos ni del framework
   web, así que se pueden probar solas y cambiar la infraestructura sin
   tocarlas.
2. ¿Qué diferencia hay entre una solución y un proyecto?
   El proyecto se compila y produce un ensamblado. La solución solo agrupa
   proyectos para trabajarlos juntos.
3. ¿Qué hace `<Nullable>enable</Nullable>`?
   Activa los tipos de referencia anulables: `string` no puede ser `null` y
   `string?` sí. El compilador advierte cuando usas algo que podría ser `null`.
4. ¿Qué son las instrucciones de nivel superior en `Program.cs`?
   Escribir el código de arranque sin `class Program` ni `static void Main`. El
   compilador los genera por ti.
5. ¿Para qué sirve `Directory.Build.props`?
   Para poner propiedades de MSBuild una sola vez y que se apliquen a todos
   los proyectos de las carpetas de abajo. Evita que un proyecto nuevo se
   quede sin las reglas de los demás.
6. ¿Por qué activar `TreatWarningsAsErrors`?
   Porque los avisos se acumulan y nadie los lee. Como error, el código con
   avisos no compila, y el pipeline no despliega. Se activa desde el primer
   día: activarlo en un proyecto con 500 avisos no lo hace nadie.
7. ¿Cómo detectas que un paquete NuGet tiene una vulnerabilidad?
   Con la auditoría de NuGet, que corre en cada restore y compara contra la
   base de avisos de GitHub (NU1901 a NU1904). Con `NuGetAuditMode` en `all`
   revisa también las dependencias de las dependencias. A mano:
   `dotnet list package --vulnerable --include-transitive`.
8. ¿Qué es un analizador de código (Roslyn analyzer)?
   Un componente que revisa el código mientras compila y reporta problemas
   que el compilador acepta: convertir números a texto sin indicar la
   cultura, logs que arman
   arreglos sin necesidad, nombres que chocan con otros lenguajes. Las reglas
   CA son de calidad; las IDE, de estilo.

</details>

---

## Fase 2. Referenciar las capas

| Proyecto | Referencia a | Por qué |
|---|---|---|
| Domain | Nadie | El centro. No depende de nada. |
| Application | Domain | Los casos de uso trabajan con las entidades. |
| Infrastructure | Application | Implementa las interfaces que define Application (como `IAppDbContext`). Ve Domain por referencia transitiva. |
| Migrations.PostgreSql | Infrastructure | Las migraciones necesitan el `AppDbContext`. |
| Migrations.SqlServer | Infrastructure | Igual. |
| Api | Infrastructure, Migrations.PostgreSql, Migrations.SqlServer | Api arma todo al arrancar (registra los servicios). Las migraciones deben estar en la carpeta de salida para que EF Core las encuentre. |

Api no referencia a Application ni a Domain de forma directa: los ve por
transitividad a través de Infrastructure.

### En Visual Studio

Para cada fila de la tabla:

1. En el proyecto que referencia (por ejemplo `Hoteles.Application`), clic
   derecho en Dependencias, Agregar referencia de proyecto.
2. Marca el proyecto referenciado (`Hoteles.Domain`). Aceptar.

### Por consola

```powershell
dotnet add Hoteles.Application reference Hoteles.Domain
dotnet add Hoteles.Infrastructure reference Hoteles.Application
dotnet add Hoteles.Migrations.PostgreSql reference Hoteles.Infrastructure
dotnet add Hoteles.Migrations.SqlServer reference Hoteles.Infrastructure
dotnet add Hoteles.Api reference Hoteles.Infrastructure Hoteles.Migrations.PostgreSql Hoteles.Migrations.SqlServer
```

Esto agrega en el `.csproj` una línea como:

```xml
<ProjectReference Include="..\Hoteles.Domain\Hoteles.Domain.csproj" />
```

Ver las referencias de un proyecto:

```powershell
dotnet list Hoteles.Api reference
```

Quitar una referencia. Aquí hay que dar la ruta del `.csproj`; con solo el
nombre de la carpeta, el comando no la encuentra:

```powershell
dotnet remove Hoteles.Api reference Hoteles.Migrations.SqlServer\Hoteles.Migrations.SqlServer.csproj
```

### Prueba que las reglas funcionan

Intenta agregar a `Hoteles.Domain` una referencia a `Hoteles.Infrastructure`.
Sería una referencia circular: Infrastructure ya depende de Domain a través de
Application.

- En Visual Studio, el cuadro de referencias la rechaza.
- Por consola, `dotnet add Hoteles.Domain reference Hoteles.Infrastructure`
  la acepta sin avisar, pero al compilar falla con
  `error MSB4006: Existe una dependencia circular`. Quítala con
  `dotnet remove Hoteles.Domain reference Hoteles.Infrastructure\Hoteles.Infrastructure.csproj`.

En los dos casos la compilación protege la arquitectura.

Listo cuando: compila y las referencias son las de la tabla.

<details><summary>Preguntas de entrevista</summary>

1. ¿Por qué Domain no puede referenciar a Infrastructure?
   Porque Infrastructure ya depende de Domain (a través de Application) y
   sería circular. Además rompería la regla de dependencias: el dominio no
   debe saber qué base de datos se usa.
2. ¿Qué es una referencia transitiva?
   Si A referencia a B y B a C, A puede usar C sin referenciarlo. En .NET las
   referencias de proyecto son transitivas por defecto.
3. ¿Qué es la inversión de dependencias (la D de SOLID)?
   Los módulos de alto nivel (Application) no dependen de los de bajo nivel
   (Infrastructure): ambos dependen de una abstracción. Application define
   `IAppDbContext` e Infrastructure la implementa.
4. ¿Qué es la raíz de composición (composition root)?
   El único lugar donde se conectan las interfaces con sus implementaciones.
   Aquí es `Program.cs` de Api; por eso Api referencia a Infrastructure.

</details>

---

## Fase 3. Instalar los paquetes NuGet

Cada paquete va solo en el proyecto que lo usa.

| Proyecto | Paquete | Para qué |
|---|---|---|
| Application | `Microsoft.EntityFrameworkCore` | Usar `DbSet`, `ToListAsync` y LINQ en los casos de uso. Sin motor de base de datos. |
| Infrastructure | `Npgsql.EntityFrameworkCore.PostgreSQL` | Motor PostgreSQL para EF Core. |
| Infrastructure | `Microsoft.EntityFrameworkCore.SqlServer` | Motor SQL Server para EF Core. |
| Infrastructure | `EFCore.NamingConventions` | Nombres de tablas y columnas en `snake_case` (`razon_social`) en los dos motores. |
| Api | `Microsoft.EntityFrameworkCore.Design` | Lo que usan las herramientas de migraciones para leer tu `DbContext`. Sin este, `dotnet ef` falla con "doesn't reference Microsoft.EntityFrameworkCore.Design". |
| Api | `Microsoft.EntityFrameworkCore.Tools` | Los comandos `Add-Migration` y `Update-Database` de la consola de Visual Studio. |
| Api | `Scalar.AspNetCore` | Pantalla para probar la API en el navegador (reemplaza a Swagger UI). |

`Microsoft.AspNetCore.OpenApi` ya viene instalado en la API por la plantilla.

### ¿Y Swagger?

Hasta .NET 8, la plantilla de API traía Swashbuckle (Swagger). Desde .NET 9
ya no: Microsoft separó las dos cosas que hacía.

| Pieza | Qué hace | En este proyecto |
|---|---|---|
| El documento OpenAPI | Un JSON que describe todos los endpoints, sus parámetros y respuestas | `Microsoft.AspNetCore.OpenApi`, de Microsoft, ya instalado: `AddOpenApi()` y `MapOpenApi()` lo publican en `/openapi/v1.json` |
| La pantalla para probar | Lee ese JSON y arma una página con botones para llamar a la API | Scalar (`/scalar/v1`), o Swagger UI si lo prefieres |

Swashbuckle dejó de venir porque pasó años sin mantenimiento y se atrasó con
las versiones de .NET. Volvió a publicar versiones, pero el documento ya lo
genera Microsoft, así que no hace falta el paquete completo
(`Swashbuckle.AspNetCore`). Si te piden Swagger en un trabajo o te sientes más
cómodo con esa pantalla, basta con su interfaz, que lee el mismo documento:

```powershell
dotnet add Hoteles.Api package Swashbuckle.AspNetCore.SwaggerUI
```

O por ventanas: Administrar paquetes NuGet en `Hoteles.Api`, Examinar,
`Swashbuckle.AspNetCore.SwaggerUI`. Y en `Program.cs`, dentro del
`if (app.Environment.IsDevelopment())`, debajo de `MapScalarApiReference()`:

```csharp
app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Hoteles"));
```

Queda en `/swagger`. Puedes tener las dos pantallas a la vez: Scalar y
Swagger muestran los mismos endpoints porque leen el mismo JSON. Las dos van
solo en Development: en producción, la lista de endpoints le ahorra trabajo
a un atacante.

En entrevistas preguntan "¿usas Swagger?". La respuesta precisa: "OpenAPI es
la especificación; Swagger UI y Scalar son pantallas que la leen. Desde .NET 9
el documento lo genera `Microsoft.AspNetCore.OpenApi`".

Los paquetes de seguridad, logs y errores se instalan en su fase, cuando se
usan. Instalar paquetes "por si acaso" solo agrega código que nadie usa y
vulnerabilidades que hay que parchar.

### En Visual Studio

1. Clic derecho en el proyecto, Administrar paquetes NuGet.
2. Pestaña Examinar. Busca el nombre exacto del paquete.
3. A la derecha, en Versión, elige la última 11.0.x. Instalar.
4. Acepta la licencia si la pide.

### Por consola

```powershell
dotnet add Hoteles.Application package Microsoft.EntityFrameworkCore

dotnet add Hoteles.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add Hoteles.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer
dotnet add Hoteles.Infrastructure package EFCore.NamingConventions

dotnet add Hoteles.Api package Microsoft.EntityFrameworkCore.Design
dotnet add Hoteles.Api package Microsoft.EntityFrameworkCore.Tools
dotnet add Hoteles.Api package Scalar.AspNetCore
```

Sin `--version`, instala la última versión compatible. Para fijar una:
`--version 11.0.0`.

### Error común: NU1202

```
NU1202: El paquete Microsoft.EntityFrameworkCore 12.0.0 no es compatible con net11.0
```

EF Core sigue a .NET: EF Core 11 es para .NET 11 y EF Core 12 será para .NET
12. Cuando salga una versión mayor nueva, NuGet ofrecerá la última y fallará.
Solución: elige la 11.0.x en el desplegable de versión, o usa
`--version 11.0.*` por consola. Todos los paquetes de EF Core deben tener la
misma versión mayor.

### Qué cambió en el .csproj de Api

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="11.0.0">
  <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
  <PrivateAssets>all</PrivateAssets>
</PackageReference>
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="11.0.0">
  <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
  <PrivateAssets>all</PrivateAssets>
</PackageReference>
```

`PrivateAssets all` significa que el paquete solo se usa al desarrollar: no se
copia a producción ni pasa a otros proyectos. Tiene sentido: en el servidor
nadie corre `Add-Migration`. Puedes comprobarlo en la guía de despliegue: en
la carpeta publicada no aparecen esas DLL.

Listo cuando: compila y cada proyecto tiene solo sus paquetes.

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué diferencia hay entre una referencia de proyecto y un paquete NuGet?
   La referencia de proyecto apunta a código de tu solución y se compila
   junto. El paquete NuGet es una librería ya compilada que se descarga de un
   repositorio.
2. ¿Qué hace `PrivateAssets="all"`?
   Evita que el paquete pase como dependencia transitiva a otros proyectos y
   que se publique. Se usa en herramientas de desarrollo y analizadores.
3. ¿Cómo mantienes la misma versión de un paquete en varios proyectos?
   Con Central Package Management: un archivo `Directory.Packages.props` en la
   raíz con las versiones, y los `.csproj` sin versión. Aquí no hace falta
   porque cada paquete está en un solo proyecto.
4. ¿Por qué no instalar todos los paquetes al inicio?
   Cada paquete es código que hay que actualizar y vigilar por
   vulnerabilidades. Se instala cuando se usa.
5. ¿Qué diferencia hay entre OpenAPI y Swagger?
   OpenAPI es la especificación del documento que describe una API. Swagger
   era el nombre original de esa especificación y hoy es el de unas
   herramientas (Swagger UI, el editor). En .NET 9 en adelante el documento
   lo genera `Microsoft.AspNetCore.OpenApi`, y la pantalla puede ser Swagger
   UI o Scalar.

</details>

---

## Fase 4. Las primeras entidades (Domain)

Empresa y hotel son la base de todo: una empresa es dueña de uno o más hoteles
y todo lo demás (habitaciones, reservas, almacén) cuelga de un hotel.

Crea las carpetas con clic derecho en el proyecto, Agregar, Nueva carpeta. Los
archivos con clic derecho en la carpeta, Agregar, Clase.

#### Hoteles.Domain/Comun/EntidadAuditable.cs

```csharp
namespace Hoteles.Domain.Comun;

public abstract class EntidadAuditable
{
    public int UsuarioCrea { get; set; }
    public DateTime FechaCrea { get; set; }
    public int? UsuarioEdita { get; set; }
    public DateTime? FechaEdita { get; set; }
}
```

`abstract`: no se puede crear una `EntidadAuditable` sola, solo heredar de
ella. Los cuatro campos los llenará un interceptor de EF Core en una fase
posterior, para no repetirlos en cada caso de uso.

#### Hoteles.Domain/Empresas/Empresa.cs

```csharp
using Hoteles.Domain.Comun;

namespace Hoteles.Domain.Empresas;

public class Empresa : EntidadAuditable
{
    public int Id { get; private set; }
    public string Ruc { get; private set; } = "";
    public string RazonSocial { get; private set; } = "";
    public bool Activo { get; private set; } = true;

    private Empresa() { }

    public Empresa(string ruc, string razonSocial)
    {
        if (ruc.Length != 11 || !ruc.All(char.IsDigit))
            throw new ArgumentException("El RUC debe tener 11 dígitos.", nameof(ruc));
        Ruc = ruc;
        RazonSocial = razonSocial.Trim();
    }
}
```

#### Hoteles.Domain/Empresas/Hotel.cs

```csharp
using Hoteles.Domain.Comun;

namespace Hoteles.Domain.Empresas;

public class Hotel : EntidadAuditable
{
    public int Id { get; private set; }
    public int IdEmpresa { get; private set; }
    public string Nombre { get; private set; } = "";
    public string Direccion { get; private set; } = "";
    public bool Activo { get; private set; } = true;

    private Hotel() { }

    public Hotel(int idEmpresa, string nombre, string direccion)
    {
        IdEmpresa = idEmpresa;
        Nombre = nombre.Trim();
        Direccion = direccion.Trim();
    }
}
```

Por qué así:

- `private set`: nadie fuera de la clase cambia un RUC con
  `empresa.Ruc = "x"`. Los cambios pasan por métodos de la entidad, que
  validan. Es encapsulamiento.
- Constructor público con validación: es imposible crear una empresa con un
  RUC de 8 dígitos. La regla vive en un solo lugar.
- Constructor privado vacío: EF Core lo usa para crear el objeto al leer de la
  base. EF Core puede usar constructores privados; tu código no.
- `namespace Hoteles.Domain.Empresas;` con punto y coma: namespace de archivo,
  ahorra un nivel de sangría.
- Sin atributos de EF Core (`[Key]`, `[MaxLength]`): Domain no conoce EF Core.
  La configuración de tablas va en Infrastructure (fase 5).

Listo cuando: compila.

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué es un modelo de dominio anémico y uno rico?
   Anémico: clases solo con propiedades públicas y la lógica repartida en
   servicios. Rico: la entidad protege sus datos y tiene los métodos que la
   cambian con sus reglas (`reserva.Cancelar()`).
2. ¿Por qué `private set`?
   Encapsulamiento: solo la propia entidad puede cambiar su estado y así
   siempre pasa por sus validaciones.
3. ¿Cómo crea EF Core un objeto si el constructor vacío es privado?
   Con reflexión. EF Core puede llamar a constructores privados y asignar
   propiedades con `private set`.
4. ¿Qué diferencia hay entre una clase `abstract` y una `interface`?
   La clase abstracta puede tener código y estado (propiedades con valor) y
   solo se hereda de una. Una interfaz define un contrato y una clase puede
   implementar varias.

</details>

---

## Fase 5. El DbContext

### Paso 1. La interfaz en Application

#### Hoteles.Application/Comun/IAppDbContext.cs

```csharp
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Comun;

public interface IAppDbContext
{
    DbSet<Empresa> Empresas { get; }
    DbSet<Hotel> Hoteles { get; }
    DbSet<T> Set<T>() where T : class;
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
```

Application define qué necesita ("dame los hoteles y guarda cambios") sin
saber cómo se implementa. En las pruebas unitarias se puede reemplazar.

Decisión de diseño que te pueden preguntar: Application usa `DbSet` de EF
Core. Los puristas dirían que Application no debería conocer EF Core y que se
necesita un repositorio por entidad. Aquí se acepta porque `DbContext` ya es un
repositorio y una unidad de trabajo, y escribir repositorios encima solo
duplica código. Los repositorios se reservan para operaciones delicadas que se
repiten (stock, reservas).

### Paso 2. La implementación en Infrastructure

#### Hoteles.Infrastructure/Datos/AppDbContext.cs

```csharp
using Hoteles.Application.Comun;
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Infrastructure.Datos;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Hotel> Hoteles => Set<Hotel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
```

- `(DbContextOptions<AppDbContext> options)` después del nombre de la clase es
  un constructor primario (C# 12). Equivale a escribir el constructor y pasar
  `options` a la clase base.
- `sealed`: nadie hereda de esta clase. Es una buena costumbre cuando no se
  diseñó para herencia.
- `ApplyConfigurationsFromAssembly`: busca todas las clases que implementan
  `IEntityTypeConfiguration` en este proyecto. Agregas una tabla nueva sin
  tocar el `DbContext`.

#### Hoteles.Infrastructure/Datos/Configuraciones/EmpresaConfiguracion.cs

```csharp
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hoteles.Infrastructure.Datos.Configuraciones;

public sealed class EmpresaConfiguracion : IEntityTypeConfiguration<Empresa>
{
    public void Configure(EntityTypeBuilder<Empresa> builder)
    {
        builder.ToTable("empresa");
        builder.Property(x => x.Ruc).HasMaxLength(11).IsFixedLength();
        builder.Property(x => x.RazonSocial).HasMaxLength(200);
        builder.HasIndex(x => x.Ruc).IsUnique();
    }
}
```

#### Hoteles.Infrastructure/Datos/Configuraciones/HotelConfiguracion.cs

```csharp
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hoteles.Infrastructure.Datos.Configuraciones;

public sealed class HotelConfiguracion : IEntityTypeConfiguration<Hotel>
{
    public void Configure(EntityTypeBuilder<Hotel> builder)
    {
        builder.ToTable("hotel");
        builder.Property(x => x.Nombre).HasMaxLength(150);
        builder.Property(x => x.Direccion).HasMaxLength(250);
        builder.HasOne<Empresa>().WithMany().HasForeignKey(x => x.IdEmpresa).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.IdEmpresa, x.Nombre }).IsUnique();
    }
}
```

Por qué:

- `ToTable("empresa")`: tablas en singular. Sin esto, EF Core usaría el nombre
  del `DbSet` (`Empresas`).
- `HasMaxLength`: sin longitud, una cadena sería `text` en PostgreSQL y
  `nvarchar(max)` en SQL Server: más lenta de indexar y sin límite.
- `HasIndex(...).IsUnique()`: dos empresas con el mismo RUC las rechaza la
  base, aunque dos usuarios guarden al mismo tiempo. Una validación en C# sola
  no lo garantiza.
- `OnDelete(DeleteBehavior.Restrict)`: no se puede borrar una empresa que
  tiene hoteles. Sin esto, EF Core borraría los hoteles en cascada.

Listo cuando: compila.

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué es el `DbContext`?
   La sesión con la base de datos: rastrea los cambios de las entidades
   leídas y los guarda juntos en `SaveChanges`, dentro de una transacción. Es
   una unidad de trabajo (Unit of Work).
2. ¿Fluent API o Data Annotations?
   Fluent API (`IEntityTypeConfiguration`) mantiene el dominio limpio de
   detalles de la base y permite configurar cosas que los atributos no
   pueden, como índices compuestos.
3. ¿Por qué un índice único en la base y no solo validar en C#?
   Por concurrencia: dos peticiones pueden validar al mismo tiempo que el RUC
   no existe y ambas insertarlo. El índice único lo impide siempre.
4. ¿Qué es un constructor primario?
   Desde C# 12, los parámetros del constructor van junto al nombre de la clase
   y están disponibles en todo su cuerpo.

</details>

---

## Fase 6. Registrar servicios y elegir el motor

### Qué es la inyección de dependencias

Una dependencia es cualquier cosa que una clase necesita para trabajar: el
controller de hoteles necesita el `DbContext`, el login necesita el
generador de tokens. La pregunta es quién crea esa dependencia.

Sin inyección, la clase la crea ella misma:

```csharp
public sealed class HotelesController : ControllerBase
{
    private readonly AppDbContext db = new AppDbContext(/* ¿y la cadena de conexión? ¿y el motor? */);
}
```

Problemas:

- El controller tiene que saber cómo se arma un `AppDbContext`: cadena,
  motor, opciones. Si eso cambia, cambias todos los controllers.
- Queda atado a la clase concreta. No puedes darle una base falsa en una
  prueba.
- Nadie controla cuánto vive el objeto ni cuándo se libera la conexión.

Con inyección, la clase solo dice qué necesita, en el constructor, y alguien
más se lo entrega:

```csharp
public sealed class HotelesController(IAppDbContext db) : ControllerBase
```

Ese "alguien" es el contenedor de dependencias de .NET. Es como en un
restaurante: el cocinero no va al mercado; pide los ingredientes y alguien
se los trae. Si cambias de proveedor, el cocinero ni se entera.

##### Las tres partes

1. Registrar: en `Program.cs`, antes de `builder.Build()`, le dices al
   contenedor qué entregar cuando alguien pida algo.

   ```csharp
   builder.Services.AddScoped<IUsuarioActual, UsuarioActual>();
   //                         lo que se pide  lo que se entrega
   ```

2. Pedir: la clase lo declara en su constructor (o en el parámetro de una
   minimal API).
3. Resolver: en cada petición, el contenedor crea el controller. Para eso
   ve qué pide su constructor, crea esas dependencias, luego las
   dependencias de esas dependencias, y así hasta armar todo el árbol. Tú
   nunca escribes `new` para un servicio.

##### Tiempo de vida

Al registrar eliges cuánto vive cada objeto. Es la pregunta más común de
entrevista sobre este tema.

| Tiempo de vida | Cuántas instancias | Ejemplos en este sistema |
|---|---|---|
| Singleton (`AddSingleton`) | Una para toda la aplicación, desde que arranca hasta que se apaga | `GeneradorTokens`, la caché de permisos (`IMemoryCache`), la configuración |
| Scoped (`AddScoped`) | Una por petición HTTP: todos los que la pidan en la misma petición reciben la misma | `AppDbContext`, `IUsuarioActual`, los casos de uso |
| Transient (`AddTransient`) | Una nueva cada vez que alguien la pide | Clases chicas sin estado; aquí casi no se usan |

Probado con .NET 11, con una clase que pide dos veces cada tipo y muestra
el inicio de su id:

```
petición 1: singleton 7b91=7b91  scoped 1252=1252  transient cdd9/32c6
petición 2: singleton 7b91=7b91  scoped c3e1=c3e1  transient cc5c/e390
```

El Singleton es el mismo en las dos peticiones. El Scoped es el mismo dentro
de una petición y cambia en la siguiente. El Transient es distinto cada vez,
incluso dentro de la misma petición.

Cómo elegir:

- Singleton, si no guarda datos de un usuario o de una petición y es seguro
  usarlo desde varios hilos a la vez (`GeneradorTokens` solo tiene la
  configuración).
- Scoped, si guarda algo de la petición: el usuario actual, o el
  `DbContext`, que rastrea las entidades y no es seguro entre hilos.
- Transient, si es liviano y no guarda nada. Ante la duda entre Scoped y
  Transient, Scoped.

La regla que no se rompe: un servicio no puede depender de otro que viva
menos que él. Si un Singleton recibe un Scoped, se queda con el de la
primera petición para siempre: el `DbContext` de Ana terminaría atendiendo
a todos los usuarios. Se llama dependencia cautiva. Probado con .NET 11: en
Development la aplicación ni arranca y dice `Cannot consume scoped service
'PorPeticion' from singleton 'Cautivo'`; en Production no lo revisa y
arranca igual, así que el error aparecería con datos reales. Por eso se
prueba en Development antes de desplegar.

##### Errores que vas a ver

| Mensaje | Causa | Solución |
|---|---|---|
| `Unable to resolve service for type 'X' while attempting to activate 'Y'` | `Y` pide `X` en su constructor y `X` no está registrado | Registrar `X` en `Program.cs` o en `AddInfrastructure` |
| `No service for type 'X' has been registered` | Lo mismo, pidiéndolo con `GetRequiredService<X>()` | Igual |
| `Cannot consume scoped service 'X' from singleton 'Y'` | Dependencia cautiva | Que `Y` sea Scoped, o que pida `IServiceScopeFactory` y cree su propio alcance |
| `A circular dependency was detected` | `A` pide `B` y `B` pide `A` | Una de las dos clases hace demasiado: sepárala |

##### Más de una implementación

Si registras dos clases para la misma interfaz, por ejemplo dos formas de
enviar correo:

```csharp
builder.Services.AddScoped<ICorreo, SmtpCorreo>();
builder.Services.AddScoped<ICorreo, ApiCorreo>();
```

Probado con .NET 11:

- Quien pide `ICorreo` recibe la última registrada: `ApiCorreo`.
- Quien pide `IEnumerable<ICorreo>` recibe las dos, en orden de registro.
- Para elegir una por nombre están los servicios con clave (desde .NET 8):

```csharp
builder.Services.AddKeyedScoped<ICorreo, SmtpCorreo>("smtp");
// y quien la usa:
public sealed class EnviarComprobante([FromKeyedServices("smtp")] ICorreo correo);
```

Aquí el correo será uno solo, elegido por configuración, así que basta un
registro. Pero conviene saber que existe.

##### Inyección de dependencias, inversión de dependencias e inversión de control

Las tres suenan igual y las preguntan juntas:

| Concepto | Qué es | Dónde está aquí |
|---|---|---|
| Inversión de control (IoC) | La idea general: tu código no controla el flujo ni crea sus piezas; el framework te llama a ti. | ASP.NET Core crea tus controllers y llama a sus métodos. |
| Inversión de dependencias (la D de SOLID) | Un principio de diseño: los módulos de alto nivel dependen de abstracciones, no de clases concretas. | Application define `IAppDbContext`; Infrastructure lo implementa. |
| Inyección de dependencias (DI) | La técnica: las dependencias llegan desde fuera, por el constructor. | El contenedor le pasa `IAppDbContext` al controller. |

La inyección es la herramienta con la que se cumple la inversión de
dependencias, y las dos son una forma de inversión de control.

Lo que se evita: pedir servicios a mano con
`HttpContext.RequestServices.GetService<X>()` dentro del código. Eso se
llama service locator y esconde lo que la clase necesita: ya no se ve en el
constructor, y la prueba falla en tiempo de ejecución en vez de al compilar.

Respuesta corta de entrevista: "La inyección de dependencias es que una
clase recibe lo que necesita desde fuera, normalmente por el constructor, en
vez de crearlo ella. En ASP.NET Core se registran los servicios en el
contenedor con su tiempo de vida (Singleton, Scoped o Transient) y el
contenedor arma el árbol de objetos en cada petición. Desacopla las clases
de las implementaciones concretas, permite cambiar una implementación en un
solo lugar y probar con dobles".

### Paso 1. El registro de Infrastructure

#### Hoteles.Infrastructure/DependencyInjection.cs

```csharp
using Hoteles.Application.Comun;
using Hoteles.Infrastructure.Datos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hoteles.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string motor, string cadena)
    {
        services.AddDbContext<AppDbContext>(opciones =>
        {
            switch (motor)
            {
                case "PostgreSql":
                    opciones.UseNpgsql(cadena, x => x.MigrationsAssembly("Hoteles.Migrations.PostgreSql"));
                    break;
                case "SqlServer":
                    opciones.UseSqlServer(cadena, x => x.MigrationsAssembly("Hoteles.Migrations.SqlServer"));
                    break;
                default:
                    throw new InvalidOperationException($"Motor de base de datos no soportado: {motor}");
            }
            opciones.UseSnakeCaseNamingConvention();
        });

        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
        return services;
    }
}
```

- `this IServiceCollection services`: método de extensión. Permite escribir
  `builder.Services.AddInfrastructure(...)` en `Program.cs`, como si fuera un
  método de `IServiceCollection`.
- `MigrationsAssembly`: le dice a EF Core en qué proyecto buscar las
  migraciones de cada motor.
- `AddDbContext` registra el contexto como Scoped: una instancia por petición
  HTTP. Todo lo que pasa en una petición comparte el mismo contexto y la misma
  transacción.
- La segunda línea hace que quien pida `IAppDbContext` reciba ese mismo
  `AppDbContext` de la petición, no uno nuevo.
- Infrastructure recibe el motor y la cadena como texto y no lee la
  configuración. Así no depende de cómo la API guarda su configuración.

### Paso 2. Program.cs

#### Hoteles.Api/Program.cs

```csharp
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

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

Dos partes:

1. Antes de `builder.Build()`: registras servicios en el contenedor de
   inyección de dependencias.
2. Después: armas el pipeline, los pasos por los que pasa cada petición
   (middleware), en orden. El orden importa: la autenticación va antes de la
   autorización, y las dos antes de los controllers.

Si falta la configuración, la aplicación se detiene al arrancar con un mensaje
claro, en vez de fallar en la primera petición.

### Qué es el pipeline y qué es un middleware

En una entrevista, "pipeline" puede referirse a dos cosas. Si no está claro,
pregunta cuál:

| Pipeline | Qué es | Dónde está en estas guías |
|---|---|---|
| De peticiones (request pipeline) | La cadena de pasos por la que pasa cada petición HTTP dentro de ASP.NET Core, desde que llega hasta que sale la respuesta. | Aquí, en esta sección. |
| De CI/CD | La automatización que, en cada `git push`, compila, corre las pruebas y despliega en el servidor. | `GUIA_DESPLIEGUE.md`, parte D. |

El pipeline de peticiones se arma en `Program.cs`, después de
`builder.Build()`. Cada paso de esa cadena es un middleware. Respuesta corta
de entrevista: "El pipeline de ASP.NET Core es la secuencia ordenada de
middlewares que procesa cada petición HTTP. La petición los recorre en el
orden en que se registraron y la respuesta vuelve en orden inverso. Cada
middleware puede actuar antes y después del siguiente, o cortar la cadena y
responder".

Un middleware, entonces, es un paso por el que pasa cada petición HTTP.
ASP.NET Core encadena varios en el orden en que los escribes en `Program.cs`
(con `app.Use...`).

Cada middleware recibe la petición y decide:

1. Hacer algo antes (leer cabeceras, validar el token, empezar a medir el
   tiempo).
2. Pasarla al siguiente con `await next(context)`, o cortarla y responder él
   mismo (por ejemplo, 401 si no hay token).
3. Hacer algo después, cuando la respuesta ya viene de regreso (registrar en
   el log, comprimir).

La petición entra en orden y la respuesta sale en orden inverso, como capas
de una cebolla:

```
petición  --> HttpsRedirection --> Autenticación --> Autorización --> Controller
respuesta <-- HttpsRedirection <-- Autenticación <-- Autorización <--
```

Por eso el orden importa:

| Orden | Middleware | Por qué en ese lugar |
|---|---|---|
| 1 | Manejo de errores (`UseExceptionHandler`) | Primero, para atrapar las excepciones de todos los que vienen después. |
| 2 | `UseHttpsRedirection` | Antes de procesar nada, se redirige a HTTPS. |
| 3 | `UseStaticFiles` | Un archivo estático (el frontend) se entrega aquí y corta: no pasa por autenticación ni controllers. |
| 4 | `UseCors` | Antes de la autenticación, para responder las consultas previas del navegador. |
| 5 | `UseAuthentication` | Lee el token y dice quién es el usuario. |
| 6 | `UseAuthorization` | Decide si ese usuario puede entrar. Necesita saber quién es, por eso va después de la autenticación. |
| 7 | `MapControllers` | Al final, el endpoint que atiende. |

Si pones `UseAuthorization` antes de `UseAuthentication`, la autorización ve
siempre un usuario anónimo y responde 401 aunque el token sea válido. Es un
error clásico.

### Ejercicio: tu propio middleware

Para entenderlo, escribe uno que mida cuánto tarda cada petición.

#### Hoteles.Api/Middleware/MedirTiempoMiddleware.cs

```csharp
using System.Diagnostics;

namespace Hoteles.Api.Middleware;

public sealed partial class MedirTiempoMiddleware(RequestDelegate next, ILogger<MedirTiempoMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var ruta = context.Request.Path;           // antes: se lee aquí porque los siguientes pueden cambiarla
        var reloj = Stopwatch.StartNew();

        await next(context);                       // pasa al siguiente middleware

        reloj.Stop();                              // después: la respuesta ya está armada
        LogRespuesta(logger, context.Request.Method, ruta, context.Response.StatusCode, reloj.ElapsedMilliseconds);
    }

    // El generador de código de .NET escribe el cuerpo de este método al compilar
    [LoggerMessage(Level = LogLevel.Information, Message = "{Metodo} {Ruta} respondió {Estado} en {Ms} ms")]
    private static partial void LogRespuesta(ILogger logger, string metodo, PathString ruta, int estado, long ms);
}
```

En `Program.cs`, primero de todos, justo después de `var app = builder.Build();`:

```csharp
app.UseMiddleware<MedirTiempoMiddleware>();
```

Y agrega `using Hoteles.Api.Middleware;` arriba. Ejecuta con F5, llama a
`/api/hoteles` desde Scalar y mira la ventana de salida de Visual Studio (o la
consola): verás `GET /api/hoteles respondió 200 en 15 ms`.

Las reglas de un middleware escrito como clase:

- Recibe `RequestDelegate next` en el constructor: es "el siguiente".
- Tiene un método `InvokeAsync(HttpContext context)` (o `Invoke`).
- Se crea una sola vez al arrancar, como un Singleton. Por eso no debe
  recibir servicios Scoped (como `IAppDbContext`) en el constructor: se los
  pide como parámetro de `InvokeAsync`, que sí se resuelve en cada petición.

Por qué el log usa `[LoggerMessage]` y no `logger.LogInformation(...)`
directo: `LogInformation` arma un arreglo con los cuatro valores en cada
petición, aunque el nivel Information esté apagado. Con `[LoggerMessage]`,
.NET genera al compilar un método que primero pregunta si el nivel está
activo y no arma nada si no lo está. En un middleware que corre en cada
petición se nota. Las reglas de calidad de la fase 1 (CA1848) marcan como
error la otra forma. Por eso la clase es `partial`: el generador escribe la
otra mitad.

Para algo corto no hace falta una clase. Este corta la petición y responde él
mismo, sin llamar a `next` (es solo para probar; bórralo después):

```csharp
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api/mantenimiento"))
    {
        context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        await context.Response.WriteAsync("En mantenimiento");
        return;                                    // no llama a next: el controller nunca se entera
    }
    await next(context);
});
```

En la fase 9, `UseSerilogRequestLogging` de Serilog hace lo mismo que
`MedirTiempoMiddleware` y más, y ahí borras el tuyo.

### Middleware o filtro

ASP.NET Core tiene otro mecanismo parecido: los filtros de MVC (como el
`FiltroValidaPermisoMenu` de zenda).

| | Middleware | Filtro |
|---|---|---|
| Dónde corre | En toda petición, antes de saber qué controller la atiende | Solo en peticiones que llegan a un controller |
| Qué ve | `HttpContext`: ruta, cabeceras, cuerpo | Además, el controller, la acción, sus parámetros y el resultado |
| Para qué | Lo que vale para todo: errores, HTTPS, autenticación, logs, compresión | Lo que depende de la acción: validar el modelo, permisos por acción, transformar el resultado |

### Use, Run y Map

| Método | Qué hace |
|---|---|
| `app.Use(...)` | Agrega un middleware que puede llamar al siguiente. |
| `app.Run(...)` | Agrega un middleware final: nunca llama al siguiente. |
| `app.Map("/ruta", ...)` | Abre una rama del pipeline solo para las rutas que empiezan así. |
| `app.UseWhen(condición, ...)` | Agrega middlewares solo cuando se cumple la condición, y luego vuelve al pipeline principal. |

### Autenticación y autorización

Es de lo que más preguntan, casi siempre junto con middleware. Esta sección
es para entenderlo; el código completo (login, refresh token, permisos) va en
la parte de Seguridad, porque sin login todavía no hay tokens.

##### La diferencia

| | Autenticación (authentication) | Autorización (authorization) |
|---|---|---|
| Pregunta | ¿Quién eres? | ¿Qué puedes hacer? |
| Cuándo | Primero | Después, ya sabiendo quién es |
| En .NET | `AddAuthentication` + `UseAuthentication` | `AddAuthorization` + `UseAuthorization` |
| Resultado | Llena `HttpContext.User` (un `ClaimsPrincipal`) | Deja pasar o corta la petición |
| Si falla | 401 Unauthorized: no hay token, venció o la firma no cuadra | 403 Forbidden: sé quién eres, pero no tienes permiso |

Ojo con los nombres: el código 401 se llama "Unauthorized" pero en realidad
significa "no autenticado". Es un nombre histórico del estándar HTTP y lo
preguntan para ver si lo sabes.

Respuesta corta de entrevista: "La autenticación identifica al usuario y la
autorización decide qué puede hacer. En ASP.NET Core son dos middlewares: el
de autenticación valida la credencial, por ejemplo el JWT del header
`Authorization: Bearer`, y llena `HttpContext.User` con sus claims; el de
autorización lee los atributos `[Authorize]` del endpoint y evalúa sus
políticas contra ese usuario. Si no hay usuario válido responde 401, y si lo
hay pero no cumple la política, 403. La autenticación va antes porque la
autorización necesita saber quién es".

##### Las piezas de .NET

| Pieza | Qué es |
|---|---|
| Claim | Un dato sobre el usuario dentro del token: `sub` (su id), `rol`, `id_empresa`. |
| `ClaimsIdentity` | Un conjunto de claims validado por un esquema. `IsAuthenticated` es true si vino de una credencial válida. |
| `ClaimsPrincipal` | El usuario de la petición (`HttpContext.User`, o `User` dentro del controller). Puede tener varias identidades. |
| Esquema (scheme) | La forma de autenticar: `JwtBearer`, `Cookies`, OpenID Connect. Cada uno tiene su handler. Puede haber varios en la misma API. |
| Challenge | Lo que hace el esquema cuando falta autenticación: con JWT responde 401 con el header `WWW-Authenticate`; con cookies, redirige al login. |
| Forbid | Lo que hace cuando el usuario está autenticado pero no autorizado: 403. |
| Política (policy) | Una regla con nombre (`"reservas.crear"`) formada por uno o varios requisitos. |
| Requisito y handler | El requisito dice qué se exige (`PermisoRequisito`); el handler (`AuthorizationHandler<T>`) decide si el usuario lo cumple. |
| `IAuthorizationService` | Para autorizar desde el código, cuando la decisión depende del dato (ver más abajo). |

##### Qué es un claim

Un claim (afirmación) es un dato sobre el usuario que alguien de confianza
garantiza. Es un par tipo y valor: `sub = 7`, `rol = 2`, `emp = 1`. La
comparación clásica es el DNI: el Reniec afirma tu nombre y tu fecha de
nacimiento, y el banco le cree al documento sin llamar al Reniec. Aquí la API
afirma "este es el usuario 7, de la empresa 1" al firmar el token, y en cada
petición le cree al token porque la firma es suya.

En .NET un claim es un objeto `Claim` con `Type` (el nombre), `Value` (el
valor, siempre texto), `ValueType` e `Issuer` (quién lo emitió). Los claims
de una credencial forman una `ClaimsIdentity`, y las identidades del usuario
forman el `ClaimsPrincipal` que ves en `User`.

Hay tres clases de claims en un JWT:

| Clase | Ejemplos | Quién los define |
|---|---|---|
| Registrados | `iss`, `sub`, `aud`, `exp`, `nbf`, `iat`, `jti` | El estándar del JWT (RFC 7519). Las librerías ya los validan. |
| Públicos | `email`, `name`, `given_name` | Una lista común registrada en IANA, para que distintos sistemas se entiendan. |
| Privados | `rol`, `emp`, `sid` | Tú, para tu aplicación. Cortos, porque viajan en cada petición. |

Un rol no es algo distinto: es un claim más. `User.IsInRole("2")` solo
busca un claim cuyo tipo sea el `RoleClaimType` configurado (aquí, `rol`).
Por eso a esto se le llama autorización basada en claims, y la de roles es un
caso particular.

Un claim solo es confiable porque la firma lo protege. La regla que sale de
ahí: la empresa, el usuario y el rol se leen del token, nunca del cuerpo de
la petición. Si `POST /api/hoteles` recibiera `idEmpresa` en el JSON,
cualquiera podría crear hoteles en una empresa ajena cambiando un número.

Para no leer claims sueltos por todo el código, Application define qué
necesita saber del usuario y Api lo implementa leyendo los claims:

#### Hoteles.Application/Comun/IUsuarioActual.cs

```csharp
namespace Hoteles.Application.Comun;

public interface IUsuarioActual
{
    int Id { get; }
    int IdRol { get; }
    int IdEmpresa { get; }
}
```

#### Hoteles.Api/Seguridad/UsuarioActual.cs

```csharp
using System.Globalization;
using System.Security.Claims;
using Hoteles.Application.Comun;

namespace Hoteles.Api.Seguridad;

public sealed class UsuarioActual(IHttpContextAccessor accesor) : IUsuarioActual
{
    private ClaimsPrincipal Usuario =>
        accesor.HttpContext?.User ?? throw new InvalidOperationException("No hay una petición HTTP en curso.");

    public int Id => LeerEntero("sub");
    public int IdRol => LeerEntero("rol");
    public int IdEmpresa => LeerEntero("emp");

    private int LeerEntero(string claim) =>
        int.Parse(Usuario.FindFirstValue(claim)
            ?? throw new UnauthorizedAccessException($"El token no trae el claim {claim}."),
            CultureInfo.InvariantCulture);
}
```

Se registra en `Program.cs`:

```csharp
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioActual>();
```

Por qué así:

- Application no sabe de HTTP ni de claims, solo de `IUsuarioActual`. En
  las pruebas unitarias le pasas uno falso con `IdEmpresa = 1`, sin armar
  un token.
- Es el mismo patrón de puertos y adaptadores que `IAppDbContext`: la
  interfaz donde se usa y la implementación en el borde.
- `FindFirstValue` devuelve el valor del primer claim con ese nombre, o
  `null` si no está. Que falte `emp` no debería pasar nunca con un token
  firmado por ti, así que es un error, no un caso normal.

Dos cosas más que suelen preguntar:

- `IClaimsTransformation` permite agregar claims después de la
  autenticación, leyéndolos de la base en cada petición. Aquí no se usa: los
  permisos ya se leen con caché en `PermisoHandler`.
- `[Authorize(Policy = ...)]` con `RequireClaim("emp")` exige que el claim
  exista; con `RequireClaim("emp", "1")`, además, que tenga ese valor.

##### Cómo se registra con JWT

Así se verá en `Program.cs` en la parte de Seguridad (no lo escribas
todavía: el `FallbackPolicy` bloquearía `HotelesController` hasta que exista
el login). Necesita el paquete `Microsoft.AspNetCore.Authentication.JwtBearer`.

```csharp
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.MapInboundClaims = false;            // deja "sub" y "rol" con su nombre original
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = builder.Configuration["Jwt:Emisor"],
            ValidAudience = builder.Configuration["Jwt:Audiencia"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Clave"]!)),
            ClockSkew = TimeSpan.FromSeconds(30),     // por defecto son 5 minutos
            NameClaimType = "sub",
            RoleClaimType = "rol"
        };
    });

builder.Services.AddAuthorization(opciones =>
{
    // Todo endpoint exige usuario autenticado, salvo los que digan [AllowAnonymous]
    opciones.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
```

Qué valida el middleware de autenticación en cada petición, sin que escribas
nada más:

1. La firma: el token se firmó con tu clave. Si alguien cambia un solo
   carácter (por ejemplo, su rol), la firma ya no cuadra y responde 401.
2. El emisor (`iss`) y la audiencia (`aud`): el token lo emitió tu API y es
   para tu aplicación, no para otra que use la misma clave.
3. La vigencia (`exp` y `nbf`), con una tolerancia de `ClockSkew` por la
   diferencia de relojes entre servidores. Los 5 minutos por defecto alargan
   la vida de un token robado; 30 segundos alcanzan.

Por qué cada opción:

- `MapInboundClaims = false`: por defecto .NET renombra los claims del JWT a
  los tipos largos de Microsoft (`sub` pasa a
  `http://schemas.xmlsoap.org/.../nameidentifier`). Apagarlo hace que leas
  `User.FindFirst("sub")` con el mismo nombre que pusiste al crear el token.
- `RoleClaimType = "rol"`: le dice a .NET en qué claim está el rol, para que
  funcionen `User.IsInRole("admin")` y `[Authorize(Roles = "admin")]`.
- `FallbackPolicy`: sin ella, un endpoint al que olvidaste ponerle
  `[Authorize]` queda público. Con ella, todo exige login y lo público se
  marca a propósito con `[AllowAnonymous]` (login, reserva web, webhook de
  pago). Es más seguro equivocarse cerrando que abriendo.

El orden en el pipeline:

```csharp
app.UseAuthentication();   // primero: ¿quién es?
app.UseAuthorization();    // después: ¿puede?
```

Probado con .NET 11: invertidos, un token válido recibe 401, porque la
autorización mira un usuario todavía anónimo. Si no llamas a ninguno de los
dos, `WebApplication` los agrega solo al inicio del pipeline (desde .NET 7);
llamarlos tú deja claro el orden y te permite poner `UseCors` antes.

##### Cuatro formas de autorizar

| Forma | Ejemplo | Cuándo |
|---|---|---|
| Por autenticación | `[Authorize]` | Basta con estar logueado. |
| Por rol | `[Authorize(Roles = "admin")]` | Reglas fijas por rol. Aquí casi no sirve, porque los permisos se editan por rol desde la pantalla. |
| Por política | `[Authorize(Policy = "reservas.crear")]` | Lo que usa este sistema: la política consulta los permisos del rol en la base, con caché. |
| Por recurso | `await autorizacion.AuthorizeAsync(User, hotel, "MismaEmpresa")` | Cuando la decisión depende del dato: un usuario con permiso para ver hoteles solo puede ver los de su empresa. El atributo no conoce el hotel; el código sí, después de leerlo. |

En este sistema se combinan dos: la política dice si el rol puede crear
reservas, y el filtro por `id_empresa` y `id_hotel` (o la autorización por
recurso) evita que vea los datos de otra empresa. Saltarse la segunda es el
error número uno de OWASP: Broken Access Control (pedir `/api/hoteles/15` y
recibir el hotel de otra empresa porque solo se revisó el rol).

##### Token de acceso y token de refresco

El login entrega dos tokens, cada uno con un trabajo distinto. Con uno solo
habría que elegir entre dos males: si dura mucho, un token robado sirve por
días; si dura poco, el recepcionista vuelve a escribir su contraseña cada 15
minutos.

| | Token de acceso (el normal o inicial) | Token de refresco (refresh token) |
|---|---|---|
| Para qué | Entrar a cada endpoint de la API | Pedir un token de acceso nuevo cuando vence el anterior, sin volver a escribir la contraseña |
| Formato | JWT firmado: lleva datos adentro | Texto al azar de 64 bytes: no lleva nada adentro |
| Cómo lo valida la API | Revisa la firma y la fecha, sin ir a la base | Busca su hash en la base |
| Duración | 15 minutos | 12 horas, contadas desde el login |
| Cómo viaja | Header `Authorization: Bearer ...` en cada petición | Cookie `__Host-refresco`, solo la usa `POST /api/auth/refrescar` |
| Dónde lo guarda el frontend | En memoria (una variable de JavaScript) | No lo guarda él: lo guarda el navegador en la cookie, y JavaScript no puede leerla |
| Dónde lo guarda el servidor | En ningún lado | Su hash SHA-256, en la tabla `token_refresco` |
| Cómo se revoca | No se puede: vale hasta que vence | Se marca revocado en la base y deja de servir al instante |

##### El flujo en un turno de trabajo

Primero, tres cosas distintas que se confunden:

| Qué | Qué es | Cuándo nace | Cuánto vive |
|---|---|---|---|
| La sesión | Una fila en la tabla `sesion` | Una sola vez, en el login | 12 horas, no se renueva |
| El token de refresco | La llave para pedir tokens de acceso | En el login, y uno nuevo en cada refresco | Hasta que se usa una vez |
| El token de acceso | El pase para cada petición | En el login, y uno nuevo en cada refresco | 15 minutos |

La sesión es la que manda: los dos tokens se renuevan una y otra vez, pero
siempre dentro de la misma sesión, y cuando la sesión vence, ya no hay
renovación posible.

Ana entra a trabajar a las 8:00 en recepción. Así le van cambiando los
tokens durante el turno.

Cómo leer los nombres de los diagramas:

| Nombre | Qué es | Ejemplo real |
|---|---|---|
| A | Un token de acceso (el JWT de 15 minutos) | `eyJhbGciOiJIUzI1NiIs...` |
| R | Un token de refresco (el texto al azar de la cookie) | `k3Jx9_Qm2vT...` |
| El número | El orden en que se crearon en la sesión | 1 es el del login, 2 el del primer refresco, 3 el del segundo |

Entonces:

- A1 es el primer token de acceso, el que entrega el login. A2 es el que
  llega en el primer refresco, A3 en el segundo, y así.
- R1 es el primer token de refresco, el del login. R2 llega en el primer
  refresco, R3 en el segundo.
- Rn es "el último que haya", sin importar cuántos van.
- Cada refresco entrega un par nuevo: gastas R1 y recibes A2 y R2; gastas
  R2 y recibes A3 y R3. Por eso el número de A siempre va uno adelante del
  de R que se gastó.

Los nombres son solo para el ejemplo: en la realidad cada token es un texto
largo distinto, y ni la API ni la base los numeran.

```
 HORA    QUÉ PASA                               SESIÓN           REFRESCO   ACCESO
 ------  -------------------------------------  ---------------  ---------  -------------
 08:00   Ana escribe usuario y contraseña       se CREA          R1 nuevo   A1 nuevo
         (POST /api/auth/login)                 vence a las 20:00           vence 08:15

 08:00   Ana trabaja: cada petición lleva A1.   sigue            R1         A1
 a 08:15 La API revisa la firma de A1, sin
         consultar la base.

 08:15   A1 venció: la API responde 401.        sigue            R1 usado   A2 nuevo
         El frontend llama solo, sin que Ana                     R2 nuevo   vence 08:30
         se entere, a POST /api/auth/refrescar.
         El navegador agrega R1 (la cookie).

 08:30   Vence A2. Se refresca con R2.          sigue            R2 usado   A3 nuevo
                                                                 R3 nuevo   vence 08:45

  ...    Lo mismo cada 15 minutos.              sigue            ...        ...

 10:00   Ana recarga la página (F5): se pierde  sigue            Rn usado   nuevo
         el token de acceso de la memoria.                       Rn+1 nuevo
         Al abrir, el frontend refresca con
         la cookie y Ana sigue trabajando.

 20:00   Vence la sesión. El refresco falla     VENCIDA          no sirve   no sirve
         con 401 y Ana vuelve al login.
```

Si Ana cierra sesión antes, por ejemplo a las 14:00, la sesión queda
revocada y la cookie se borra: desde ese momento ningún token de refresco de
esa sesión sirve. El token de acceso que tenía en memoria vale como máximo
los minutos que le faltaban, y el frontend lo descarta al salir.

Lo mismo en forma de conversación entre el navegador y la API:

```
 NAVEGADOR                                          API                                  BASE DE DATOS
     |                                               |                                        |
     |  1. POST /login (usuario y contraseña) ------>|                                        |
     |                                               |-- verifica la contraseña (BCrypt) ---->|
     |                                               |-- crea la sesión (vence en 12 h) ----->|
     |                                               |-- guarda el hash de R1 --------------->|
     |<------ token A1 en el cuerpo, R1 en cookie ---|                                        |
     |                                               |                                        |
     |  2. GET /api/reservas + A1 ------------------>|  revisa la firma de A1                 |
     |<---------------------------- 200 con datos ---|  (no consulta la base)                 |
     |                                               |                                        |
     |  ... pasan 15 minutos, A1 vence ...           |                                        |
     |                                               |                                        |
     |  3. GET /api/reservas + A1 ------------------>|                                        |
     |<------------------------------- 401 ----------|                                        |
     |                                               |                                        |
     |  4. POST /refrescar (cookie R1, la manda solo)|                                        |
     |   ------------------------------------------->|-- busca el hash de R1 ---------------->|
     |                                               |-- R1 usado, guarda el hash de R2 ----->|
     |<------ token A2 en el cuerpo, R2 en cookie ---|                                        |
     |                                               |                                        |
     |  5. Repite el GET con A2 -------------------->|                                        |
     |<---------------------------- 200 con datos ---|                                        |
```

Y si alguien robó R1 y lo usa después de que Ana ya recibió R2:

```
 LADRÓN: POST /refrescar con R1  -->  API: "R1 ya se usó"  -->  revoca la sesión entera
                                                                 (el ladrón y Ana van al login)
```

La API no sabe quién de los dos es el ladrón, así que corta a ambos. Ana
pierde un minuto volviendo a entrar; el ladrón pierde el acceso.

##### Qué se guarda en la base y qué viaja

Son dos tablas, no tres. El token de acceso no se guarda en ningún lado: la
API lo valida con su firma, y por eso no necesita consultar la base en cada
petición.

| | ¿Tabla? | Qué se guarda | Qué viaja por la red |
|---|---|---|---|
| Sesión | Sí, `sesion` | Quién, cuándo empezó, cuándo vence, si se cerró | Nada. Solo su id, dentro del token de acceso (claim `sid`) |
| Token de refresco | Sí, `token_refresco` | Solo el hash SHA-256, nunca el token | El token completo, en la cookie, solo hacia y desde `/api/auth/login`, `/refrescar` y `/logout` |
| Token de acceso | No | Nada | El token completo, en el header `Authorization` de cada petición |

Así se ven las tablas a las 08:31, con Ana ya en su segundo refresco:

Tabla `sesion` (una fila por login):

| id | id_usuario | fecha_inicio | expira | revocada_en | ip |
|---|---|---|---|---|---|
| b5ca795c-... | 7 | 08:00 | 20:00 | (vacío) | 190.42.10.5 |

Tabla `token_refresco` (una fila por cada R creado):

| id | id_sesion | hash | creado_en | usado_en |
|---|---|---|---|---|
| 1 | b5ca795c-... | hash de R1 | 08:00 | 08:15 |
| 2 | b5ca795c-... | hash de R2 | 08:15 | 08:30 |
| 3 | b5ca795c-... | hash de R3 | 08:30 | (vacío: es el vigente) |

A1, A2 y A3 no aparecen en ninguna tabla. Las filas de R1 y R2 no se borran
al usarse: se quedan con `usado_en` lleno, porque así la API reconoce un
token viejo si alguien lo reutiliza. Un proceso de limpieza borra las
sesiones vencidas hace más de unos días.

Qué viaja en cada momento:

| Momento | El navegador manda | La API devuelve |
|---|---|---|
| Login | Usuario y contraseña en el cuerpo (JSON) | A1 en el cuerpo, más los datos para mostrar (nombre, rol, hoteles). R1 en el header `Set-Cookie` |
| Petición normal | A1 en el header `Authorization: Bearer A1` (la cookie también viaja, pero aquí la API no la lee) | Los datos pedidos |
| Refrescar | Nada a mano: el navegador agrega la cookie con R1 | A2 en el cuerpo, R2 en `Set-Cookie` (reemplaza a R1 en el navegador) |
| Logout | A2 en el header, y la cookie con el R vigente | 204, y un `Set-Cookie` que borra la cookie |

Ojo con la cookie: con `Path = "/"`, que exige el prefijo `__Host-`, el
navegador la manda en todas las peticiones a la API, no solo en `/refrescar`.
No importa, porque la API solo la lee en esos tres endpoints, y en el resto
autentica con el header. Lo que nunca hace el frontend es leerla: es
`HttpOnly`.

Y lo que guarda cada lado:

| Dónde | Qué guarda |
|---|---|
| Memoria del frontend (una variable) | El A vigente. Se pierde al recargar la página, y por eso se refresca al abrir |
| Cookie del navegador | El R vigente. JavaScript no la puede leer |
| Base de datos | La sesión y los hashes de los R. Ni un A, ni un R completo |

##### Cómo se relacionan las tablas (script de PostgreSQL)

Una empresa tiene roles y usuarios; cada usuario tiene un rol. Cada login
crea una sesión, y cada refresco crea un token de refresco dentro de esa
sesión:

```text
empresa 1 ---- n rol
empresa 1 ---- n usuario n ---- 1 rol
usuario 1 ---- n sesion  1 ---- n token_refresco
```

Ana con dos turnos: 2 filas en `sesion`, y en cada una unas 48 filas en
`token_refresco` si trabaja las 12 horas.

Este script no lo ejecutas tú: las migraciones de EF Core crean estas tablas
a partir de las entidades y sus configuraciones (fase de Seguridad). Sirve
para ver qué debe quedar en la base, y para comparar con lo que genera
`Script-Migration`. Las columnas de auditoría (`usuario_crea`, `fecha_crea`,
...) se omiten para que se lean las relaciones.

```sql
CREATE TABLE empresa (
    id           integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    ruc          char(11)     NOT NULL UNIQUE,
    razon_social varchar(200) NOT NULL,
    activo       boolean      NOT NULL DEFAULT true
);

CREATE TABLE rol (
    id         integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_empresa integer     NOT NULL REFERENCES empresa (id),
    nombre     varchar(50) NOT NULL,
    UNIQUE (id_empresa, nombre),
    UNIQUE (id, id_empresa)              -- para la FK compuesta de usuario
);

CREATE TABLE usuario (
    id              integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_empresa      integer      NOT NULL REFERENCES empresa (id),
    id_rol          integer      NOT NULL,
    correo          varchar(150) NOT NULL UNIQUE,
    hash_contrasena varchar(100) NOT NULL,   -- BCrypt, nunca la contraseña
    activo          boolean      NOT NULL DEFAULT true,
    FOREIGN KEY (id_rol, id_empresa) REFERENCES rol (id, id_empresa)
);

CREATE TABLE sesion (
    id           uuid         PRIMARY KEY,   -- el claim sid; lo genera la API
    id_usuario   integer      NOT NULL REFERENCES usuario (id),
    fecha_inicio timestamptz  NOT NULL,
    expira       timestamptz  NOT NULL,      -- fecha_inicio + 12 h, no cambia
    revocada_en  timestamptz,                -- vacía mientras la sesión vive
    motivo       varchar(30),                -- logout, reutilizacion, cambio_clave
    ip           varchar(45),                -- 45 caracteres alcanzan para IPv6
    agente       varchar(300),               -- navegador (User-Agent)
    CHECK (expira > fecha_inicio)
);
CREATE INDEX ix_sesion_id_usuario ON sesion (id_usuario);

CREATE TABLE token_refresco (
    id        bigint      GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_sesion uuid        NOT NULL REFERENCES sesion (id) ON DELETE CASCADE,
    hash      char(64)    NOT NULL UNIQUE,   -- SHA-256 en hexadecimal
    creado_en timestamptz NOT NULL,
    usado_en  timestamptz                    -- vacío: es el vigente
);
CREATE INDEX ix_token_refresco_id_sesion ON token_refresco (id_sesion);
CREATE UNIQUE INDEX ux_token_refresco_vigente
    ON token_refresco (id_sesion) WHERE usado_en IS NULL;
```

Por qué cada decisión:

| Decisión | Por qué |
|---|---|
| `sesion.id` es `uuid` y no un número | Viaja en el token de acceso (claim `sid`). Un número correlativo deja adivinar cuántas sesiones hay y cuál es la siguiente. La API lo crea con `Guid.CreateVersion7()`, que es ordenado por tiempo y no fragmenta el índice |
| `expira` se guarda y no se calcula | Fija las 12 h en el login. Si mañana cambias `HorasSesion`, las sesiones abiertas no cambian |
| `revocada_en` en vez de borrar la fila | El logout y la reutilización cierran la sesión, pero la fila queda para auditar quién entró, desde qué IP y por qué se cerró |
| `hash` es `char(64)` y `UNIQUE` | SHA-256 da 32 bytes, 64 caracteres en hexadecimal. El índice único hace que buscar el token al refrescar sea inmediato |
| Índice único filtrado `WHERE usado_en IS NULL` | Una sesión no puede tener dos tokens vigentes. Si un error del código intenta crear el segundo, la base lo rechaza |
| `ON DELETE CASCADE` solo en `token_refresco` | El proceso de limpieza borra la sesión vencida y sus tokens se van con ella. Usuario, rol y empresa no se borran en cascada: borrar un usuario no debe llevarse nada en silencio |
| Índices en `id_usuario` e `id_sesion` | PostgreSQL no crea índice en las llaves foráneas por sí solo. Sin ellos, "cerrar todas las sesiones de Ana" o la cascada recorren la tabla entera |
| FK compuesta `(id_rol, id_empresa)` | La base rechaza un usuario con el rol de otra empresa, aunque el código se equivoque |
| `timestamptz` | Guarda el instante exacto. El servidor en UTC y Ana en Lima ven la misma hora sin confusiones |

Lo que hace la API con estas tablas:

```sql
-- Login: una sesión y su primer token
INSERT INTO sesion (id, id_usuario, fecha_inicio, expira, ip, agente)
VALUES (@sid, @id_usuario, now(), now() + interval '12 hours', @ip, @agente);
INSERT INTO token_refresco (id_sesion, hash, creado_en) VALUES (@sid, @hash_r1, now());

-- Refresco: buscar el token por su hash, con su sesión y su usuario
SELECT t.id, t.usado_en, s.id AS id_sesion, s.expira, s.revocada_en,
       u.id AS id_usuario, u.id_rol, u.id_empresa, u.activo
FROM token_refresco t
JOIN sesion  s ON s.id = t.id_sesion
JOIN usuario u ON u.id = s.id_usuario
WHERE t.hash = @hash;

-- Si está vigente: marcarlo usado. Devuelve 1 fila; si devuelve 0, otra pestaña ganó
UPDATE token_refresco SET usado_en = now() WHERE id = @id AND usado_en IS NULL;
-- y crear el siguiente R en la misma transacción
INSERT INTO token_refresco (id_sesion, hash, creado_en) VALUES (@sid, @hash_nuevo, now());

-- Si ya estaba usado (reutilización) o en el logout: cerrar la sesión entera
UPDATE sesion SET revocada_en = now(), motivo = 'reutilizacion' WHERE id = @sid;

-- Limpieza diaria (Hangfire): sesiones vencidas hace más de 7 días
DELETE FROM sesion WHERE expira < now() - interval '7 days';
```

En C# no escribirás este SQL: lo hace EF Core con LINQ. El `UPDATE ...
WHERE usado_en IS NULL` sí conviene escribirlo con `ExecuteUpdateAsync`,
porque así la condición la evalúa la base y no la memoria de la API.

Probado en PostgreSQL 18 con las filas de las 08:31:

| Prueba | Resultado |
|---|---|
| Buscar R3 por su hash | Trae el token, la sesión (vence 20:00) y el usuario con su rol y empresa |
| Crear un segundo token vigente en la misma sesión | Error: viola `ux_token_refresco_vigente` |
| Dos pestañas marcan R3 como usado a la vez | La primera actualiza 1 fila, la segunda 0 |
| Usuario de la empresa 2 con el rol de la empresa 1 | Error: viola la llave foránea compuesta |
| Reutilización de R1 | La sesión queda con `revocada_en` y motivo `reutilizacion` |
| Borrar la sesión vencida | Sus tres tokens se borran con ella |

En SQL Server cambian los tipos: `uniqueidentifier` en vez de `uuid`,
`datetimeoffset` en vez de `timestamptz`, `bit` en vez de `boolean` e
`IDENTITY(1,1)` en vez de `GENERATED ALWAYS AS IDENTITY`. El índice filtrado
y la FK compuesta funcionan igual. EF Core genera cada versión desde la
misma configuración.

##### Por qué esas duraciones

Token de acceso, 15 minutos:

- Es la ventana de uso si alguien lo roba (un script inyectado que lee la
  memoria, un log que lo imprimió). Como no se puede revocar, esa ventana
  tiene que ser corta.
- Refrescarlo cada 15 minutos cuesta una consulta por índice, nada.
- Menos de 5 minutos no aporta seguridad real y multiplica los refrescos;
  además se acerca a las diferencias de reloj entre servidores.
- Más de una hora alarga la ventana de robo sin ganar nada.
- Que dure 15 minutos no retrasa los cambios de permisos: los permisos se
  leen de la base con caché, no del token. Lo que sí tarda hasta 15 minutos
  es bloquear a un usuario, salvo que su sesión se revoque y se valide en
  cada petición (pregunta 20).

Token de refresco, 12 horas desde el login:

- Equivale a un turno de recepción. El personal entra una vez al empezar el
  turno y no vuelve a escribir la contraseña.
- Las computadoras de recepción las comparten varias personas. Una sesión
  olvidada abierta se cierra sola al terminar el turno.
- Las 12 horas son absolutas: rotar el token no las extiende. Así, quien
  robe un refresh token no puede estirar la sesión para siempre refrescando
  cada rato.
- No hay "recordarme por 30 días": este sistema maneja dinero, stock y datos
  de huéspedes en computadoras compartidas. Para una app de redes sociales
  sería otra decisión.

Las dos duraciones van en `appsettings.json`, para ajustarlas sin compilar.

##### Qué variables lleva cada token

El token de acceso lleva solo lo que la API necesita en cada petición sin ir
a la base:

| Claim | Ejemplo | Para qué |
|---|---|---|
| `iss` (emisor) | `hoteles-api` | Que lo emitió tu API |
| `aud` (audiencia) | `hoteles-web` | Que es para tu aplicación y no para otra con la misma clave |
| `iat` (emitido) | `1796516453` | Cuándo se creó (segundos desde 1970) |
| `nbf` (no antes de) | `1796516453` | Desde cuándo vale |
| `exp` (vence) | `1796517353` | Hasta cuándo vale: `iat` + 900 segundos |
| `sub` (sujeto) | `"7"` | Id del usuario: lo usan la auditoría (`usuario_crea`) e `IUsuarioActual` |
| `rol` | `"2"` | Id del rol, para buscar sus permisos. Es el id y no el nombre porque los roles se crean y renombran desde la pantalla |
| `emp` | `"1"` | Id de la empresa, para el filtro multiempresa de cada consulta |
| `sid` (sesión) | `"b5ca795c-..."` | Id de la sesión: une el token de acceso con su sesión, para cerrarla o revisarla |
| `jti` (id del token) | `"284f4693-..."` | Id único de este token, por si algún día hace falta una lista de tokens revocados |

Lo que no lleva, y por qué:

| No lleva | Motivo |
|---|---|
| Contraseña, DNI, correo | El JWT se lee sin clave: cualquiera lo decodifica en jwt.io |
| Permisos | Cambiarían en la base y el token seguiría con los viejos hasta vencer |
| Lista de hoteles del usuario | Un administrador puede tener muchos; el token crecería y viaja en cada petición. El hotel va en la petición y se valida contra `usuario_hotel` (con caché) |
| Nombre para mostrar | No lo usa la API. El frontend lo recibe en la respuesta del login |

El token de refresco no lleva variables. Es un número al azar; los datos
están en la base, en dos tablas:

| Tabla | Columnas | Para qué |
|---|---|---|
| `sesion` | `id` (uuid, el `sid`), `id_usuario`, `fecha_inicio`, `expira` (inicio + 12 h), `revocada_en`, `motivo`, `ip`, `agente` | Una fila por login. Revocarla cierra la sesión entera |
| `token_refresco` | `id`, `id_sesion`, `hash` (único), `creado_en`, `usado_en` | Una fila por cada token de refresco emitido. El usado se conserva para detectar si alguien lo reutiliza |

Por qué se guarda el hash SHA-256 y no el token: si roban un respaldo de la
base, los hashes no sirven para entrar. Y por qué SHA-256 y no BCrypt, como
las contraseñas: BCrypt es lento a propósito para que adivinar una contraseña
humana cueste mucho, pero un token de 64 bytes al azar no se puede adivinar
(son 2 elevado a 512 posibilidades). Además, BCrypt usa una sal distinta en
cada hash, así que no podrías buscar el token por su hash con un índice.

##### Cómo se crean

La configuración, en `Hoteles.Api/appsettings.json` (sin la clave):

```json
"Jwt": {
  "Emisor": "hoteles-api",
  "Audiencia": "hoteles-web",
  "MinutosAcceso": 15,
  "HorasSesion": 12
}
```

La clave de firma va en secretos de usuario, como la contraseña de la base.
Genera una al azar en PowerShell:

```powershell
$b = New-Object byte[] 64; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); [Convert]::ToBase64String($b)
```

Copia el resultado (88 caracteres) y guárdalo, desde `hoteles\backend`:

```powershell
dotnet user-secrets set "Jwt:Clave" "lo_que_salio" --project Hoteles.Api
```

En el servidor va en la variable de entorno `Jwt__Clave`. HS256 exige una
clave de al menos 256 bits (32 bytes). Si es más corta, el login falla con
500 y el error `IDX10653: The encryption algorithm 'HS256' requires a key
size of at least '256' bits`. Si la clave se filtra, cualquiera puede
fabricar tokens de administrador: se cambia, y todos los tokens de acceso
vigentes dejan de servir.

#### Hoteles.Infrastructure/Seguridad/GeneradorTokens.cs

```csharp
using System.Buffers.Text;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Hoteles.Infrastructure.Seguridad;

public sealed class JwtOpciones
{
    public required string Emisor { get; init; }
    public required string Audiencia { get; init; }
    public required string Clave { get; init; }
    public int MinutosAcceso { get; init; } = 15;
    public int HorasSesion { get; init; } = 12;
}

public sealed class GeneradorTokens(IOptions<JwtOpciones> opciones)
{
    private readonly JwtOpciones op = opciones.Value;

    // Token de acceso: un JWT firmado que la API valida sola, sin ir a la base.
    public string CrearTokenAcceso(int idUsuario, int idRol, int idEmpresa, Guid idSesion)
    {
        var ahora = DateTime.UtcNow;
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = op.Emisor,
            Audience = op.Audiencia,
            IssuedAt = ahora,
            NotBefore = ahora,
            Expires = ahora.AddMinutes(op.MinutosAcceso),
            Claims = new Dictionary<string, object>
            {
                ["sub"] = idUsuario.ToString(CultureInfo.InvariantCulture),
                ["rol"] = idRol.ToString(CultureInfo.InvariantCulture),
                ["emp"] = idEmpresa.ToString(CultureInfo.InvariantCulture),
                ["sid"] = idSesion.ToString(),
                ["jti"] = Guid.NewGuid().ToString()
            },
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(op.Clave)),
                SecurityAlgorithms.HmacSha256)
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    // Token de refresco: 64 bytes al azar, sin datos adentro. A la base va solo su hash.
    public static (string Token, string Hash) CrearTokenRefresco()
    {
        var token = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(64));
        return (token, Hashear(token));
    }

    public static string Hashear(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
```

Por qué cada detalle:

- `RandomNumberGenerator` y no `Random`: `Random` es predecible si conoces
  algunos valores; `RandomNumberGenerator` es criptográfico.
- `Base64Url` y no `Base64`: el Base64 normal usa `+`, `/` y `=`, que dan
  problemas en cookies y URLs.
- `DateTime.UtcNow`: los tokens usan hora universal. Con la hora local, un
  servidor en otra zona horaria rechazaría tokens válidos.
- `IOptions<JwtOpciones>`: el patrón Options lee la sección `Jwt` de la
  configuración en una clase tipada, en vez de textos sueltos. Se registra en
  `Program.cs` con
  `builder.Services.Configure<JwtOpciones>(builder.Configuration.GetSection("Jwt"))`.

El refresh token se entrega en la cookie, al hacer login y al refrescar:

```csharp
response.Cookies.Append("__Host-refresco", refresco, new CookieOptions
{
    HttpOnly = true,
    Secure = true,
    SameSite = SameSiteMode.Strict,
    Path = "/",
    Expires = expiraSesion
});
```

| Opción | Qué hace |
|---|---|
| `HttpOnly` | JavaScript no puede leerla: un script inyectado (XSS) no se la lleva |
| `Secure` | Solo viaja por HTTPS |
| `SameSite = Strict` | El navegador no la manda si la petición viene de otro sitio: corta el CSRF |
| Prefijo `__Host-` | El navegador la rechaza si no tiene `Secure`, `Path=/` y ningún `Domain`: un subdominio no puede pisarla |
| `Expires` | Vence con la sesión, a las 12 horas del login |

Probado con .NET 11: el token sale con `exp - iat = 900` (15 minutos), la
API lo valida y `User` trae los claims con su nombre original, y la cookie
llega como
`__Host-refresco=...; expires=...; path=/; secure; samesite=strict; httponly`.

##### El recorrido completo

1. Login (`POST /api/auth/login`): verifica la contraseña con BCrypt, crea
   la fila de `sesion` (expira en 12 horas) y la primera de `token_refresco`.
   Responde el token de acceso en el cuerpo y el de refresco en la cookie.
2. Cada petición: el frontend manda el token de acceso en el header.
3. A los 15 minutos la API responde 401. El frontend llama una sola vez a
   `POST /api/auth/refrescar`; el navegador agrega la cookie solo.
4. Refrescar: calcula el hash de la cookie y lo busca en `token_refresco`.
   - Si existe, no fue usado y la sesión sigue vigente: lo marca usado
     (`usado_en`), crea otro token de refresco para la misma sesión, sin
     cambiar `expira`, y entrega un token de acceso nuevo. Esto es la
     rotación.
   - Si ya fue usado: alguien está repitiendo un token viejo, porque el
     dueño legítimo ya tiene el nuevo. Uno de los dos es un ladrón y no se
     sabe cuál, así que se revoca la sesión entera y los dos vuelven al
     login. Esto es la detección de reutilización.
   - Si la sesión venció o fue revocada: 401 y al login.
5. Recargar la página borra la memoria y con ella el token de acceso. Al
   arrancar, el frontend llama a `refrescar`: si la cookie sigue vigente,
   entra sin pedir la contraseña.
6. Logout: marca la sesión como revocada y borra la cookie.

Un caso que te pueden preguntar: dos pestañas abiertas refrescan al mismo
tiempo con el mismo token. La segunda llega con un token ya usado y la
detección de reutilización cerraría la sesión. Se evita con un margen de
pocos segundos para el token recién reemplazado, o haciendo que una sola
pestaña refresque y avise a las otras. Se resuelve en la parte de Seguridad.

Sobre guardar y revocar:

- Un JWT está firmado, no cifrado: cualquiera puede leer su contenido en
  jwt.io. La firma solo impide modificarlo.
- El frontend no guarda los tokens en `localStorage`, porque un script
  inyectado (XSS) los leería. El de acceso vive en memoria y el de refresco
  en la cookie `HttpOnly`.
- Un JWT no se puede "borrar": vale hasta que vence. Por eso dura poco, el
  logout revoca la sesión en la base y lo que debe cambiar al instante (los
  permisos) se lee de la base, no del token.

##### Dónde entra cada cosa en el pipeline

```
petición
  --> UseAuthentication   valida el JWT; si es válido llena User, si no, lo deja anónimo (no corta)
  --> UseAuthorization    lee [Authorize] del endpoint:
                            sin usuario y sin [AllowAnonymous]  --> 401 (Challenge)
                            usuario que no cumple la política   --> 403 (Forbid)
  --> Controller          solo llega si pasó las dos
```

Un detalle que suele sorprender: el middleware de autenticación no corta la
petición aunque el token sea inválido. Solo deja al usuario como anónimo. El
que responde 401 es el de autorización, si el endpoint exigía usuario. Por
eso `/api/auth/login`, con `[AllowAnonymous]`, funciona aunque llegue un token
vencido.

`[Authorize]` parece un filtro de MVC, pero desde ASP.NET Core 3.0 lo evalúa
el middleware `UseAuthorization` leyendo los metadatos del endpoint. Por eso
funciona igual en controllers, minimal APIs (`.RequireAuthorization()`) y hubs
de SignalR.

### CORS

CORS (Cross-Origin Resource Sharing) es la forma en que el servidor le dice
al navegador qué otros sitios pueden leer sus respuestas.

##### El problema que resuelve

El navegador aplica la política del mismo origen (same-origin policy): el
JavaScript de una página solo puede leer respuestas de su mismo origen. El
origen es esquema, dominio y puerto, los tres:

| Página | Llama a | ¿Mismo origen? |
|---|---|---|
| `https://hoteles.com` | `https://hoteles.com/api/hoteles` | Sí |
| `https://hoteles.com` | `http://hoteles.com/api` | No: cambia el esquema |
| `https://hoteles.com` | `https://api.hoteles.com` | No: cambia el dominio |
| `http://localhost:5173` | `https://localhost:7001` | No: cambian el esquema y el puerto |

Sin esa política, una página maliciosa abierta en otra pestaña podría leer
con tu sesión los datos de la API. CORS es la excepción controlada: la API
responde con el header `Access-Control-Allow-Origin` diciendo qué orígenes
sí pueden leer.

##### Lo que más se confunde

- CORS no protege tu API. Lo aplica el navegador, no el servidor. Probado
  con .NET 11: un GET desde un origen no permitido igual llega a la API y se
  responde con 200; lo único que pasa es que la respuesta no trae el header,
  y el navegador no deja que el JavaScript la lea. Postman, curl o un script
  en un servidor ignoran CORS por completo. Lo que protege la API es la
  autenticación y la autorización.
- CORS no evita el CSRF. Un formulario de otro sitio puede enviar un POST
  aunque no pueda leer la respuesta. Al CSRF lo corta `SameSite=Strict` en
  la cookie.
- Un error de CORS en la consola del navegador muchas veces esconde otro
  error. Si la API responde 401 o 500 sin el header de CORS, el navegador
  muestra "blocked by CORS policy" en vez del 401. Mira la pestaña Red antes
  de tocar la configuración de CORS.

##### La consulta previa (preflight)

Antes de ciertas peticiones, el navegador pregunta primero con un `OPTIONS`:

```
OPTIONS /api/reservas
Origin: https://app.mihotel.com
Access-Control-Request-Method: POST
Access-Control-Request-Headers: authorization, content-type
```

Y solo si la respuesta lo permite, manda el POST de verdad. La hace cuando la
petición no es "simple": métodos `PUT` o `DELETE`, el header `Authorization`
o `Content-Type: application/json`. En esta API eso es casi todo, porque
todas las peticiones llevan el token.

La respuesta del preflight, probada con .NET 11:

```
HTTP/1.1 204 No Content
Access-Control-Allow-Origin: https://app.mihotel.com
Access-Control-Allow-Methods: GET,POST,PUT,DELETE
Access-Control-Allow-Headers: Authorization,Content-Type,Idempotency-Key
Access-Control-Allow-Credentials: true
Access-Control-Max-Age: 600
```

`Max-Age` le dice al navegador que guarde esa respuesta 10 minutos y no
pregunte antes de cada petición.

##### En este sistema casi no hace falta

- En producción, la API sirve el frontend desde `wwwroot` (GUIA_DESPLIEGUE,
  parte A). Página y API tienen el mismo origen, así que no hay CORS.
- En desarrollo, Vite corre en `http://localhost:5173` y la API en otro
  puerto: son orígenes distintos. La solución es el proxy de Vite (en
  GUIA_FRONTEND): el navegador le pide todo a Vite y Vite reenvía `/api` a
  la API. Para el navegador es un solo origen, y la cookie del refresh token
  funciona igual que en producción.

Solo lo configuras si algún día el frontend se publica en otro dominio (por
ejemplo, `app.mihotel.com` y la API en `api.mihotel.com`). Entonces:

```csharp
builder.Services.AddCors(opciones => opciones.AddPolicy("Frontend", politica => politica
    .WithOrigins(builder.Configuration.GetSection("Cors:Origenes").Get<string[]>() ?? [])
    .WithMethods("GET", "POST", "PUT", "DELETE")
    .WithHeaders("Authorization", "Content-Type", "Idempotency-Key")
    .AllowCredentials()
    .SetPreflightMaxAge(TimeSpan.FromMinutes(10))));
```

```csharp
app.UseCors("Frontend");          // antes de la autenticación
app.UseAuthentication();
app.UseAuthorization();
```

Y en `appsettings.json`, la lista de orígenes:

```json
"Cors": {
  "Origenes": [ "https://app.mihotel.com" ]
}
```

Por qué cada parte:

| Parte | Motivo |
|---|---|
| `WithOrigins` con la lista exacta | Solo esos sitios leen las respuestas. La lista va en la configuración para cambiarla por ambiente sin compilar. |
| `AllowCredentials` | Deja que el navegador mande la cookie del refresh token. Sin esto, la cookie no viaja y el refresco falla. También lo necesita SignalR. |
| Nada de `AllowAnyOrigin` | Con credenciales está prohibido por el estándar. Probado con .NET 11: lanza `InvalidOperationException: The CORS protocol does not allow specifying a wildcard (any) origin and credentials at the same time`. Y sin credenciales, abriría la lectura a cualquier sitio. |
| `WithMethods` y `WithHeaders` cerrados | Solo lo que el frontend usa de verdad. `AllowAnyHeader` también funcionaría, pero listar es más claro. |
| `UseCors` antes de `UseAuthentication` | El preflight no lleva token. Probado con .NET 11: con `UseCors` después de `UseAuthorization`, el `FallbackPolicy` responde 401 al `OPTIONS`, sin header de CORS, y el navegador lo muestra como error de CORS. En el orden correcto, hasta un 401 lleva el header y el frontend puede leerlo y refrescar el token. |

### Paso 3. appsettings.json

#### Hoteles.Api/appsettings.json

```json
{
  "BaseDatos": {
    "Motor": "PostgreSql"
  },
  "ConnectionStrings": {
    "PostgreSql": "Host=localhost;Port=5432;Database=hoteles;Username=hoteles_app",
    "SqlServer": "Server=localhost;Database=hoteles;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

Cambiar de motor es cambiar `"Motor"` a `"SqlServer"`. La cadena de
PostgreSQL no tiene contraseña a propósito: este archivo se sube a Git.

### Paso 4. La contraseña en secretos de usuario

Los secretos de usuario guardan valores fuera de la carpeta del proyecto (en
`%APPDATA%\Microsoft\UserSecrets`), así nunca llegan a Git.

En Visual Studio: clic derecho en `Hoteles.Api`, Administrar secretos de
usuario. Se abre un `secrets.json`. Escribe:

```json
{
  "ConnectionStrings": {
    "PostgreSql": "Host=localhost;Port=5432;Database=hoteles;Username=hoteles_app;Password=la_clave_de_la_fase_0"
  }
}
```

Por consola, desde `hoteles\backend`:

```powershell
dotnet user-secrets init --project Hoteles.Api
dotnet user-secrets set "ConnectionStrings:PostgreSql" "Host=localhost;Port=5432;Database=hoteles;Username=hoteles_app;Password=la_clave_de_la_fase_0" --project Hoteles.Api
```

Al arrancar, ASP.NET Core lee la configuración en este orden, y cada fuente
pisa a la anterior:

1. `appsettings.json`
2. `appsettings.Development.json` (solo en desarrollo)
3. Secretos de usuario (solo en desarrollo)
4. Variables de entorno
5. Argumentos de la línea de comandos

Por eso el valor de `secrets.json` reemplaza al de `appsettings.json`. En el
servidor no hay secretos de usuario: la cadena va en una variable de entorno
(`ConnectionStrings__PostgreSql`, con dos guiones bajos en lugar de `:`).

Listo cuando: compila.

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué diferencia hay entre Singleton, Scoped y Transient?
   Singleton: una instancia para toda la aplicación. Scoped: una por petición
   HTTP. Transient: una nueva cada vez que se pide.
2. ¿Por qué el `DbContext` es Scoped y no Singleton?
   No es seguro para hilos y acumula las entidades que rastrea. Compartido
   entre peticiones mezclaría datos de usuarios distintos y crecería sin
   límite.
3. ¿Qué pasa si un Singleton recibe un servicio Scoped?
   Se queda con la primera instancia para siempre (dependencia cautiva). En
   desarrollo, ASP.NET Core lo detecta y lanza un error al arrancar.
4. ¿Dónde guardas las contraseñas?
   En desarrollo, en secretos de usuario. En producción, en variables de
   entorno o en un almacén de secretos (Azure Key Vault, AWS Secrets
   Manager). Nunca en `appsettings.json` ni en Git.
5. ¿Qué es un middleware?
   Un componente del pipeline de ASP.NET Core por el que pasa cada petición.
   Puede hacer algo antes, pasarla al siguiente con `next` o cortarla y
   responder, y hacer algo después con la respuesta de regreso. Se ejecutan
   en el orden en que se registran y la respuesta vuelve en orden inverso.
   Ejemplos: manejo de errores, HTTPS, archivos estáticos, autenticación,
   autorización.
6. ¿Por qué importa el orden de los middlewares?
   Cada uno depende de lo que hicieron los anteriores. La autorización
   necesita saber quién es el usuario, así que va después de la
   autenticación. El manejo de errores va primero para atrapar las
   excepciones de todos.
7. ¿Qué diferencia hay entre un middleware y un filtro?
   El middleware corre en toda petición y solo ve el `HttpContext`. El filtro
   corre solo en las acciones de los controllers y ve la acción, sus
   parámetros y el resultado.
8. ¿Puede un middleware recibir un servicio Scoped en el constructor?
   No: el middleware se crea una sola vez, como un Singleton. El servicio
   Scoped se recibe como parámetro de `InvokeAsync`.
9. ¿Qué diferencia hay entre `Use` y `Run`?
   `Use` puede pasar la petición al siguiente; `Run` es terminal y nunca lo
   hace.
10. ¿Qué es el pipeline de ASP.NET Core?
    La secuencia ordenada de middlewares que procesa cada petición. Se arma en
    `Program.cs` después de `builder.Build()`; la petición entra en el orden
    de registro y la respuesta sale en orden inverso.
11. ¿Qué diferencia hay entre autenticación y autorización?
    La autenticación identifica al usuario (¿quién eres?) y la autorización
    decide qué puede hacer (¿qué puedes?). La primera llena
    `HttpContext.User`; la segunda evalúa las políticas del endpoint contra
    ese usuario.
12. ¿Cuándo responde 401 y cuándo 403?
    401 cuando no hay usuario autenticado: falta el token, venció o la firma
    no es válida. 403 cuando el usuario está autenticado pero no cumple la
    política. El 401 se llama "Unauthorized" aunque significa "no
    autenticado".
13. ¿Qué pasa si `UseAuthorization` va antes que `UseAuthentication`?
    La autorización ve un usuario anónimo y responde 401 aunque el token sea
    válido.
14. ¿El middleware de autenticación rechaza un token inválido?
    No: deja al usuario como anónimo y sigue. Quien responde 401 es la
    autorización, si el endpoint exige usuario. Por eso un endpoint con
    `[AllowAnonymous]` funciona aunque llegue un token vencido.
15. ¿Qué es un claim y qué es un `ClaimsPrincipal`?
    Un claim es un dato del usuario dentro del token (id, rol, empresa). El
    `ClaimsPrincipal` es el usuario de la petición, con una o varias
    identidades, cada una con sus claims.
16. ¿Qué diferencia hay entre autorizar por rol, por política y por recurso?
    Por rol compara un nombre fijo. Por política evalúa una regla con
    requisitos y handlers, que puede consultar la base. Por recurso decide con
    el dato ya leído (este hotel es de tu empresa), usando
    `IAuthorizationService.AuthorizeAsync`.
17. ¿Qué es la `FallbackPolicy` y por qué usarla?
    Es la política que se aplica a los endpoints sin `[Authorize]` ni
    `[AllowAnonymous]`. Con `RequireAuthenticatedUser`, olvidar el atributo
    deja el endpoint cerrado en vez de público.
18. ¿Qué valida el JWT Bearer en cada petición?
    La firma, el emisor, la audiencia y la vigencia (`exp`, `nbf`) con la
    tolerancia de `ClockSkew`, que por defecto es de 5 minutos.
19. ¿Un JWT está cifrado? ¿Qué no debe llevar?
    No, está firmado: cualquiera puede leerlo. La firma solo impide
    modificarlo. No lleva contraseñas ni datos sensibles.
20. ¿Cómo invalidas un JWT antes de que venza?
    No se puede borrar. Se usa un token de acceso corto, se revoca el refresh
    token en la base al cerrar sesión, y lo que debe cambiar al instante,
    como los permisos, se lee de la base y no del token. Si hace falta corte
    inmediato, se guarda en la base una fecha "válido desde" por usuario o
    una lista de `jti` revocados y se revisa en cada petición.
21. ¿Dónde guarda el frontend los tokens?
    No en `localStorage`, que lo lee cualquier script inyectado (XSS). El
    refresh token va en una cookie `HttpOnly`, `Secure` y `SameSite=Strict`
    con prefijo `__Host-`; el token de acceso, solo en memoria.
22. ¿`[Authorize]` es un middleware o un filtro?
    Desde ASP.NET Core 3.0 lo evalúa el middleware `UseAuthorization` leyendo
    los metadatos del endpoint. Por eso sirve igual en controllers, minimal
    APIs y hubs de SignalR.
23. ¿Por qué los permisos no van dentro del JWT?
    Porque el token sigue vigente aunque el administrador cambie los
    permisos del rol. Con el rol en el token y los permisos leídos de la base
    con caché, el cambio vale en la siguiente petición.
24. ¿Qué es Broken Access Control?
    El primer riesgo de OWASP: un usuario accede a datos o acciones que no le
    corresponden. Por ejemplo, pide `/api/hoteles/15` y recibe un hotel de
    otra empresa porque solo se revisó su rol. Se evita validando también la
    pertenencia del dato (filtro por empresa o autorización por recurso).
25. ¿Por qué dos tokens y no uno solo?
    Uno largo sirve por días si lo roban y no se puede revocar. Uno corto
    obliga a escribir la contraseña cada rato. El de acceso es corto y se
    valida sin ir a la base; el de refresco es largo, pero vive en la base y
    se revoca al instante.
26. ¿Cuánto dura cada uno y por qué?
    Acceso, 15 minutos: es la ventana de uso si lo roban, y refrescarlo es
    barato. Refresco, 12 horas absolutas desde el login: un turno de
    recepción; la sesión olvidada en una computadora compartida se cierra
    sola, y rotar no la extiende.
27. ¿Qué lleva el token de acceso y qué no?
    `iss`, `aud`, `iat`, `nbf`, `exp`, `sub` (usuario), `rol`, `emp`
    (empresa), `sid` (sesión) y `jti`. No lleva datos sensibles, porque se
    lee sin clave, ni permisos, porque cambiarían sin que el token se
    entere.
28. ¿Por qué el refresh token no es un JWT?
    No necesita llevar datos: la API siempre lo busca en la base para poder
    revocarlo. Un texto al azar es más corto y no expone nada.
29. ¿Por qué se guarda el hash del refresh token con SHA-256 y no con BCrypt?
    Con el hash, un respaldo robado no sirve para entrar. BCrypt es lento a
    propósito para contraseñas humanas; un token de 64 bytes al azar no se
    puede adivinar, y además hay que buscarlo por su hash con un índice, lo
    que la sal de BCrypt impide.
30. ¿Qué es la rotación del refresh token y la detección de reutilización?
    Cada refresco marca usado el token y entrega uno nuevo. Si llega un
    token ya usado, alguien lo copió: se revoca la sesión entera y el dueño
    y el ladrón vuelven al login.
31. ¿Qué pasa si se filtra la clave de firma?
    Cualquiera puede fabricar tokens válidos, incluso de administrador. Se
    cambia la clave (los tokens vigentes dejan de servir) y se revisa cómo se
    filtró. Por eso nunca va en `appsettings.json` ni en Git.
32. ¿Qué es un claim?
    Un dato sobre el usuario, de tipo y valor, garantizado por quien lo
    emite: `sub = 7`, `emp = 1`. La API le cree porque viene en un token con
    su firma. En .NET forman una `ClaimsIdentity` dentro del
    `ClaimsPrincipal` (`User`).
33. ¿Qué diferencia hay entre un rol y un claim?
    Un rol es un claim más, del tipo configurado en `RoleClaimType`.
    `IsInRole` solo busca ese claim. La autorización por roles es un caso
    particular de la autorización por claims.
34. ¿Por qué la empresa se lee del token y no del cuerpo de la petición?
    Porque el cuerpo lo escribe el cliente y puede cambiarlo. El claim está
    protegido por la firma. Leer `idEmpresa` del JSON permitiría crear
    datos en una empresa ajena.
35. ¿Para qué sirve `IUsuarioActual`?
    Para que Application sepa quién es el usuario sin depender de HTTP ni
    de claims. Api lo implementa leyendo `User`, y en las pruebas se usa uno
    falso.
36. ¿Qué es CORS?
    La forma en que el servidor le dice al navegador, con el header
    `Access-Control-Allow-Origin`, qué otros orígenes pueden leer sus
    respuestas. Es una excepción controlada a la política del mismo origen.
    El origen es esquema, dominio y puerto.
37. ¿CORS protege la API?
    No. Lo aplica el navegador: la petición igual llega y se procesa, solo
    que el JavaScript de otro origen no puede leer la respuesta. Postman o
    curl lo ignoran. A la API la protegen la autenticación y la
    autorización; al CSRF, la cookie `SameSite`.
38. ¿Qué es el preflight?
    Un `OPTIONS` que el navegador manda antes de una petición no simple
    (`PUT`, `DELETE`, header `Authorization`, JSON) para preguntar si está
    permitida. `Access-Control-Max-Age` guarda la respuesta para no
    preguntar cada vez.
39. ¿Por qué no se puede usar `AllowAnyOrigin` con `AllowCredentials`?
    El estándar lo prohíbe: cualquier sitio podría hacer peticiones con la
    cookie del usuario y leer la respuesta. ASP.NET Core lanza una
    excepción si los combinas.
40. ¿Dónde va `UseCors` en el pipeline?
    Antes de `UseAuthentication` y `UseAuthorization`. El preflight no lleva
    token: si la autorización va primero, responde 401 sin header de CORS y
    el navegador lo muestra como error de CORS.
41. ¿Qué es la inyección de dependencias?
    Que una clase reciba lo que necesita desde fuera, por el constructor, en
    vez de crearlo con `new`. El contenedor de .NET arma el árbol de objetos
    según lo registrado en `Program.cs`.
42. ¿Qué diferencia hay entre inversión de control, inversión de
    dependencias e inyección de dependencias?
    IoC es la idea general (el framework te llama a ti). La inversión de
    dependencias es el principio de SOLID (depender de abstracciones). La
    inyección es la técnica que lo hace posible.
43. ¿Qué es el service locator y por qué se evita?
    Pedir servicios a mano al contenedor (`GetService<X>()`) dentro del
    código. Esconde las dependencias de la clase y los errores aparecen en
    ejecución.
44. Si registras dos implementaciones de la misma interfaz, ¿cuál recibes?
    La última registrada. Con `IEnumerable<T>` recibes todas, y con
    servicios con clave (`AddKeyedScoped` y `[FromKeyedServices]`) eliges una
    por nombre.
45. ¿Por qué una dependencia cautiva no falla en producción al arrancar?
    Porque .NET solo valida los tiempos de vida al arrancar en Development.
    En Production arranca igual y el error queda escondido, por eso se
    prueba en Development antes de desplegar.
46. ¿Cómo evitas que dos pestañas refresquen con el mismo token y ambas
    reciban uno nuevo?
    Marcando el token usado con `UPDATE ... WHERE hash = @hash AND usado_en
    IS NULL`. La base bloquea la fila, y solo el primero actualiza 1 fila; el
    segundo actualiza 0 y sabe que perdió. Un índice único filtrado
    (`WHERE usado_en IS NULL`) impide además dos tokens vigentes por sesión.
47. ¿Para qué sirve una llave foránea compuesta con `id_empresa`?
    Para que la base rechace datos cruzados entre empresas, por ejemplo un
    usuario con el rol de otra empresa, aunque el código tenga un error.
48. ¿Qué es una instancia?
    Es un objeto concreto creado a partir de una clase. La clase es el molde
    (qué datos tiene y qué sabe hacer); la instancia es cada objeto real en
    memoria, con sus propios valores. `new Hotel(1, "Miraflores", "Av. Larco
    123")` y `new Hotel(1, "Cusco", "Calle Plateros 5")` son dos instancias de
    la misma clase `Hotel`: cambiar el nombre de una no toca la otra.
    Lo que es `static` pertenece a la clase y no a una instancia: se usa sin
    `new` (`GeneradorTokens.Hashear(token)`) y hay uno solo para toda la
    aplicación.
    En inyección de dependencias, el tiempo de vida dice cuántas instancias
    crea el contenedor: Singleton, una para toda la aplicación; Scoped, una
    por petición; Transient, una nueva cada vez que alguien la pide. Por eso
    el `DbContext` es Scoped: cada petición trabaja con su propia instancia y
    no se mezcla con la de otro usuario.

</details>

---

## Fase 7. La primera migración

Una migración es una clase C# que describe un cambio en la base (crear la
tabla `hotel`, agregar una columna). EF Core la genera comparando tus
entidades con la última foto del modelo (el archivo `AppDbContextModelSnapshot`).

### En Visual Studio

1. Revisa que `Hoteles.Api` sea el proyecto de inicio (en negrita en el
   Explorador de soluciones).
2. Herramientas, Administrador de paquetes NuGet, Consola del Administrador de
   paquetes.
3. Escribe:

```powershell
Add-Migration Inicial -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
Update-Database -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
```

`-Project` es dónde se guarda la migración. `-StartupProject` es el proyecto
que se ejecuta para leer la configuración y armar el `DbContext`.

La migración para SQL Server se genera igual, pidiendo el otro motor con
`-Args` (se suma a la configuración como argumento de línea de comandos, el
punto 5 de la fase 6):

```powershell
Add-Migration Inicial -Project Hoteles.Migrations.SqlServer -StartupProject Hoteles.Api -Args "--BaseDatos:Motor=SqlServer"
```

Genera la de SQL Server cada vez que generes la de PostgreSQL, así los dos
motores quedan al día. Para generarla no hace falta tener SQL Server
instalado; solo para aplicarla con `Update-Database`.

### Por consola

Desde `hoteles\backend`:

```powershell
dotnet ef migrations add Inicial --project Hoteles.Migrations.PostgreSql --startup-project Hoteles.Api
dotnet ef database update --project Hoteles.Migrations.PostgreSql --startup-project Hoteles.Api
dotnet ef migrations add Inicial --project Hoteles.Migrations.SqlServer --startup-project Hoteles.Api -- --BaseDatos:Motor=SqlServer
```

Lo que va después del `--` suelto se pasa a la aplicación.

### Qué se creó

En `Hoteles.Migrations.PostgreSql/Migrations/`:

- `2026..._Inicial.cs`: métodos `Up` (aplicar) y `Down` (revertir). Ábrelo y
  léelo: verás `CreateTable("empresa", ...)`, la FK y los índices.
- `2026..._Inicial.Designer.cs`: metadatos, no se toca.
- `AppDbContextModelSnapshot.cs`: la foto del modelo actual, para comparar en
  la próxima migración.

En la base, además de `empresa` y `hotel`, aparece
`__EFMigrationsHistory`: la lista de migraciones ya aplicadas. Así
`Update-Database` sabe cuáles faltan.

Para ver el SQL sin aplicarlo (útil para pasarlo a un DBA):

```powershell
Script-Migration -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
```

### Errores comunes

| Error | Causa | Solución |
|---|---|---|
| `El término 'Add-Migration' no se reconoce` | Falta el paquete Tools | Instalar `Microsoft.EntityFrameworkCore.Tools` en Api (fase 3). |
| `Unable to create a 'DbContext'` | El proyecto de inicio no es Api, o falta la configuración | Revisar `-StartupProject` y el mensaje interno (por ejemplo "Falta la cadena de conexión"). |
| `password authentication failed for user "hoteles_app"` | Contraseña errada en secretos | Revisar `secrets.json`. |
| `Your target project 'Hoteles.Api' doesn't match your migrations assembly` | Falta `-Project` | Agregar `-Project Hoteles.Migrations.PostgreSql`. |
| Migración equivocada, aún no aplicada | | `Remove-Migration -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api` |

Listo cuando: en psql, `psql -U hoteles_app -d hoteles` y luego `\dt`,
aparecen `empresa`, `hotel` y `__EFMigrationsHistory`.

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué es una migración y para qué sirve el snapshot?
   Una migración describe un cambio de esquema con `Up` y `Down`. El snapshot
   es el estado actual del modelo; EF Core lo compara con tus entidades para
   saber qué cambió.
2. ¿Cómo aplicas migraciones en producción?
   No con `Update-Database` desde tu PC. Se genera un script idempotente
   (`Script-Migration -Idempotent`) que revisa un DBA o corre el pipeline, o
   un ejecutable de migraciones (`dotnet ef migrations bundle`).
3. ¿Qué pasa si dos desarrolladores crean migraciones a la vez?
   Los dos snapshots chocan en Git. Uno debe borrar la suya, traer la del
   otro y volver a generarla.
4. ¿Se puede editar una migración ya aplicada en producción?
   No. Se crea una nueva que corrige. Editar la vieja deja bases distintas
   según cuándo se aplicó.

</details>

---

## Fase 8. El primer endpoint

#### Hoteles.Api/Controllers/HotelesController.cs

```csharp
using Hoteles.Application.Comun;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Api.Controllers;

[ApiController]
[Route("api/hoteles")]
public sealed class HotelesController(IAppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) =>
        Ok(await db.Hoteles.AsNoTracking().Select(h => new { h.Id, h.Nombre, h.Direccion }).ToListAsync(ct));
}
```

Por qué:

- El controller pide `IAppDbContext`, no `AppDbContext`: depende de la
  abstracción. El contenedor de dependencias le entrega la instancia de la
  petición.
- `[ApiController]`: valida el modelo solo y responde 400 si falta un dato, y
  saca los parámetros del body o la URL sin que lo indiques.
- `AsNoTracking()`: solo lectura. EF Core no guarda copia de las entidades
  para detectar cambios: más rápido y menos memoria.
- `Select(...)`: se traen solo las columnas que se muestran, y no se expone la
  entidad completa. Más adelante esto será un DTO con nombre propio.
- `CancellationToken`: si el usuario cierra el navegador, la consulta se
  cancela en la base en vez de seguir trabajando para nadie.
- `async`/`await`: mientras la base responde, el hilo atiende otras peticiones.

Este controller lee directo del contexto porque solo lista. Cuando haya reglas
(crear una reserva), la lógica va en un caso de uso de Application y el
controller solo lo llama.

### Probarlo

1. Inserta un dato de prueba en psql (todavía no hay endpoint para crear):

```sql
INSERT INTO empresa (ruc, razon_social, activo, usuario_crea, fecha_crea)
VALUES ('20123456789', 'Hoteles de Prueba SAC', true, 1, now());
INSERT INTO hotel (id_empresa, nombre, direccion, activo, usuario_crea, fecha_crea)
VALUES (1, 'Hotel Centro', 'Av. Arequipa 123, Lima', true, 1, now());
```

2. En Visual Studio, F5. Se abre el navegador.
3. Ve a `https://localhost:<puerto>/scalar/v1` (el puerto está en
   `Properties/launchSettings.json`). Abre `GET /api/hoteles`, pulsa Send.
   Debe responder 200 con el hotel.

Por consola: `dotnet run --project Hoteles.Api` y abre la misma dirección.

Listo cuando: Scalar muestra el hotel.

### Métodos HTTP

El método dice qué quiere hacer la petición con el recurso de la URL. Son
los que define el estándar (RFC 9110, más PATCH en RFC 5789):

| Método | Qué hace | Lleva cuerpo | Seguro | Idempotente | En ASP.NET Core | En este sistema |
|---|---|---|---|---|---|---|
| GET | Lee un recurso o una lista | No | Sí | Sí | `[HttpGet]` | Listados, detalle, KPI |
| HEAD | Como GET, pero sin cuerpo: solo los headers | No | Sí | Sí | `[HttpHead]` | No se usa |
| POST | Crea un recurso o ejecuta una acción | Sí | No | No | `[HttpPost]` | Crear, login, refrescar, `/{id}/cancelar`, `/{id}/restablecer` |
| PUT | Reemplaza el recurso completo | Sí | No | Sí | `[HttpPut]` | Guardar el formulario de edición |
| PATCH | Cambia solo una parte del recurso | Sí | No | No (depende) | `[HttpPatch]` | Cambiar solo el estado de una habitación |
| DELETE | Elimina el recurso | Normalmente no | No | Sí | `[HttpDelete]` | Eliminar (lógico o físico) |
| OPTIONS | Pregunta qué se permite | No | Sí | Sí | Lo atiende `UseCors` | El preflight de CORS |
| TRACE | Devuelve la petición tal como llegó, para diagnóstico | No | Sí | Sí | No se mapea | Nunca: puede filtrar cookies y headers |
| CONNECT | Abre un túnel, lo usan los proxys para HTTPS | No | No | No | No aplica | No |

Hay un método nuevo en camino, QUERY: un GET que sí lleva cuerpo, para
búsquedas con filtros muy largos. Todavía está en proceso en el IETF; por
ahora esas búsquedas van por GET con query string o por POST.

Las dos columnas que más preguntan:

- Seguro: no cambia nada en el servidor. Por eso un GET nunca debe modificar
  datos: el navegador, los buscadores y las cachés lo repiten y lo adelantan
  sin preguntar. Un `GET /api/reservas/5/cancelar` sería un error grave.
- Idempotente: hacerlo una o diez veces deja el servidor en el mismo
  estado. Importa porque la red falla y los clientes reintentan. Un PUT
  repetido guarda lo mismo; un DELETE repetido no borra dos veces. Ojo: lo
  idempotente es el estado, no la respuesta. Probado con .NET 11: el primer
  DELETE responde 204 y el segundo 404, y aun así es idempotente porque el
  recurso sigue eliminado.

POST no es idempotente: dos POST crean dos reservas. Por eso la reserva web
lleva el header `Idempotency-Key`: si el mismo pedido llega dos veces (doble
clic, reintento de la pasarela de pago), la API devuelve la respuesta de la
primera vez en vez de crear otra.

PUT o PATCH:

| | PUT | PATCH |
|---|---|---|
| Qué manda | El recurso completo | Solo lo que cambia |
| Si falta un campo | Queda vacío o en su valor por defecto | No se toca |
| Idempotente | Sí | Depende: "estado = limpieza" sí, "sumar 1 al stock" no |

Las acciones que no son editar un campo (cancelar una reserva, hacer
check-in, restablecer un catálogo) van como `POST /recurso/{id}/accion`:
disparan reglas, auditoría y notificaciones, y no son idempotentes.

Así se ve un CRUD con cada método. Es de ejemplo, con datos en memoria; no lo
agregues al proyecto (las habitaciones reales llegan después):

```csharp
public sealed record CrearHabitacion([Required, StringLength(10)] string Numero, [Range(1, 10)] int Capacidad);
public sealed record CambiarEstado([Required] string Estado);

[ApiController]
[Route("api/habitaciones")]
public sealed class HabitacionesController : ControllerBase
{
    private static readonly Dictionary<int, (string Numero, int Capacidad, string Estado)> datos = new() { [1] = ("101", 2, "libre") };

    [HttpGet]
    public IActionResult Listar() => Ok(datos.Select(d => new { Id = d.Key, d.Value.Numero }));

    [HttpGet("{id:int}")]
    public IActionResult Obtener(int id) =>
        datos.TryGetValue(id, out var h) ? Ok(new { Id = id, h.Numero, h.Capacidad, h.Estado }) : NotFound();

    [HttpPost]
    public IActionResult Crear(CrearHabitacion pedido)
    {
        if (datos.Values.Any(h => h.Numero == pedido.Numero))
            return Conflict(new ProblemDetails { Title = "La habitación ya existe." });
        var id = datos.Keys.Max() + 1;
        datos[id] = (pedido.Numero, pedido.Capacidad, "libre");
        return CreatedAtAction(nameof(Obtener), new { id }, new { Id = id, pedido.Numero });
    }

    [HttpPut("{id:int}")]
    public IActionResult Reemplazar(int id, CrearHabitacion pedido)
    {
        if (!datos.TryGetValue(id, out var actual)) return NotFound();
        datos[id] = (pedido.Numero, pedido.Capacidad, actual.Estado);
        return NoContent();
    }

    [HttpPatch("{id:int}/estado")]
    public IActionResult CambiarEstado(int id, CambiarEstado pedido)
    {
        if (!datos.TryGetValue(id, out var actual)) return NotFound();
        datos[id] = actual with { Estado = pedido.Estado };
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Eliminar(int id) => datos.Remove(id) ? NoContent() : NotFound();
}
```

Lo que respondió cada llamada, probado con .NET 11:

| Petición | Respuesta |
|---|---|
| `GET /api/habitaciones` | 200 con la lista |
| `GET /api/habitaciones/99` | 404, en formato ProblemDetails |
| `POST` con `{"numero":"102","capacidad":2}` | 201 y el header `Location: .../api/habitaciones/2` |
| El mismo POST otra vez | 409, "La habitación ya existe." |
| `POST` con `{"numero":"","capacidad":50}` | 400 con los dos errores, sin escribir una línea de validación: lo hizo `[ApiController]` con `[Required]` y `[Range]` |
| `POST` con JSON cortado | 400 con el error de lectura |
| `POST` con `Content-Type: text/plain` | 415 |
| `PUT /api/habitaciones/2` | 204 |
| `PATCH /api/habitaciones/2/estado` | 204 |
| `DELETE /api/habitaciones/2` | 204; repetido, 404 |
| `DELETE /api/habitaciones` (sin id) | 405 y el header `Allow: GET, POST` |
| `HEAD /api/habitaciones` | 405: en ASP.NET Core, `[HttpGet]` no atiende HEAD; haría falta `[HttpHead]` |
| `GET /api/nada` | 404 con token. Sin token, 401: con la `FallbackPolicy` del login, la API ni siquiera revela qué rutas existen |

### Códigos de estado

El código de la respuesta dice cómo salió la petición. El primer dígito es la
familia:

| Familia | Significa |
|---|---|
| 1xx | Informativo: la petición sigue en curso |
| 2xx | Éxito |
| 3xx | Redirección: el recurso está en otro lado, o no cambió |
| 4xx | Error del cliente: la petición está mal y repetirla igual no sirve |
| 5xx | Error del servidor: la petición estaba bien y falló el servidor |

La diferencia entre 4xx y 5xx es la que más importa: un 4xx lo corrige quien
llama; un 5xx lo corriges tú, y es el que debe despertar una alerta.

Los que existen y vale la pena conocer:

| Código | Nombre | Cuándo | En ASP.NET Core | En este sistema |
|---|---|---|---|---|
| 100 | Continue | El servidor acepta que el cliente mande un cuerpo grande | Kestrel, solo | No lo tocas |
| 101 | Switching Protocols | Se cambia de HTTP a WebSocket | Kestrel, solo | Al conectar SignalR |
| 200 | OK | Éxito con datos en la respuesta | `Ok(datos)` | GET, login, refrescar |
| 201 | Created | Se creó un recurso; el header `Location` dice dónde está | `CreatedAtAction(...)` | POST que crea |
| 202 | Accepted | Recibido, se procesará después | `Accepted()` | Reportes pesados en segundo plano |
| 204 | No Content | Éxito sin nada que devolver | `NoContent()` | PUT, PATCH, DELETE, logout |
| 206 | Partial Content | Se entrega solo una parte (rangos de un archivo) | `File(..., enableRangeProcessing: true)` | Descargas grandes, si llegan |
| 301 | Moved Permanently | El recurso se mudó para siempre | `RedirectPermanent(...)` | No |
| 302 | Found | Redirección temporal; el navegador puede cambiar POST por GET | `Redirect(...)` | No |
| 304 | Not Modified | El cliente ya tiene la versión actual (con `ETag` o fecha) | Con caché de respuestas | No por ahora |
| 307 | Temporary Redirect | Como 302, pero conserva el método y el cuerpo | `UseHttpsRedirection` usa este por defecto | De HTTP a HTTPS en desarrollo |
| 308 | Permanent Redirect | Como 301, pero conserva el método y el cuerpo | `RedirectPermanentPreserveMethod(...)` | Caddy, de HTTP a HTTPS |
| 400 | Bad Request | Datos mal formados o que no pasan la validación | `BadRequest()`, `ValidationProblem()`, o solo con `[ApiController]` | Formularios con errores |
| 401 | Unauthorized | No autenticado: sin token, vencido o falso | `Unauthorized()`, o el middleware | Token vencido: el frontend refresca |
| 403 | Forbidden | Autenticado, pero sin permiso | `Forbid()`, o el middleware | Rol sin permiso en el módulo |
| 404 | Not Found | El recurso no existe, o no es tuyo | `NotFound()` | Id inexistente o de otra empresa |
| 405 | Method Not Allowed | La ruta existe, pero no con ese método | El enrutamiento, solo | No lo devuelves tú |
| 406 | Not Acceptable | El cliente pide un formato que la API no da | Con `ReturnHttpNotAcceptable` | No |
| 409 | Conflict | Choca con el estado actual | `Conflict()` | Duplicados, habitación ocupada, `version` desactualizada |
| 410 | Gone | Existió y ya no está, a propósito | `StatusCode(410)` | No |
| 412 | Precondition Failed | No se cumple `If-Match` (otra versión) | `StatusCode(412)` | No: la concurrencia aquí responde 409 |
| 413 | Content Too Large | El cuerpo pasa el límite (Kestrel: unos 30 MB por defecto) | Kestrel, solo | Subidas de archivos demasiado grandes |
| 415 | Unsupported Media Type | `Content-Type` que la API no lee | `[ApiController]`, solo | JSON enviado como texto |
| 422 | Unprocessable Content | Bien formado, pero rompe una regla | `UnprocessableEntity()` | No se usa: aquí las reglas responden 409 y el formato 400 |
| 429 | Too Many Requests | Demasiadas peticiones en poco tiempo | Rate limiting | Intentos de login. Ojo: el rate limiter de .NET responde 503 por defecto; hay que configurar `RejectionStatusCode = 429` |
| 500 | Internal Server Error | Excepción no controlada | `UseExceptionHandler` | Un bug: alerta y log |
| 501 | Not Implemented | El servidor no soporta esa función | `StatusCode(501)` | No |
| 502 | Bad Gateway | El proxy no obtuvo respuesta válida del servidor de atrás | Lo da Caddy o IIS, no la API | La API está caída detrás de Caddy |
| 503 | Service Unavailable | Fuera de servicio por un rato | `app_offline.htm` en IIS | Durante un despliegue |
| 504 | Gateway Timeout | El proxy se cansó de esperar | Lo da el proxy | Una consulta que tarda demasiado |

Tres decisiones de este sistema que te pueden preguntar:

- 404 en vez de 403 para datos de otra empresa: si pides
  `/api/hoteles/15` y es de otra empresa, la API responde 404. Con 403
  confirmaría que el hotel 15 existe. El 403 queda para "tu rol no tiene
  este permiso".
- 400 para el formato y 409 para las reglas: "falta el número de
  habitación" es 400; "la habitación ya está ocupada esas noches" es 409,
  porque choca con el estado actual. Hay equipos que usan 422 para las
  reglas: es válido, lo importante es ser consistente.
- Todos los errores salen en formato ProblemDetails (RFC 9457), con
  `Content-Type: application/problem+json` y los campos `type`, `title`,
  `status` y `traceId`. El frontend lee siempre la misma forma, y el
  `traceId` permite encontrar la petición en el log.

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué hace `[ApiController]`?
   Valida el modelo y responde 400 automáticamente, infiere el origen de los
   parámetros (body, ruta, query) y exige rutas por atributo.
2. ¿Cuándo usas `AsNoTracking`?
   En toda consulta de solo lectura. Para editar se necesita el rastreo, para
   que `SaveChanges` sepa qué cambió.
3. ¿Por qué no devolver la entidad directamente?
   Expone campos internos (auditoría, claves), ata la API al esquema de la
   base y puede causar ciclos al serializar. Se devuelve un DTO.
4. ¿Qué gana una API con `async`?
   Escalabilidad: el hilo no se queda bloqueado esperando a la base y puede
   atender otras peticiones. No hace más rápida una petición sola.
5. ¿Para qué sirve el `CancellationToken`?
   Para dejar de trabajar cuando el cliente ya no espera la respuesta: se
   cancela la consulta y se liberan recursos.
6. ¿Qué es un método seguro y qué es uno idempotente?
   Seguro: no cambia nada en el servidor (GET, HEAD, OPTIONS). Idempotente:
   repetirlo deja el servidor en el mismo estado que hacerlo una vez (los
   seguros, más PUT y DELETE). POST no es ninguno de los dos.
7. ¿Qué diferencia hay entre PUT y PATCH?
   PUT reemplaza el recurso completo y es idempotente. PATCH cambia solo lo
   que mandas, y es idempotente o no según la operación.
8. ¿Qué diferencia hay entre POST y PUT?
   POST crea (el servidor elige el id) o ejecuta una acción, y repetirlo
   crea otro. PUT reemplaza el recurso de una URL conocida, y repetirlo da
   lo mismo.
9. Un DELETE repetido responde 404. ¿Sigue siendo idempotente?
   Sí: la idempotencia habla del estado del servidor, no de la respuesta. El
   recurso sigue eliminado.
10. ¿Cómo haces idempotente un POST de pago o reserva?
    Con un header `Idempotency-Key` que manda el cliente y una tabla con
    índice único: si la clave ya existe, se devuelve la respuesta guardada
    en vez de procesar otra vez.
11. ¿Qué diferencia hay entre 200, 201 y 204?
    200: éxito con datos. 201: se creó un recurso, con el header `Location`
    apuntando a él. 204: éxito sin cuerpo.
12. ¿Qué diferencia hay entre 4xx y 5xx?
    4xx es error de quien llama y repetir igual no sirve. 5xx es error del
    servidor: la petición estaba bien, y es lo que debe disparar alertas.
13. ¿Cuándo devuelves 400, 409 y 422?
    400: datos mal formados o que no pasan la validación. 409: choca con el
    estado actual (duplicado, habitación ocupada, versión vieja). 422: bien
    formado pero rompe una regla; aquí esas van con 409. Lo importante es la
    consistencia.
14. ¿Por qué responder 404 y no 403 a un dato de otra empresa?
    Con 403 confirmas que el dato existe. Con 404 no revelas nada. El 403
    queda para "tu rol no tiene este permiso".
15. ¿Qué diferencia hay entre 301, 302, 307 y 308?
    301 y 308 son permanentes; 302 y 307, temporales. 307 y 308 conservan el
    método y el cuerpo; con 301 y 302 el navegador puede cambiar un POST por
    un GET. `UseHttpsRedirection` usa 307.
16. ¿Qué diferencia hay entre 502, 503 y 504?
    502: el proxy recibió una respuesta inválida o ninguna de la API. 503: el
    servicio está fuera por un rato (mantenimiento, despliegue). 504: el
    proxy se cansó de esperar a la API.
17. ¿Qué es ProblemDetails?
    El formato estándar de errores HTTP (RFC 9457): JSON con `type`,
    `title`, `status`, `detail` y extensiones como `traceId` o `errors`.
    ASP.NET Core lo usa por defecto en controllers con `[ApiController]`.

</details>

---

## Fase 9. Logs con Serilog

### Qué es un log y por qué Serilog

Un log es el registro de lo que pasó en la aplicación: quién llamó a qué,
cuánto tardó, qué falló. Cuando un recepcionista dice "ayer a las 10 no me
dejó cobrar", el log es lo único que te dice qué pasó, porque el error ya no
está en pantalla.

.NET ya trae `ILogger<T>`, y por eso ves mensajes en la consola sin haber
instalado nada. Cada mensaje tiene un nivel:

| Nivel | Para qué | Ejemplo en este sistema |
|---|---|---|
| `Trace`, `Debug` | Detalle para depurar. Apagados en producción | Valores intermedios de un cálculo de tarifa |
| `Information` | Lo normal que conviene saber | Petición atendida, reserva creada, hotel desactivado |
| `Warning` | Algo raro que no impidió terminar | Login fallido, token de refresco reutilizado, 403 |
| `Error` | Una operación falló | Excepción no controlada (500), la pasarela de pago no responde |
| `Critical` (`Fatal` en Serilog) | La aplicación no puede seguir | No arranca porque falta la cadena de conexión |

Los logs de .NET son estructurados: el mensaje es una plantilla con
propiedades, no un texto armado.

```csharp
logger.LogInformation("Hotel {IdHotel} desactivado", idHotel);   // estructurado: IdHotel queda como dato
logger.LogInformation($"Hotel {idHotel} desactivado");           // texto: el número se pierde dentro de la frase
```

Con la primera forma puedes buscar "todos los eventos con `IdHotel = 5`" en
vez de buscar texto, y un valor con saltos de línea no puede fingir una línea
de log falsa en el archivo JSON (inyección en logs).

¿Entonces para qué Serilog? `ILogger` decide qué se registra; Serilog decide
dónde y cómo se guarda:

| Sin Serilog | Con Serilog |
|---|---|
| Consola y depurador | Consola, archivo, base, Seq, Elasticsearch: cada destino es un "sink" |
| Sin archivo propio | Archivo por día, con límite de tamaño y borrado de los viejos |
| Texto plano | JSON: una línea por evento, con todas sus propiedades |
| Cada mensaje sabe poco | Enriquecedores: agregan a todos los mensajes el usuario, la petición, la aplicación |
| Una línea por cada paso de la petición | Una sola línea por petición con método, ruta, estado y duración |

Tu código sigue usando `ILogger<T>` de Microsoft. Serilog solo se conecta en
`Program.cs`. Si mañana lo cambias por otra librería, ninguna clase de
Application ni de Infrastructure se entera: es inversión de dependencias.

### Paso 1. Instalar el paquete

| Proyecto | Paquete | Qué trae |
|---|---|---|
| Api | `Serilog.AspNetCore` | Serilog, la conexión con `ILogger`, los sinks de consola y de archivo, el formato JSON compacto y la lectura de la configuración desde `appsettings.json` |

Va solo en Api, porque es el único proyecto que arma la aplicación. Domain,
Application e Infrastructure no se enteran de que existe Serilog.

Elige una de estas tres formas. Hacen lo mismo:

Por ventanas:

1. En el Explorador de soluciones, clic derecho sobre `Hoteles.Api`,
   Administrar paquetes NuGet.
2. Pestaña Examinar. Escribe `Serilog.AspNetCore`.
3. Elige el que se llama exactamente así, no otro que empiece igual. A la
   derecha, en Versión, la última estable 11.x.
   Instalar.
4. Se abre "Vista previa de cambios" con la lista de paquetes que llegan de
   rebote (Serilog, Serilog.Sinks.File y otros). Aplicar.

Por la Consola del Administrador de paquetes (menú Herramientas,
Administrador de paquetes NuGet, Consola del Administrador de paquetes):

```powershell
Install-Package Serilog.AspNetCore -ProjectName Hoteles.Api
```

Esta consola es la misma de `Add-Migration`. Sin `-ProjectName`, instala en
el proyecto elegido en la lista "Proyecto predeterminado" de arriba de la
consola, y es fácil instalarlo en el que no era.

Por la terminal (menú Ver, Terminal), en la carpeta `backend`:

```powershell
dotnet add Hoteles.Api package Serilog.AspNetCore
```

| Dónde | Comando | Cuándo usarlo |
|---|---|---|
| Ventana Administrar paquetes NuGet | Ninguno | Para ver versiones, descargas y dependencias antes de instalar |
| Consola del Administrador de paquetes | `Install-Package` | Si ya la tienes abierta por las migraciones |
| Terminal (PowerShell para desarrolladores) | `dotnet add package` | Lo mismo que usa el pipeline y el anexo; funciona sin Visual Studio |

Para comprobar, doble clic sobre `Hoteles.Api`. El `.csproj` debe tener:

```xml
<PackageReference Include="Serilog.AspNetCore" Version="11.0.1" />
```

Y en la terminal, para ver lo que llegó de rebote:

```powershell
dotnet list Hoteles.Api package --include-transitive
```

Lista `Serilog`, `Serilog.Sinks.Console`, `Serilog.Sinks.File`,
`Serilog.Formatting.Compact` y `Serilog.Settings.Configuration`, entre
otros. Por eso no se instalan aparte. Con la auditoría de NuGet de la fase 1,
si alguno tuviera una vulnerabilidad conocida, la compilación fallaría.

### Paso 2. Program.cs

Reemplaza `Program.cs` completo:

#### Hoteles.Api/Program.cs

```csharp
using System.Globalization;
using System.Security.Claims;
using Hoteles.Infrastructure;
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

    var app = builder.Build();

    app.UseSerilogRequestLogging(opciones =>
        opciones.EnrichDiagnosticContext = (diagnostico, http) =>
            diagnostico.Set("IdUsuario", http.User.FindFirstValue("sub") ?? "anonimo"));

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
    }

    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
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
```

Por qué:

- Dos loggers. El de arranque (`CreateBootstrapLogger`) existe desde la
  primera línea, cuando todavía no se ha leído `appsettings.json`. Si la
  aplicación se cae al arrancar, ese error queda registrado. Después,
  `AddSerilog` lo reemplaza por el definitivo, armado con la configuración.
- `ReadFrom.Configuration`: sinks, niveles y propiedades vienen de
  `appsettings.json`. Cambiar el nivel en producción es editar un archivo, no
  volver a compilar.
- `ReadFrom.Services`: deja que Serilog use servicios del contenedor de
  inyección de dependencias, por ejemplo un enriquecedor propio.
- `UseSerilogRequestLogging` va primero en el pipeline para medir toda la
  petición. Escribe una sola línea por petición, `HTTP GET /api/hoteles
  responded 200 in 15.2 ms`, en vez de las varias que escribe ASP.NET Core.
  Reemplaza a `MedirTiempoMiddleware` de la fase 6: borra esa clase y su
  línea `app.UseMiddleware<MedirTiempoMiddleware>();` si la dejaste.
- `EnrichDiagnosticContext`: agrega a la línea de la petición el id del
  usuario, leído del claim `sub`. El bloque corre al terminar la petición,
  cuando la autenticación ya llenó `http.User`. Mientras no haya login, sale
  "anonimo".
- `try`, `catch`, `finally`: si algo falla al arrancar (falta una cadena de
  conexión, un motor que no existe), sale como `Fatal` con la excepción
  completa. Ojo: si falla antes de `builder.Build()`, todavía escribe el
  logger de arranque, que solo va a la consola. En IIS, lo que la aplicación
  escribió en la consola al fallar queda en el Visor de eventos
  (`GUIA_DESPLIEGUE.md`, B8); en Docker, en `docker compose logs api`.
- `when (ex is not HostAbortedException)`: `Add-Migration` y `dotnet ef`
  arrancan tu `Program.cs` para leer el `DbContext` y lo detienen con esa
  excepción a propósito. Sin el filtro, cada migración dejaría un `Fatal`
  falso en el log.
- `Environment.ExitCode = 1`: el proceso termina como fallido. Docker, IIS y
  el pipeline lo distinguen de un apagado normal.
- `Log.CloseAndFlush()`: Serilog escribe el archivo en lotes. Sin esto, los
  últimos mensajes, justo los del error, se perderían al cerrar.
- `CultureInfo.InvariantCulture`: la regla CA1305 de la fase 1 pide decir con
  qué cultura se escriben fechas y números, para que el log no cambie según
  el idioma del servidor.

### Paso 3. appsettings.json

Reemplaza la sección `"Logging"` por `"Serilog"`. Con Serilog la sección
`"Logging"` ya no se lee, y dejarla confunde.

#### Hoteles.Api/appsettings.json

```json
{
  "BaseDatos": {
    "Motor": "PostgreSql"
  },
  "ConnectionStrings": {
    "PostgreSql": "Host=localhost;Port=5432;Database=hoteles;Username=hoteles_app",
    "SqlServer": "Server=localhost;Database=hoteles;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft.AspNetCore": "Warning",
        "Microsoft.EntityFrameworkCore": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" },
      {
        "Name": "File",
        "Args": {
          "path": "logs/hoteles-.json",
          "formatter": "Serilog.Formatting.Compact.CompactJsonFormatter, Serilog.Formatting.Compact",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 30,
          "fileSizeLimitBytes": 104857600,
          "rollOnFileSizeLimit": true
        }
      }
    ],
    "Enrich": [ "FromLogContext" ],
    "Properties": {
      "Aplicacion": "Hoteles.Api"
    }
  },
  "AllowedHosts": "*"
}
```

#### Hoteles.Api/appsettings.Development.json

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Override": {
        "Microsoft.EntityFrameworkCore.Database.Command": "Information"
      }
    }
  }
}
```

| Clave | Qué hace | Por qué ese valor |
|---|---|---|
| `MinimumLevel:Default` | Nivel mínimo que se guarda | `Information`: lo normal y lo raro. `Debug` llenaría el disco |
| `Override` | Nivel distinto por origen (el nombre de la clase que escribe) | ASP.NET Core y EF Core escriben mucho en `Information`. Solo interesan sus avisos y errores |
| Override en Development | Muestra el SQL que genera EF Core | Para aprender y para detectar consultas N+1. En producción no, por volumen y porque el SQL puede llevar datos |
| `WriteTo` `Console` | Texto legible en la consola | En desarrollo lo lees en Visual Studio; en Docker es lo que muestra `docker compose logs` |
| `WriteTo` `File`, `path` | `logs/hoteles-20261206.json`: Serilog pone la fecha donde está el guion | Ruta relativa a la carpeta de la aplicación |
| `formatter` `CompactJsonFormatter` | Una línea JSON por evento | Se puede filtrar por propiedad. El texto plano solo se puede buscar como texto |
| `rollingInterval` `Day` | Un archivo por día | Fácil de encontrar "lo de ayer" |
| `retainedFileCountLimit` `30` | Borra los archivos más viejos que 30 | Sin límite, el disco se llena en meses |
| `fileSizeLimitBytes` y `rollOnFileSizeLimit` | Al llegar a 100 MB, abre `hoteles-20261206_001.json` | Un día con errores en bucle no genera un archivo de varios GB |
| `Enrich` `FromLogContext` | Agrega las propiedades de la petición: `RequestId`, `RequestPath` | Juntas todas las líneas de una misma petición |
| `Properties` `Aplicacion` | Un dato fijo en cada evento | Si mañana la API, un servicio de Hangfire y otro sistema escriben al mismo destino, sabes de dónde vino cada línea |

La carpeta `logs` no va a Git: el `.gitignore` de `hoteles` ya la ignora,
además de `bin/` y `obj/` (ver `GUIA_GIT.md`).

### Paso 4. Escribir logs desde tu código

Los mensajes de ASP.NET Core y EF Core ya llegan solos. En tus casos de uso
escribes los eventos del negocio con `ILogger<T>` y `[LoggerMessage]`, igual
que en `MedirTiempoMiddleware` (la regla CA1848 de la fase 1 lo exige). Así
se verá un caso de uso cuando la entidad tenga el método `Desactivar`:

```csharp
using Hoteles.Application.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hoteles.Application.Empresas;

public sealed partial class DesactivarHotel(IAppDbContext db, IUsuarioActual usuario, ILogger<DesactivarHotel> logger)
{
    public async Task<bool> Ejecutar(int idHotel, CancellationToken ct)
    {
        var hotel = await db.Hoteles.FirstOrDefaultAsync(h => h.Id == idHotel, ct);
        if (hotel is null)
        {
            return false;
        }

        // hotel.Desactivar(); y db.SaveChangesAsync(ct) cuando la entidad tenga el método
        LogDesactivado(logger, idHotel, usuario.Id);
        return true;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Hotel {IdHotel} desactivado por el usuario {IdUsuario}")]
    private static partial void LogDesactivado(ILogger logger, int idHotel, int idUsuario);
}
```

`ILogger<DesactivarHotel>` viene de `Microsoft.Extensions.Logging`, que ya
llega a Application con EF Core. No hay que instalar nada, y Application no
sabe que detrás está Serilog. El `<DesactivarHotel>` se vuelve la propiedad
`SourceContext`, y es lo que usa `Override` para subir o bajar el nivel por
clase.

Qué registrar y qué no (OWASP A09, fallas de registro y monitoreo):

| Sí | Nunca |
|---|---|
| Login correcto y fallido, con IP | Contraseñas, ni siquiera las equivocadas: suelen ser la correcta con un error de tipeo |
| Token de refresco reutilizado (sesión revocada) | Tokens de acceso o de refresco, cookies, el header `Authorization` |
| 403: alguien intentó algo sin permiso | Cadenas de conexión y claves |
| Cambios de permisos de un rol | Números de tarjeta o datos de pago |
| Anulaciones de ventas, devoluciones, cambios de precio | El body completo de las peticiones |
| Errores 500, con la excepción | DNI, correo o teléfono, salvo que sea necesario (Ley 29733 de datos personales): registra el id del usuario o del huésped |

Un log de seguridad sirve si alguien lo mira. Cuando la aplicación esté en
producción, la tarea es revisar una vez por semana los `Warning` y los
`Error`.

### Paso 5. Probarlo

1. F5. En la consola de Visual Studio ves `[10:15:02 INF] Now listening
   on: ...`, ya con el formato de Serilog.
2. Desde Scalar llama a `GET /api/hoteles`. En la consola sale el SQL (por
   el override de Development) y una línea por la petición:

   ```text
   [10:15:09 INF] Executed DbCommand (14ms) [Parameters=[], CommandType='Text', CommandTimeout='30']
   SELECT h.id AS "Id", h.nombre AS "Nombre", h.direccion AS "Direccion"
   FROM hotel AS h
   [10:15:09 INF] HTTP GET /api/hoteles responded 200 in 32.5 ms
   ```

3. Abre `Hoteles.Api\logs\hoteles-AAAAMMDD.json`. Cada línea es un evento:

   ```json
   {"@t":"2026-12-06T15:15:09.75Z","@mt":"HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms","IdUsuario":"anonimo","RequestMethod":"GET","RequestPath":"/api/hoteles","StatusCode":200,"Elapsed":32.5,"SourceContext":"Serilog.AspNetCore.RequestLoggingMiddleware","RequestId":"0HNQJDBIDLLPK:00000001","Aplicacion":"Hoteles.Api"}
   ```

   `@t` es la hora en UTC, `@mt` la plantilla y `@l` el nivel (no aparece
   cuando es `Information`).
4. Detén el servicio de PostgreSQL y vuelve a llamar. Responde 500, y el log
   tiene varios `ERR`: el comando que falló, la excepción de EF Core, la
   petición con estado 500 y la excepción no controlada. Vuelve a iniciar PostgreSQL.
5. Cambia `"Motor"` a `"Oracle"` y ejecuta. La consola muestra `[FTL] La API
   no pudo arrancar` con `Falta la cadena de conexión ConnectionStrings:Oracle`,
   y el proceso termina con código 1. Devuélvelo a `"PostgreSql"`.

Para buscar en el archivo sin abrirlo, en PowerShell:

```powershell
Get-Content logs\hoteles-*.json | ConvertFrom-Json | Where-Object { $_.'@l' -eq 'Error' } | Select-Object '@t', '@mt'
```

En producción, el archivo queda en la carpeta `logs` del sitio (IIS) o en un
volumen (Docker): `GUIA_DESPLIEGUE.md`, partes B4 y C2. Si la aplicación no
tiene permiso para escribir en esa carpeta, Serilog no falla ni avisa:
simplemente no escribe el archivo. Por eso, después de cada instalación nueva,
revisa que el archivo del día exista.

Listo cuando: la consola muestra el formato de Serilog, existe el archivo
JSON del día y la petición sale en una sola línea con su duración.

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué es el logging estructurado?
   Registrar eventos como una plantilla con propiedades
   (`"Hotel {IdHotel} desactivado"`) en vez de texto armado. Las propiedades
   se guardan como datos y se pueden filtrar, contar y agrupar.
2. ¿Por qué no usar interpolación (`$"..."`) en un log?
   Porque arma el texto aunque el nivel esté apagado, pierde las
   propiedades (todo queda en una frase) y cada mensaje distinto parece un
   evento distinto, así que no se pueden agrupar.
3. ¿Qué relación hay entre `ILogger` y Serilog?
   `ILogger` es la abstracción de .NET que usa el código. Serilog es una
   implementación que se conecta detrás, en `Program.cs`. Las clases no
   dependen de Serilog, solo de `ILogger<T>`.
4. ¿Qué es un sink? ¿Y un enriquecedor?
   Un sink es un destino de los logs: consola, archivo, base, Seq. Un
   enriquecedor agrega propiedades a todos los eventos, como el id de la
   petición o del usuario.
5. ¿Para qué sirve el logger de arranque (bootstrap logger)?
   Para registrar los errores que ocurren antes de leer la configuración,
   como una cadena de conexión que falta. Sin él, esos errores no quedan en
   ningún lado.
6. ¿Qué no debe ir nunca en un log?
   Contraseñas, tokens, cookies, claves, cadenas de conexión y datos de
   tarjetas. Los datos personales, solo si son necesarios. Es la falla A09
   de OWASP, junto con no registrar los eventos de seguridad.
7. ¿Qué hace `[LoggerMessage]`?
   Genera al compilar un método de log que primero revisa si el nivel está
   activo y no arma nada si está apagado. Es más rápido que
   `LogInformation` y la regla CA1848 lo recomienda.

</details>

---

## Anexo. Las fases 1 a 3 en un solo script

Para repetir la base desde cero por consola (por ejemplo, para practicar antes
de una entrevista o para crear otro proyecto con la misma estructura). Hace lo
mismo que las fases 1, 2 y 3. Antes, haz la fase 0, y crea la carpeta
`backend` con los dos archivos de la fase 1, paso 5 (`Directory.Build.props`
y `.editorconfig`): así los proyectos nacen con las reglas de calidad.

Dónde ejecutarlo: en PowerShell, dentro de la carpeta `hoteles`. Copia el
bloque completo y pégalo en la consola. Si prefieres guardarlo como
`crear_base.ps1`, ejecútalo con
`powershell -ExecutionPolicy Bypass -File .\crear_base.ps1`: Windows bloquea
por defecto los scripts `.ps1` descargados o creados a mano, y `Bypass` lo
permite solo para esa ejecución.

```powershell
# Carpeta del backend
New-Item backend -ItemType Directory -Force | Out-Null
Set-Location backend

# 1. Solución
dotnet new sln -n Hoteles

# 2. Proyectos, cada uno en su carpeta dentro de backend
dotnet new classlib -n Hoteles.Domain -o Hoteles.Domain
dotnet new classlib -n Hoteles.Application -o Hoteles.Application
dotnet new classlib -n Hoteles.Infrastructure -o Hoteles.Infrastructure
dotnet new classlib -n Hoteles.Migrations.PostgreSql -o Hoteles.Migrations.PostgreSql
dotnet new classlib -n Hoteles.Migrations.SqlServer -o Hoteles.Migrations.SqlServer
dotnet new webapi -n Hoteles.Api -o Hoteles.Api --use-controllers

# 3. Borrar los archivos de ejemplo
Remove-Item Hoteles.Domain\Class1.cs, Hoteles.Application\Class1.cs, Hoteles.Infrastructure\Class1.cs, Hoteles.Migrations.PostgreSql\Class1.cs, Hoteles.Migrations.SqlServer\Class1.cs
Remove-Item Hoteles.Api\WeatherForecast.cs, Hoteles.Api\Controllers\WeatherForecastController.cs

# 4. Agregar a la solución, en carpetas de solución
dotnet sln add --solution-folder Capas Hoteles.Domain Hoteles.Application Hoteles.Infrastructure Hoteles.Api
dotnet sln add --solution-folder Migraciones Hoteles.Migrations.PostgreSql Hoteles.Migrations.SqlServer

# 5. Referencias entre capas
dotnet add Hoteles.Application reference Hoteles.Domain
dotnet add Hoteles.Infrastructure reference Hoteles.Application
dotnet add Hoteles.Migrations.PostgreSql reference Hoteles.Infrastructure
dotnet add Hoteles.Migrations.SqlServer reference Hoteles.Infrastructure
dotnet add Hoteles.Api reference Hoteles.Infrastructure Hoteles.Migrations.PostgreSql Hoteles.Migrations.SqlServer

# 6. Paquetes NuGet
dotnet add Hoteles.Application package Microsoft.EntityFrameworkCore
dotnet add Hoteles.Infrastructure package Npgsql.EntityFrameworkCore.PostgreSQL
dotnet add Hoteles.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer
dotnet add Hoteles.Infrastructure package EFCore.NamingConventions
dotnet add Hoteles.Api package Microsoft.EntityFrameworkCore.Design
dotnet add Hoteles.Api package Microsoft.EntityFrameworkCore.Tools
dotnet add Hoteles.Api package Scalar.AspNetCore

# 7. Compilar y revisar
dotnet build Hoteles.slnx
dotnet sln list
dotnet list Hoteles.Api reference
```

Listo cuando: el `build` termina con "Compilación correcta", `dotnet sln list`
muestra los 6 proyectos y Api tiene sus 3 referencias. Abre `Hoteles.slnx` en
Visual Studio: verás las carpetas Capas y Migraciones. Sigue con la fase 4.

Si algo falla a la mitad, borra la carpeta `backend` y vuelve a empezar: es
más rápido que arreglar un estado a medias.

---

## Siguientes partes (pendientes)

| Parte | Contenido |
|---|---|
| Auditoría y errores | Interceptor que llena `usuario_crea` y `fecha_edita`, manejador global de errores con ProblemDetails, código repetido como 409 (`EntityFramework.Exceptions`). Los logs con Serilog ya están en la fase 9. |
| Seguridad | Usuarios, roles y permisos por módulo, login con BCrypt, JWT y refresh token en cookies `__Host-`, rate limiting, `IUsuarioActual`. |
| Catálogos | `docs/GUIA_CATALOGOS.md`. |
| Tiempo real | SignalR por hotel y por rol. |
| Pruebas | `docs/GUIA_PRUEBAS.md`. |
| Despliegue | `docs/GUIA_DESPLIEGUE.md` (Windows Server con IIS y Linux con Docker). |
