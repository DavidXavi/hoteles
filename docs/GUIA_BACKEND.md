# Guía del backend: sistema de hoteles (parte 1, la base)

Esta guía es para escribir el backend a mano en Visual Studio y entender cada
paso. No copies y pegues sin leer: cada fase explica qué haces y por qué, y
cierra con preguntas de entrevista para que te pongas a prueba.

Si solo quieres saber qué hacer, sin la explicación, sigue
[PASOS_BACKEND.md](PASOS_BACKEND.md): tiene la lista de pasos de cada fase,
con un enlace al código y a la explicación de esta guía.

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
        Texto.cs                           limpia caracteres ocultos (fase 4)
        ReglaException.cs                  regla del negocio no cumplida (fase 4)
        IPerteneceACuenta.cs               entidades filtradas por cuenta (fase 10)
      Empresas/
        Cuenta.cs                          el cliente que contrata (fase 4)
        Empresa.cs                         un RUC de la cuenta (fase 4)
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
        IUsuarioActual.cs                  (fase 6)
        IContextoAuditoria.cs              quién, desde dónde y en qué petición (fase 10)
        Resultado.cs                       éxito con dato o error con mensaje (fase 8)
        PaginaCursor.cs                    paginación por cursor para tablas grandes (fase 11)
      Empresas/
        CrearHotel.cs                      primer caso de uso (fase 8)
        ListarHoteles.cs                   filtros y páginas (fase 12)
        EditarHotel.cs                     (fase 12)
        CambiarEstadoHotel.cs              eliminar y restablecer (fase 12)
      Correos/                             plantillas y envío de correos (después)
      Catalogos/
        CatalogoServicio.cs                (GUIA_CATALOGOS)
        RegistroCatalogos.cs               (GUIA_CATALOGOS)
      Reservas/                            un archivo por caso de uso (después)
        RegistrarReserva.cs
        CancelarReserva.cs
        ListarReservas.cs                  con cursor (fase 11)
        OcupacionPorDia.cs                 (fase 11)
        MarcarNoPresentados.cs             cambio masivo con ExecuteUpdate (fase 11)
        IReporteOcupacion.cs               solo si el reporte necesita SQL propio (fase 11)
      Seguridad/                           (después)
        PermisosDeRol.cs                   lee los permisos del rol, con caché
        EditarPermisosRol.cs               guarda y borra esa caché
        IniciarSesion.cs
      Sistema/                             solo lectura, para el superadministrador (después)
        ResumenSesiones.cs                 ingresos y salidas por cuenta
      Habitaciones/  Almacen/  Ventas/  Limpieza/  Kpi/   (después)

    Hoteles.Infrastructure/                (fase 1)
      DependencyInjection.cs               (fase 6)
      Datos/
        AppDbContext.cs                    (fase 5; filtro por cuenta en la fase 10)
        DatosDemo.cs                       datos de prueba, solo en Development (fase 7)
        DatosIniciales.cs                  comando crear-superadmin (fase 7, cuando exista Usuario)
        CatalogosModelo.cs                 (GUIA_CATALOGOS)
        Configuraciones/
          CuentaConfiguracion.cs           (fase 5)
          EmpresaConfiguracion.cs          (fase 5)
          HotelConfiguracion.cs            (fase 5)
        Auditoria/
          AuditoriaCambio.cs               historial de cambios, tabla técnica (fase 10)
        Interceptores/
          AuditoriaInterceptor.cs          llena la auditoría y guarda el historial (fase 10)
          ConsultaLentaInterceptor.cs      registra las consultas lentas (fase 11)
      Reportes/
        PostgreSql/  SqlServer/            SQL propio por motor con SqlQuery de EF Core (fase 11)
      Seguridad/                           (después)
        GeneradorTokens.cs                 token de acceso (JWT) y de refresco
        HasherContrasenas.cs               BCrypt
      Correos/                             (después)
        FluidPlantillas.cs                 arma el HTML con Fluid
        SmtpCorreo.cs                      envía con MailKit
      Jobs/
        ContextoAuditoriaSistema.cs        usuario 1 "sistema" para los procesos de Hangfire (fase 10)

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
        SistemaController.cs               KPI de todas las empresas, política Sistema (después)
      Middleware/                          middlewares propios; los permisos no van aquí
        MedirTiempoMiddleware.cs           (fase 6, ejercicio opcional; se borra en la fase 9)
        ManejadorReglas.cs                 ReglaException a 400 (fase 8)
        ManejadorBaseDatos.cs              duplicado o en uso a 409 (fase 10)
      Seguridad/                           verificación de permisos (después)
        PermisoRequisito.cs                módulo y acción que pide el endpoint
        PermisoPolicyProvider.cs           arma la política "reservas.crear" al vuelo
        PermisoHandler.cs                  lee el rol del token y decide si pasa
        UsuarioActual.cs                   implementa IUsuarioActual con los claims (se registra en la fase 8)
        ContextoAuditoriaHttp.cs           implementa IContextoAuditoria con la petición (fase 10)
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
   `User` con sus claims: id del usuario, cuenta y rol.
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

El superadministrador (sistemas, supervisa todas las empresas) no pasa por
este recorrido: no tiene rol. Sus endpoints, en `/api/sistema`, piden la
política fija `Sistema`. Detalle en la fase 6, "El superadministrador".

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
| CQRS ligero | Las lecturas (listados, KPI, reportes) van separadas de las escrituras (comandos con reglas). La misma base para las dos. | Las lecturas se optimizan solas (`AsNoTracking`, proyecciones, SQL propio con `SqlQuery` en reportes, fase 11) sin arriesgar las reglas de las escrituras. No es CQRS con dos bases ni con eventos: eso sería exagerado aquí. |
| Multicliente por columna | Una sola base; las tablas de cada cliente llevan `id_cuenta` y las operativas `id_hotel`, y las consultas filtran por ellas. Una cuenta tiene una o más empresas (RUC) y cada empresa sus hoteles. | Un dueño puede tener hoteles con RUC distintos y verlos juntos. Una base por cliente multiplicaría las migraciones y los respaldos. |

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
| Template Method | `CatalogoServicio<T>` (GUIA_CATALOGOS) | El algoritmo del CRUD es uno solo; la versión de la cuenta sobrescribe dos pasos (filtrar y asignar la cuenta). |
| Registro con lista blanca | `RegistroCatalogos` (GUIA_CATALOGOS) | La URL elige el catálogo, pero solo entre los registrados: el texto de la URL nunca llega a la base. |
| Interceptor | Auditoría en EF Core (fase 10), consultas lentas (fase 11) | Llena `usuario_crea` y `fecha_edita` en un solo lugar, sin repetirlo en cada caso de uso. |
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

### EF Core frente a zenda y frente a otros ORM

zenda usaba NPoco, `SqlDataReader` a mano y procedimientos almacenados. Esto
es lo que EF Core resuelve, igual en PostgreSQL y SQL Server:

| En zenda | Con EF Core | Dónde |
|---|---|---|
| 40 líneas de `reader.IsDBNull(...)` por consulta | Un `Select` a un DTO | Fase 8 |
| Un SP por consulta, en T-SQL | LINQ que cada proveedor traduce a su SQL | Fase 8 |
| `ApplyAsync` de auditoría en cada método | Un interceptor en `SaveChanges` | Fase 10 |
| La cuenta filtrada a mano en cada consulta | Filtro global con `HasQueryFilter` | Fase 10 |
| Transacción abierta a mano en cada método | `SaveChanges` guarda todo en una transacción | Fase 5 |
| Scripts `update-AAAA-MM-DD.sql` sueltos | Migraciones versionadas, una carpeta por motor | Fase 7 |
| Duplicado o FK como texto de error | `UniqueConstraintException` y `ReferenceConstraintException`, 409 | Fase 10 |
| `NOLOCK` en los SP | No se usa: `READ_COMMITTED_SNAPSHOT` en SQL Server, MVCC en PostgreSQL | Fase 11 |

Lo que no resuelve ningún ORM, porque es diseño: tragarse las excepciones
(se corrige con `UseExceptionHandler`), sanear con regex (validar y codificar
la salida, fase 8) y poner atributos del ORM en las entidades (la
configuración va en Infrastructure, fase 5).

Lo que EF Core no esconde entre motores, y te puede morder al cambiar:

| Diferencia | SQL Server | PostgreSQL | Qué hacer |
|---|---|---|---|
| Mayúsculas | `'Centro' = 'centro'` es verdadero (collation sin distinción) | Es falso | Collation ICU sin mayúsculas en PostgreSQL (fase 10). Probado: sin ella, "Hotel Sur" y "hotel sur" entraban como dos hoteles |
| Fechas | `datetime2` devuelve `DateTime` con `Kind = Unspecified` | `timestamptz` exige UTC y devuelve `Kind = Utc` | Guardar siempre UTC (`TimeProvider.GetUtcNow()`) y tratar lo leído como UTC |
| Nombres | Indiferente a mayúsculas | Sin comillas pasa a minúsculas | snake_case en los dos (`UseSnakeCaseNamingConvention`) |
| Concurrencia nativa | `rowversion` | `xmin` | Una columna `version` propia |
| SQL propio con `WITH` | No se puede componer LINQ encima | Sí | No componer (fase 11) |

La diferencia de `Kind` la vi en la prueba de auditoría: la misma
`fecha_crea` volvió como `Utc` de PostgreSQL y como `Unspecified` de SQL
Server.

#### ¿Y si cambio EF Core por NPoco o Dapper?

Domain y Api casi no cambian. Application e Infrastructure, mucho. Lo probé
con Dapper 2.1 y NPoco 6.5 en PostgreSQL 18:

| Hoy con EF Core | Dapper | NPoco |
|---|---|---|
| Consultas LINQ en los casos de uso | El SQL depende del motor y no puede vivir en Application: hace falta un repositorio por módulo | Igual |
| INSERT y UPDATE | A mano | `db.Insert` y `db.Update` |
| Paginación | SQL por motor | `db.Page<T>()` |
| Auditoría | A mano en cada INSERT y UPDATE | Tiene `IDataInterceptor` (probado: llenó los campos solo), pero `Update` escribe todas las columnas: un `UsuarioCrea = 999` se grabó |
| Historial antes y después | A mano | A mano: no hay seguimiento de cambios |
| Filtro por cuenta | `WHERE` en cada consulta | Igual |
| Migraciones | DbUp o FluentMigrator | Igual |

Las dos crean entidades con constructor privado y `private set`, así que
Domain no cambia si el mapeo queda en Infrastructure. En zenda las entidades
tenían atributos de NPoco, y eso ataba Domain al ORM.

Application usa `DbSet` y LINQ a propósito (fase 5). Esconder EF Core detrás
de repositorios costaría código desde el primer día por un cambio que casi
nunca pasa. Cambiar de motor es más probable, y eso EF Core ya lo cubre.

<details><summary>Preguntas de entrevista</summary>

1. ¿Tu arquitectura te permite cambiar de ORM?
   Sin tocar Domain ni Api, sí. Application depende de EF Core a propósito:
   `DbContext` ya es repositorio y unidad de trabajo, y envolverlo duplica
   código. Lo aislado es el motor, que es el cambio más probable.
2. ¿Qué te da EF Core frente a un micro ORM?
   Seguimiento de cambios, interceptores, filtros globales, migraciones y
   SQL por motor. Con Dapper o NPoco eso se escribe a mano en cada método.
3. ¿Qué diferencias entre motores no resuelve EF Core?
   La collation (mayúsculas), el tipo de fecha y su `Kind`, los nombres de
   tablas y la concurrencia nativa. Por eso normalizo el texto, guardo en UTC,
   uso snake_case y una columna `version`, y pruebo en los dos motores.

</details>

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
CREATE ROLE hoteles_app LOGIN PASSWORD 'la_clave_de_la_fase_0'; -- pon la tuya; no la escribas en la guía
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
# Este archivo es el último: no se buscan otros .editorconfig en las carpetas de arriba
root = true

# Para todos los archivos
[*]
# Guarda en UTF-8 para que las tildes y la ñ no salgan como símbolos raros
charset = utf-8
# Sangría con espacios, no con tabulaciones: se ve igual en cualquier editor
indent_style = space
# Deja una línea vacía al final del archivo; Git no marca el cambio "\ No newline at end of file"
insert_final_newline = true
# Borra los espacios sobrantes al final de cada línea al guardar
trim_trailing_whitespace = true

# Archivos de configuración: sangría de 2 espacios, la costumbre en JSON, XML y YAML
[*.{json,xml,csproj,props,slnx,yml}]
indent_size = 2

# Código C#
[*.cs]
# Sangría de 4 espacios, la convención de .NET
indent_size = 4
# Obliga a "namespace Hoteles.Domain;" en una línea, sin llaves que metan todo
# el archivo un nivel adentro. ":warning" la vuelve aviso, y con
# TreatWarningsAsErrors, un error al compilar
csharp_style_namespace_declarations = file_scoped:warning
# CA1716 protege a quien use la biblioteca desde Visual Basic (Set es palabra
# reservada allí). Este proyecto es solo C#, y Set<T>() es el nombre de EF Core.
dotnet_diagnostic.CA1716.severity = none

# Las migraciones las genera EF Core: no se revisan como código propio
[**/Migrations/*.cs]
generated_code = true

# En las pruebas el nombre lleva guiones bajos: Metodo_Caso_Resultado.
# CA1707 prohíbe guiones bajos en nombres públicos; aquí se apaga solo en
# los proyectos que terminan en Tests
[*Tests/**.cs]
dotnet_diagnostic.CA1707.severity = none
```

Cómo se lee:

- Cada línea entre corchetes (`[*.cs]`) es una sección: dice a qué archivos
  se aplican las líneas de abajo, hasta la siguiente sección. `*` es
  cualquier nombre, `**` cualquier carpeta, y `{json,xml}` es una lista.
- Los comentarios van en su propia línea, empezando con `#`. Al final de una
  línea de regla no se garantiza que el editor los ignore.
- Si dos secciones tocan al mismo archivo, gana la que está más abajo.
- `generated_code = true`: los analizadores no revisan esos archivos. Las
  migraciones las escribe EF Core y se regeneran: corregirlas a mano no
  sirve.
- Cada regla que se apaga lleva su motivo en un comentario. Apagar reglas sin
  explicar por qué es lo primero que observa una revisión de código.

Compila la solución (`Ctrl+Mayús+B`): con los proyectos vacíos no hay nada que
revisar y termina sin errores. Desde ahora, todo el código de esta guía
compila con estas reglas (probado con .NET 11). Cuando te salga un error
CAxxxx en tu propio código, el enlace del mensaje explica la regla y cómo
corregirla: corrígelo, no lo apagues.

##### Prueba opcional: la auditoría de paquetes (no es parte del proyecto)

Este paso es solo para probar y puedes saltártelo. Instalas a
propósito un paquete viejo con una vulnerabilidad conocida, ves que la
compilación falla y lo quitas. El paquete no se usa en el proyecto: solo
sirve para comprobar que `NuGetAuditMode` y `TreatWarningsAsErrors` hacen su
trabajo. Así, el día que un paquete real tenga una vulnerabilidad, sabrás
que el build te va a frenar y qué error vas a ver. Si te lo saltas, no pasa
nada; si lo haces, no olvides quitarlo al final.

Dónde escribirlo: en PowerShell, ubicado en la carpeta `hoteles\backend`, la
que tiene `Hoteles.slnx`. Sirve cualquiera de estas dos:

- La terminal de Visual Studio: menú Ver, Terminal. Abre "Developer
  PowerShell" y ya está en la carpeta de la solución.
- PowerShell suelto (o la terminal de VS Code): entra a la carpeta con `cd`,
  como en la primera línea de abajo.

Los comandos `dotnet` son iguales en PowerShell, cmd o Git Bash; lo que cambia
entre ellos es el `cd` y cómo se escriben las rutas. `Hoteles.Domain` es la
carpeta del proyecto, relativa a donde estás: si no estás en `backend`, sale
`No se encuentra el proyecto o directorio "Hoteles.Domain"`.

```powershell
cd C:\Users\User\source\repo-javier\hoteles\backend
# Solo para la prueba: paquete viejo y vulnerable, se quita abajo
dotnet add Hoteles.Domain package System.Text.Json --version 8.0.0
dotnet build
```

Desde el `dotnet add` ya avisa, y el build falla con
`error NU1903: Advertencia como error: El paquete "System.Text.Json" 8.0.0
tiene una vulnerabilidad de gravedad alta conocida`, con el enlace al aviso de
GitHub (salen dos, una por cada vulnerabilidad). También sale `NU1510`: el
paquete ya viene incluido en .NET 11 y no hace falta referenciarlo. El build
termina con `Restaurar error con 3 errores`: se detuvo al revisar los
paquetes, antes de compilar el código.

Si hiciste la prueba, este paso es obligatorio: quita el paquete, en la misma
carpeta `backend`. Si no lo quitas, el proyecto no vuelve a compilar.

```powershell
dotnet remove Hoteles.Domain package System.Text.Json
dotnet build
```

Listo cuando los 6 proyectos dicen "realizado correctamente" y el final dice
`Compilación realizado correctamente`. Fin de la prueba opcional.

##### Revisión de formato

La que corre el pipeline (`GUIA_DESPLIEGUE.md`, parte D), también desde
`backend`:

```powershell
dotnet format Hoteles.slnx --verify-no-changes
```

Qué es: `dotnet format` es un comando que viene dentro del SDK de .NET (desde
.NET 6). No es una librería ni un paquete NuGet: no se instala, no va en
ningún `.csproj` y no llega a la aplicación publicada.

Dónde se ejecuta: en PowerShell (o la terminal de Visual Studio), ubicado en
`hoteles\backend`, porque `Hoteles.slnx` es una ruta relativa a esa carpeta.

Qué hace: lee el `.editorconfig` y revisa todos los proyectos de la solución
en tres partes:

| Parte | Qué revisa | Ejemplo de error |
|---|---|---|
| Espacios | Sangría, espacios sobrantes, saltos de línea | `error WHITESPACE: Corrija el formato de espacio en blanco` |
| Estilo (reglas IDE) | Las reglas de estilo del `.editorconfig` | `error IDE0161: Convertir en namespace con ámbito de archivo` |
| Analizadores (reglas CA) | Las que se pueden corregir solas | Las mismas que marca la compilación |

Qué afecta, según cómo lo llames:

| Comando | Toca tus archivos | Para qué |
|---|---|---|
| `dotnet format Hoteles.slnx --verify-no-changes` | No. Solo lista los problemas y termina con código 2 si hay alguno (0 si todo está bien) | Revisar. Es lo que corre el pipeline: con código 2, el paso falla y no se despliega |
| `dotnet format Hoteles.slnx` | Sí: corrige y guarda los archivos | Arreglar todo de una vez antes del commit |

Probado con .NET 11: un archivo con `namespace P { ... }` y espacios al final
de una línea da `WHITESPACE` e `IDE0161` con código 2; `dotnet format` lo
deja como `namespace P;` sin espacios, y la revisión siguiente termina con 0.

Si no imprime nada, todo está en orden. La costumbre: antes de cada commit,
`dotnet format Hoteles.slnx` para corregir y `dotnet build` para compilar.
Revisa con `git diff` lo que cambió: corrige solo formato, no lógica.

Listo cuando: Compilar, Compilar solución (Ctrl+Mayús+B) termina sin errores y
el Explorador de soluciones muestra los 6 proyectos.

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué es Clean Architecture y qué problema resuelve?
   Organiza el código en capas donde las dependencias apuntan hacia el dominio.
   Las reglas del negocio no dependen de la base de datos ni del framework
   web, así que se pueden probar solas y cambiar la infraestructura sin
   tocarlas.

   Qué hace cada capa, de adentro hacia afuera:

   - Domain (dominio): las reglas del negocio que serían ciertas aunque no
     existiera el sistema. Entidades con su comportamiento y sus
     invariantes (reglas que la entidad cumple siempre, sin importar quién
     la use, y que se revisan sin ir a la base): el RUC de `Empresa` tiene
     11 dígitos, una `Reserva` no acepta una salida anterior a la entrada,
     una habitación ocupada no pasa a limpieza sin check-out. No conoce a
     nadie: ni base de datos, ni HTTP, ni paquetes NuGet de infraestructura.
     Es lo más estable y lo más fácil de probar.
   - Application (aplicación): los casos de uso, lo que el usuario puede
     hacer. `RegistrarReserva` valida los datos, pide las entidades, aplica
     las reglas del dominio y guarda. Define las interfaces de lo que
     necesita de afuera (`IAppDbContext`, `IUsuarioActual`, `ICorreo`), pero
     no las implementa. Conoce solo a Domain.
   - Infrastructure (infraestructura): los detalles técnicos. Implementa las
     interfaces de Application: el `AppDbContext` de EF Core con PostgreSQL o
     SQL Server, el generador de tokens, el hash de contraseñas, el envío de
     correos. Si mañana cambias de base de datos o de proveedor de correo,
     solo cambia esta capa.
   - Api (presentación): la puerta de entrada. Recibe la petición HTTP,
     autentica y autoriza, llama al caso de uso y convierte el resultado en
     una respuesta (200, 201, 400, 404). No tiene reglas del negocio: un
     controller delgado. También es la raíz de composición: en `Program.cs`
     se conecta cada interfaz con su implementación, por eso es la única que
     conoce a todas.
   - Migrations.PostgreSql y Migrations.SqlServer no son capas: son el
     historial de cambios de la base para cada motor, generado por EF Core.

   La regla que une todo: las referencias apuntan hacia adentro
   (Api, Infrastructure, Application, Domain). Una capa interna nunca conoce
   a una externa; cuando la necesita, define una interfaz y la de afuera la
   implementa (inversión de dependencias).

   Si te piden un recorrido: `POST /api/reservas` entra por el controller
   (Api), que llama a `RegistrarReserva` (Application); este crea la
   `Reserva` y sus reglas la validan (Domain), y se guarda con el
   `AppDbContext` (Infrastructure), que Application solo conoce como
   `IAppDbContext`.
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
9. ¿La aplicación funciona sin `Directory.Build.props` y `.editorconfig`?
   ¿Cambia algo en un CRUD?
   Sí funciona, y el CRUD responde igual: mismos 201, 400, 404 y 409, mismos
   datos en la base. Esos archivos solo revisan el código al compilar; no
   cambian lo que hace la aplicación al ejecutarse. Sin ellos, los avisos ya
   no frenan la compilación, hay menos reglas de calidad, un paquete
   vulnerable solo avisa y el estilo no se obliga.
   La excepción es `<Nullable>enable</Nullable>`, que sí cambia el
   comportamiento: con Nullable activo, si un DTO tiene `string Nombre` y el
   JSON llega sin `nombre`, ASP.NET Core responde 400 solo. Sin Nullable, el
   valor nulo llega al caso de uso y termina en un 500 de la base o en un dato
   vacío guardado. Por eso no depende solo de `Directory.Build.props`: las
   plantillas ya lo ponen en cada `.csproj`.
10. Entonces, ¿para qué tenerlos, si funciona igual?
    Por lo que atrapan antes de llegar a producción. Una fecha convertida con
    `ToString()` sin `CultureInfo` sale `6/12/2026` en tu PC (es-PE) y `12/6/2026`
    en un servidor en inglés: el 6 de diciembre se lee como 12 de junio. Un
    paquete con una vulnerabilidad
    conocida se despliega sin que nadie se entere. Además, en este proyecto
    el `Dockerfile` copia `Directory.Build.props` (sin él, `docker build`
    falla) y el pipeline corre `dotnet format --verify-no-changes`, que sin
    el `.editorconfig` revisa con otras reglas: lo que pasa en tu PC puede
    fallar en GitHub.
11. ¿Puedes quitar solo uno de los dos?
    No conviene. Si dejas `Directory.Build.props` y quitas `.editorconfig`,
    se activan las reglas que el `.editorconfig` apagaba con su motivo
    (CA1716 por el `Set<T>()` de EF Core, CA1707 por los nombres de las
    pruebas con guion bajo) y, como los avisos son errores, la compilación
    falla. Van juntos.
12. Te frenan los avisos mientras pruebas algo rápido. ¿Qué haces?
    Pongo `TreatWarningsAsErrors` en `false` en mi PC: los avisos siguen
    saliendo, pero no bloquean. Antes del commit lo vuelvo a `true` y corrijo
    los avisos, porque el pipeline compila con las reglas completas. Lo que
    no hago es apagar una regla en el `.editorconfig` para que compile: eso
    esconde el problema para todo el equipo.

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

### Prueba opcional: la referencia circular (no es parte del proyecto)

Este paso es solo para probar y puedes saltártelo. Sirve para ver que la
compilación no deja romper el orden de las capas.

Intenta agregar a `Hoteles.Domain` una referencia a `Hoteles.Infrastructure`.
Sería una referencia circular: Infrastructure ya depende de Domain a través de
Application.

- En Visual Studio, el cuadro de referencias la rechaza. No queda nada que
  quitar.
- Por consola (PowerShell, en `hoteles\backend`),
  `dotnet add Hoteles.Domain reference Hoteles.Infrastructure` la acepta sin
  avisar, pero al compilar falla con
  `error MSB4006: Existe una dependencia circular`.

Si la agregaste por consola, este paso es obligatorio: quítala, o el proyecto
no vuelve a compilar.

```powershell
dotnet remove Hoteles.Domain reference Hoteles.Infrastructure\Hoteles.Infrastructure.csproj
dotnet build
```

En los dos casos la compilación protege la arquitectura. Fin de la prueba
opcional.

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
(`Swashbuckle.AspNetCore`).

##### Opcional: agregar Swagger UI además de Scalar

Puedes saltártelo: Scalar ya sirve para probar la API. Hazlo solo si te piden
Swagger en un trabajo o te sientes más cómodo con esa pantalla. Basta con su
interfaz, que lee el mismo documento. En PowerShell, desde `hoteles\backend`:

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
a un atacante. Fin de la parte opcional.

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

Cuenta, empresa y hotel son la base de todo:

```text
cuenta (el cliente que contrata el sistema: el señor Pérez)
  ├── empresa Inversiones Pérez SAC (RUC 20...) ── hotel Miraflores, hotel Barranco
  └── empresa Turismo Andino EIRL (RUC 20...)   ── hotel Cusco
```

| Entidad | Qué es | Por qué existe |
|---|---|---|
| `Cuenta` | Tu cliente. Sus usuarios y roles son de la cuenta | Un dueño con hoteles de RUC distintos los ve y administra juntos, con un solo login |
| `Empresa` | Un RUC de la cuenta | Los comprobantes y las series (F001) son de cada RUC, como pide SUNAT |
| `Hotel` | Un establecimiento de una empresa | Todo lo demás (habitaciones, reservas, almacén) cuelga de un hotel |

Lo que separa a un cliente de otro es la cuenta: cada tabla de negocio lleva
`id_cuenta`, y en la fase 10 EF Core filtra por ella en cada consulta.

Crea las carpetas con clic derecho en el proyecto, Agregar, Nueva carpeta. Los
archivos con clic derecho en la carpeta, Agregar, Clase.

La plantilla Clase de Visual Studio escribe el namespace con llaves y tres
`using` que no hacen falta:

```csharp
using System;
using System.Collections.Generic;
using System.Text;

namespace Hoteles.Domain.Comun
{
    ...
}
```

Con el `.editorconfig` de la fase 1 eso da el error IDE0161 "Convertir en
namespace con ámbito de archivo": la regla `file_scoped:warning` lo marca
como aviso y `TreatWarningsAsErrors` lo vuelve error. Es la regla haciendo su
trabajo, no un fallo. Para corregirlo, reemplaza todo el contenido del
archivo por el código de la guía. También puedes poner el cursor en el
`namespace`, presionar `Ctrl+.` y elegir "Convertir en namespace con ámbito
de archivo". Los `using` sobran porque `ImplicitUsings` (en
`Directory.Build.props`) ya incluye `System` y `System.Collections.Generic`.
Para corregir todos los archivos de una vez, ejecuta `dotnet format
Hoteles.slnx` desde `hoteles\backend`.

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
ella. Los cuatro campos los llena un interceptor de EF Core en la fase 10,
para no repetirlos en cada caso de uso.

#### Hoteles.Domain/Comun/ReglaException.cs

```csharp
namespace Hoteles.Domain.Comun;

public sealed class ReglaException(string mensaje, string? campo = null) : Exception(mensaje)
{
    public string? Campo { get; } = campo;
}
```

Es la excepción que lanza una entidad cuando no se cumple una regla del
negocio: un RUC inválido, un nombre vacío. Por qué una propia y no
`ArgumentException`:

- `ArgumentException` también la lanza .NET cuando hay un error de
  programación. Ese error debe dar 500 y quedar en el log, no un 400.
- Con una excepción propia, la API la reconoce sin confundirse: en la fase 8,
  `ManejadorReglas` la convierte en un 400 con el mensaje y el campo, y todo
  lo demás sigue siendo 500.
- `Campo` dice qué dato falló (`nombre`, `ruc`), así el frontend marca el
  campo correcto en el formulario.

#### Hoteles.Domain/Comun/Texto.cs

Los textos que llegan de Excel, de un PDF o copiados de una página web traen
caracteres que no se ven en pantalla:

| En el código | Carácter | De dónde viene |
|---|---|---|
| `\n` (000A) | Salto de línea | Alt+Enter dentro de una celda de Excel. Sin "Ajustar texto" no se ve |
| `\r\n` (000D 000A) | Salto de línea de Windows | Texto pegado desde Word o un correo |
| `\t` (0009) | Tabulación | Copiar y pegar desde otra tabla o una web |
| ` ` | Espacio duro | Pegar desde una web o un PDF: se ve como un espacio, pero no lo es |
| `﻿` | BOM | Al inicio de un CSV guardado en UTF-8 |
| `​` | Espacio de ancho cero | Copiar desde webs o chats: no ocupa lugar en pantalla |
| `e` + `́` | Tilde separada | Algunos Mac y PDFs guardan "é" como dos caracteres |

Con ellos, `"Hotel Centro"` y `"Hotel Centro"` son textos distintos: la
búsqueda no encuentra, el índice único no ve el duplicado y el RUC con un
`\n` al final no tiene 11 caracteres. `Trim()` no alcanza: quita los de los
extremos, pero no los de en medio ni el espacio de ancho cero.

```csharp
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace Hoteles.Domain.Comun;

public static class Texto
{
    // Una sola línea: nombres, razón social, dirección
    public static string Linea(string? valor)
    {
        if (valor is null)
            return "";
        var sb = new StringBuilder(valor.Length);
        var hayEspacio = false;
        foreach (var c in valor.Normalize(NormalizationForm.FormC))
        {
            if (char.IsWhiteSpace(c) || char.IsControl(c))
            {
                hayEspacio = true;
                continue;
            }
            if (char.GetUnicodeCategory(c) == UnicodeCategory.Format)
                continue;
            if (hayEspacio && sb.Length > 0)
                sb.Append(' ');
            hayEspacio = false;
            sb.Append(c);
        }
        return sb.ToString();
    }

    // Códigos sin espacios: RUC, DNI, serie, correo
    public static string Codigo(string? valor) => Linea(valor).Replace(" ", "", StringComparison.Ordinal);

    // Una línea que no puede quedar vacía después de limpiarla
    public static string Obligatorio(string? valor, [CallerArgumentExpression(nameof(valor))] string? campo = null)
    {
        var limpio = Linea(valor);
        return limpio.Length > 0 ? limpio : throw new ReglaException("Es obligatorio.", campo);
    }
}
```

| Parte | Qué hace |
|---|---|
| `Normalize(NormalizationForm.FormC)` | Junta la "e" con su tilde suelta en un solo "é" |
| `char.IsWhiteSpace(c) \|\| char.IsControl(c)` | Espacios de todo tipo, `\n`, `\r`, `\t` y otros de control |
| `hayEspacio` | Varios seguidos quedan en un solo espacio; al inicio y al final desaparecen |
| `UnicodeCategory.Format` | Los de formato que no se ven: `​`, `﻿` |
| `[CallerArgumentExpression(nameof(valor))]` | El compilador escribe solo el nombre de lo que pasaste: `Texto.Obligatorio(nombre)` llena `campo` con `"nombre"` |

Probado con .NET 11 y las reglas de la fase 1:

| Entrada | Salida |
|---|---|
| `"Hotel Centro "` | `Hotel Centro` |
| `"Hotel\nCentro"` (Alt+Enter) | `Hotel Centro` |
| `"Hotel\r\n\tCentro"` | `Hotel Centro` |
| `"﻿Hotel Centro"` | `Hotel Centro` |
| `"Hotel​Centro"` | `HotelCentro` |
| `"José Pérez"` | `José Pérez`, con 10 caracteres y no 12 |
| `"  Hotel    Centro  "` | `Hotel Centro` |
| `Texto.Codigo("2013131 2955\n")` | `20131312955` |
| `Texto.Obligatorio("​")` | `ReglaException` "Es obligatorio.": `[Required]` lo deja pasar porque no es un espacio para .NET |

Se usa en el constructor de cada entidad, no en el controller: así se limpia
igual venga el dato de la API, de una importación de Excel o de un proceso
de Hangfire. Primero se limpia y después se valida.

Los campos de varias líneas (las observaciones de una reserva) no pasan por
`Linea`, porque el salto es parte del contenido. Ahí basta cambiar `\r\n`
por `\n` para guardar siempre lo mismo.

Para ver qué tiene de verdad un texto sospechoso, imprime el código de cada
carácter:

```csharp
string.Join(" ", valor.Select(c => ((int)c).ToString("X4", CultureInfo.InvariantCulture)))
// "Hotel Centro " da 0048 006F 0074 0065 006C 00A0 0043 ... 0020
```

Si donde ves un espacio aparece algo distinto de `0020`, ahí está el
carácter oculto.

Esto no es sanitizar por seguridad (eso se explica en la fase 8): es
normalizar, para que los datos se puedan comparar y buscar.

#### Hoteles.Domain/Empresas/Cuenta.cs

```csharp
using Hoteles.Domain.Comun;

namespace Hoteles.Domain.Empresas;

public class Cuenta : EntidadAuditable
{
    public int Id { get; private set; }
    public string Nombre { get; private set; } = "";
    public bool Activo { get; private set; } = true;

    private Cuenta() { }

    public Cuenta(string nombre)
    {
        Nombre = Texto.Obligatorio(nombre);
    }
}
```

`Nombre` es como tú llamas al cliente ("Hoteles Pérez"), no una razón social:
la razón social es de cada empresa. Va en la misma carpeta `Empresas` porque
las tres entidades forman un solo módulo.

#### Hoteles.Domain/Empresas/Empresa.cs

```csharp
using Hoteles.Domain.Comun;

namespace Hoteles.Domain.Empresas;

public class Empresa : EntidadAuditable
{
    public int Id { get; private set; }
    public int IdCuenta { get; private set; }
    public string Ruc { get; private set; } = "";
    public string RazonSocial { get; private set; } = "";
    public bool Activo { get; private set; } = true;

    private Empresa() { }

    public Empresa(int idCuenta, string ruc, string razonSocial)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idCuenta);
        IdCuenta = idCuenta;
        Ruc = Texto.Codigo(ruc);
        if (!RucValido(Ruc))
            throw new ReglaException("El RUC no es válido.", nameof(ruc));
        RazonSocial = Texto.Obligatorio(razonSocial);
    }

    public static bool RucValido(string? ruc)
    {
        if (ruc is null || ruc.Length != 11 || !ruc.All(char.IsAsciiDigit))
            return false;
        if (ruc[..2] is not ("10" or "15" or "17" or "20"))
            return false;
        int[] pesos = [5, 4, 3, 2, 7, 6, 5, 4, 3, 2];
        var suma = 0;
        for (var i = 0; i < 10; i++)
            suma += (ruc[i] - '0') * pesos[i];
        return ruc[10] - '0' == (11 - suma % 11) % 10;
    }
}
```

Qué hace cada parte del RUC:

| Código | Qué hace |
|---|---|
| `Ruc = Texto.Codigo(ruc)` | Primero limpia: quita espacios, saltos y caracteres ocultos. Después valida lo limpio |
| `Texto.Obligatorio(razonSocial)` | Limpia la razón social y lanza `ReglaException` si queda vacía (o llegó `null`) |
| `string?` | Avisa que puede llegar `null`; el método lo revisa primero |
| `ruc.All(char.IsAsciiDigit)` | `All` (LINQ) revisa cada carácter. `IsAsciiDigit` solo acepta 0 al 9. `char.IsDigit` también acepta dígitos de otros alfabetos: `char.IsDigit('٣')`, el 3 árabe, da `true` |
| `ruc[..2] is not ("10" or "15" or "17" or "20")` | Los dos primeros caracteres deben ser un prefijo de RUC: 10 persona natural, 20 persona jurídica, 15 y 17 casos especiales |
| `ruc[i] - '0'` | Convierte el carácter en número: `'7' - '0'` da 7 |
| `(11 - suma % 11) % 10` | El dígito verificador de SUNAT (módulo 11): si sale 10 es 0, si sale 11 es 1 |
| `public static` | Se usa sin crear una empresa: `Empresa.RucValido("20131312955")` |
| `nameof(ruc)` | El texto `"ruc"`; si renombras el parámetro, se actualiza solo |

Probado con .NET 11: `20131312955` (el RUC de SUNAT) es válido; con el último
dígito cambiado, con 10 dígitos, con prefijo 30 o con un dígito árabe, no.

#### Hoteles.Domain/Empresas/Hotel.cs

```csharp
using Hoteles.Domain.Comun;

namespace Hoteles.Domain.Empresas;

public class Hotel : EntidadAuditable
{
    public int Id { get; private set; }
    public int IdCuenta { get; private set; }
    public int IdEmpresa { get; private set; }
    public string Nombre { get; private set; } = "";
    public string Direccion { get; private set; } = "";
    public bool Activo { get; private set; } = true;

    private Hotel() { }

    public Hotel(Empresa empresa, string nombre, string direccion)
    {
        ArgumentNullException.ThrowIfNull(empresa);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(empresa.Id);
        IdCuenta = empresa.IdCuenta;
        IdEmpresa = empresa.Id;
        Nombre = Texto.Obligatorio(nombre);
        Direccion = Texto.Obligatorio(direccion);
    }
}
```

Por qué así:

- `private set`: nadie fuera de la clase cambia un RUC con
  `empresa.Ruc = "x"`. Los cambios pasan por métodos de la entidad, que
  validan. Es encapsulamiento.
- Constructor público con validación: es imposible crear una empresa con un
  RUC de 8 dígitos. La regla vive en un solo lugar.
- En `Hotel`, `Texto.Obligatorio` limpia el nombre y la dirección y lanza
  `ReglaException` si quedan vacíos: es un error de quien llenó el
  formulario, y la API responderá 400.
- `Hotel` recibe la `Empresa` entera, no dos números sueltos. Así
  `IdCuenta` e `IdEmpresa` salen del mismo objeto y no pueden quedar
  cruzados (un hotel de la cuenta 1 con la empresa de la cuenta 2). Además
  obliga a quien lo crea a leer antes la empresa de la base, y en esa lectura
  se comprueba que es de su cuenta (fase 8).
- `ThrowIfNegativeOrZero(empresa.Id)` y `ThrowIfNegativeOrZero(idCuenta)`
  lanzan `ArgumentOutOfRangeException`: un 0 significa que la empresa
  todavía no se guardó o que el código se equivocó. Es un error de
  programación y debe dar 500, no 400. Que la cuenta exista no se revisa
  aquí: necesita la base, y la llave foránea lo asegura al final.
- Constructor privado vacío: EF Core lo usa para crear el objeto al leer de la
  base. EF Core puede usar constructores privados; tu código no. Solo lo
  llevan las entidades con un constructor con parámetros: si escribes uno, C#
  ya no crea el vacío por su cuenta. `EntidadAuditable` (abstracta), los DTO
  y los controllers no lo necesitan.
- `namespace Hoteles.Domain.Empresas;` con punto y coma: namespace de archivo,
  ahorra un nivel de sangría.
- La carpeta y el namespace van en plural (`Empresas`) y la clase en singular
  (`Empresa`). Si se llaman igual, en otro namespace de Domain `Empresa` se
  lee como el namespace y no como la clase: `Empresa.RucValido(...)` da el
  error CS0234 y tendrías que escribir `Empresa.Empresa`.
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
5. ¿Las entidades de Domain son las tablas de la base de datos?
   No. Son los conceptos del negocio con sus reglas (`Reserva`,
   `Habitacion`, `Empresa`) y no saben que existe una tabla. Cómo se guardan
   (nombre de tabla y columnas, largo máximo, índices, llaves foráneas) va
   en Infrastructure, en las clases `IEntityTypeConfiguration` como
   `EmpresaConfiguracion`. Por eso en Domain no hay `[Key]` ni `[MaxLength]`.
   Además, no toda tabla tiene una entidad rica en Domain: `token_refresco`
   o `hotel_resumen_dia` son detalles técnicos o de lectura, sin reglas del
   negocio.
6. ¿Qué es una invariante?
   Una regla que la entidad cumple siempre, sin importar quién la cree, y
   que se revisa sin consultar la base: el RUC tiene 11 dígitos, la salida
   es posterior a la entrada. Se valida en el constructor y en los métodos
   de la entidad, así que un objeto inválido ni siquiera llega a existir.
7. ¿En qué capa va cada validación?
   Depende de qué necesita para revisarse. Solo el formato del JSON (campo
   obligatorio, rango): Api, con `[Required]` y `[Range]`, responde 400. No
   necesita nada: Domain, la invariante (RUC de 11 dígitos). Necesita
   consultar la base: Application (el RUC ya está registrado, la habitación
   ya está reservada esas noches), responde 409 o 404. Y la base, con
   llaves foráneas, índices únicos y `CHECK`, es la última defensa por si
   el código se equivoca.
8. ¿Por qué no validar en el repositorio, en Infrastructure, antes de
   guardar?
   Tres problemas. La regla solo se cumple si pasas por ese repositorio: una
   importación masiva, un proceso de Hangfire o un caso de uso nuevo que
   guarde por otro camino se la salta. Para probarla necesitas una base de
   datos, mientras que en Domain basta un `new Empresa("123", "X")` en una
   prueba unitaria de milisegundos. Y el error aparece tarde: el objeto
   inválido ya circuló por todo el código antes de que alguien lo detenga
   al guardar. La frase para cerrar: las reglas del negocio van en el
   dominio; la infraestructura sabe cómo guardar, no qué es válido.
9. ¿Por qué `char.IsAsciiDigit` y no `char.IsDigit`?
   `IsDigit` acepta cualquier dígito Unicode, como el 3 árabe (`٣`), y un
   RUC con ese carácter pasaría la validación. `IsAsciiDigit` (desde .NET 7)
   solo acepta del 0 al 9. Es un caso de validar con lista blanca: aceptar
   solo lo que conoces, no rechazar solo lo que esperas que esté mal.
10. ¿Por qué una excepción propia (`ReglaException`) y no `ArgumentException`?
    Para separar dos errores distintos. Una regla del negocio no cumplida
    (nombre vacío, RUC inválido) es culpa de quien llenó el formulario y
    debe dar 400. Un `ArgumentException` que lanza .NET por un error de
    programación debe dar 500 y quedar en el log. Si las dos fueran
    `ArgumentException`, la API no podría distinguirlas.
11. ¿Por qué limpiar los textos en la entidad y no en el controller?
    Porque el dato también entra por una importación de Excel o un proceso
    de Hangfire, que no pasan por el controller. En el constructor de la
    entidad se limpia siempre, venga de donde venga. Se limpia primero
    (caracteres ocultos, espacios dobles, tildes separadas) y se valida
    después.
12. ¿Qué es la normalización Unicode (FormC)?
    Un mismo texto puede guardarse con caracteres distintos: "é" como un
    solo carácter o como "e" más una tilde suelta. Se ven iguales pero no
    son iguales para `==` ni para un índice único. `Normalize(FormC)` los
    junta en la forma compuesta, así dos "José" siempre coinciden.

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
    DbSet<Cuenta> Cuentas { get; }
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
    public DbSet<Cuenta> Cuentas => Set<Cuenta>();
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

#### Hoteles.Infrastructure/Datos/Configuraciones/CuentaConfiguracion.cs

```csharp
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hoteles.Infrastructure.Datos.Configuraciones;

public sealed class CuentaConfiguracion : IEntityTypeConfiguration<Cuenta>
{
    public void Configure(EntityTypeBuilder<Cuenta> builder)
    {
        builder.ToTable("cuenta");
        builder.Property(x => x.Nombre).HasMaxLength(150);
    }
}
```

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
        builder.HasOne<Cuenta>().WithMany().HasForeignKey(x => x.IdCuenta).OnDelete(DeleteBehavior.Restrict);
        builder.HasAlternateKey(x => new { x.Id, x.IdCuenta });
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
        builder.HasOne<Empresa>().WithMany()
            .HasForeignKey(x => new { x.IdEmpresa, x.IdCuenta })
            .HasPrincipalKey(x => new { x.Id, x.IdCuenta })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.IdCuenta, x.Nombre }).IsUnique();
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
- El RUC es único en toda la tabla, no por cuenta: un RUC es una sola
  persona ante SUNAT. Si dos cuentas lo registraran, emitirían dos
  `F001-1` del mismo RUC y SUNAT rechazaría el segundo.
- El nombre del hotel es único por cuenta: el dueño ve todos sus hoteles en
  una sola lista, y dos "Hotel Centro" en ella confunden aunque sean de RUC
  distintos.

##### La llave foránea compuesta de hotel

Un hotel guarda `id_cuenta` y también `id_empresa`. Con dos llaves foráneas
simples (hotel a cuenta y hotel a empresa), la base aceptaría un hotel con
`id_cuenta = 1` y la empresa de la cuenta 2: el filtro de la cuenta 1 lo
mostraría, pero facturaría con el RUC de otro cliente. La llave compuesta lo
impide:

| Código | SQL que genera | Qué asegura |
|---|---|---|
| `HasAlternateKey(x => new { x.Id, x.IdCuenta })` en empresa | `UNIQUE (id, id_cuenta)` | Que el par exista como algo a lo que se puede apuntar. `id` ya es único, así que el par también lo es; la restricción solo hace falta para la FK |
| `HasForeignKey(x => new { x.IdEmpresa, x.IdCuenta })` con `HasPrincipalKey(x => new { x.Id, x.IdCuenta })` | `FOREIGN KEY (id_empresa, id_cuenta) REFERENCES empresa (id, id_cuenta)` | Que la empresa del hotel sea de la misma cuenta que el hotel |

Probado con .NET 11, EF Core 11, PostgreSQL 18 y SQL Server Express: la
primera migración crea `ak_empresa_id_id_cuenta` y
`fk_hotel_empresa_id_empresa_id_cuenta` en los dos motores, y un `INSERT` de
un hotel con `id_cuenta = 1` y la empresa de la cuenta 2 se rechaza por esa
FK.

No hace falta una tercera FK de hotel a cuenta: la compuesta ya obliga a que
`id_cuenta` sea el de una empresa, y la empresa apunta a una cuenta que
existe. El mismo patrón se repite en cada tabla que guarde dos niveles
(usuario y rol, serie y hotel).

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
5. ¿Qué es una clave alternativa (alternate key)?
   Una columna o grupo de columnas única, distinta de la clave primaria, a la
   que otra tabla puede apuntar con una llave foránea. En EF Core se declara
   con `HasAlternateKey` y genera un `UNIQUE`.
6. ¿Para qué sirve una llave foránea compuesta como `(id_empresa, id_cuenta)`?
   Para que la base rechace datos cruzados entre clientes, aunque el código se
   equivoque: un hotel no puede tener la cuenta de un cliente y la empresa de
   otro.

</details>

---

## Fase 6. Registrar servicios y elegir el motor

> Qué escribes en esta fase, y nada más:
>
> 1. Paso 1: `Hoteles.Infrastructure/DependencyInjection.cs`.
> 2. Paso 2: `Hoteles.Api/Program.cs`, solo el primer bloque del paso.
> 3. Opcional: `Hoteles.Api/Middleware/MedirTiempoMiddleware.cs` y su línea
>    en `Program.cs`.
> 4. Paso 3: `Hoteles.Api/appsettings.json`.
> 5. Paso 4: la cadena con clave en secretos de usuario.
>
> Los títulos dicen "(escribir)" o "(solo lectura)". Los archivos marcados
> "(no escribir todavía)" se explican aquí, pero se crean en una fase
> posterior. Listo cuando: compila.

### Qué es la inyección de dependencias (solo lectura)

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

### Paso 1. El registro de Infrastructure (escribir)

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

### Paso 2. Program.cs (escribir)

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

> Lo que sigue hasta el paso 3 es teoría para entender y para entrevistas
> (middleware, autenticación, claims, tokens, CORS, inyección de
> dependencias). El código que aparece ahí no se agrega ahora a tu
> `Program.cs`, salvo el ejercicio opcional del middleware. Tu `Program.cs`
> de la fase 6 es el de arriba; lo de seguridad se agrega en la parte de
> Seguridad.

### Qué es el pipeline y qué es un middleware (solo lectura)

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

### Ejercicio opcional: tu propio middleware (escribir si quieres; se borra en la fase 9)

Puedes saltártelo, pero conviene hacerlo: escribir un middleware es la mejor
forma de entender el pipeline, y en entrevistas piden escribir uno. El código
no se queda en el proyecto: en la fase 9 Serilog hace lo mismo y lo borras.
Si te lo saltas, en la fase 9 no hay nada que borrar.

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

##### Prueba opcional: un middleware que corta la petición (se borra al terminar)

Para algo corto no hace falta una clase. Este corta la petición y responde él
mismo, sin llamar a `next`. Es solo para probar: ponlo en `Program.cs`, llama
a `/api/mantenimiento` (responde 503) y bórralo. Si lo dejas, cualquier ruta
que empiece así responderá 503 para siempre.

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

Fin de las partes opcionales. En la fase 9, `UseSerilogRequestLogging` de
Serilog hace lo mismo que `MedirTiempoMiddleware` y más, y ahí borras el tuyo
si hiciste el ejercicio.

### Middleware o filtro (solo lectura)

ASP.NET Core tiene otro mecanismo parecido: los filtros de MVC (como el
`FiltroValidaPermisoMenu` de zenda).

| | Middleware | Filtro |
|---|---|---|
| Dónde corre | En toda petición, antes de saber qué controller la atiende | Solo en peticiones que llegan a un controller |
| Qué ve | `HttpContext`: ruta, cabeceras, cuerpo | Además, el controller, la acción, sus parámetros y el resultado |
| Para qué | Lo que vale para todo: errores, HTTPS, autenticación, logs, compresión | Lo que depende de la acción: validar el modelo, permisos por acción, transformar el resultado |

### Use, Run y Map (solo lectura)

| Método | Qué hace |
|---|---|
| `app.Use(...)` | Agrega un middleware que puede llamar al siguiente. |
| `app.Run(...)` | Agrega un middleware final: nunca llama al siguiente. |
| `app.Map("/ruta", ...)` | Abre una rama del pipeline solo para las rutas que empiezan así. |
| `app.UseWhen(condición, ...)` | Agrega middlewares solo cuando se cumple la condición, y luego vuelve al pipeline principal. |

### Autenticación y autorización (solo lectura; el código va en la parte de Seguridad)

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
| Claim | Un dato sobre el usuario dentro del token: `sub` (su id), `rol`, `cta` (su cuenta). |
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
garantiza. Es un par tipo y valor: `sub = 7`, `rol = 2`, `cta = 1`. La
comparación clásica es el DNI: el Reniec afirma tu nombre y tu fecha de
nacimiento, y el banco le cree al documento sin llamar al Reniec. Aquí la API
afirma "este es el usuario 7, de la cuenta 1" al firmar el token, y en cada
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
| Privados | `rol`, `cta`, `sid` | Tú, para tu aplicación. Cortos, porque viajan en cada petición. |

Un rol no es algo distinto: es un claim más. `User.IsInRole("2")` solo
busca un claim cuyo tipo sea el `RoleClaimType` configurado (aquí, `rol`).
Por eso a esto se le llama autorización basada en claims, y la de roles es un
caso particular.

Un claim solo es confiable porque la firma lo protege. La regla que sale de
ahí: la cuenta, el usuario y el rol se leen del token, nunca del cuerpo de
la petición. Si `POST /api/hoteles` recibiera `idCuenta` en el JSON,
cualquiera podría crear hoteles en la cuenta de otro cliente cambiando un
número. Otros ids sí pueden llegar en el JSON (el `idEmpresa` con el que se
crea un hotel), pero solo se aceptan después de comprobar en la base que son
de la cuenta del token (fase 8).

Para no leer claims sueltos por todo el código, Application define qué
necesita saber del usuario y Api lo implementa leyendo los claims:

#### Hoteles.Application/Comun/IUsuarioActual.cs (no escribir todavía)

```csharp
namespace Hoteles.Application.Comun;

public interface IUsuarioActual
{
    int Id { get; }
    int IdRol { get; }
    int IdCuenta { get; }
}
```

#### Hoteles.Api/Seguridad/UsuarioActual.cs (no escribir todavía)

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
    public int IdCuenta => LeerEntero("cta");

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

> Todavía no lo agregues. Esta sección explica cómo funciona; no es un paso
> de la fase 6. `UsuarioActual` lee los claims `sub`, `rol` y `cta` del token,
> y aún no hay login ni JWT: cualquier consulta que pida la cuenta fallaría
> con "El token no trae el claim cta". En la fase 6, `Program.cs` queda como
> el del paso 2. En la fase 8 se registra, y mientras no haya login se
> prueba con un token de desarrollo de `dotnet user-jwts`. Cuando toque,
> estas dos líneas van antes de `builder.Build()`, junto a los demás
> `builder.Services`.

Por qué así:

- Application no sabe de HTTP ni de claims, solo de `IUsuarioActual`. En
  las pruebas unitarias le pasas uno falso con `IdCuenta = 1`, sin armar
  un token.
- Es el mismo patrón de puertos y adaptadores que `IAppDbContext`: la
  interfaz donde se usa y la implementación en el borde.
- `FindFirstValue` devuelve el valor del primer claim con ese nombre, o
  `null` si no está. Que falte `cta` no debería pasar nunca con un token
  firmado por ti, así que es un error, no un caso normal.

Dos cosas más que suelen preguntar:

- `IClaimsTransformation` permite agregar claims después de la
  autenticación, leyéndolos de la base en cada petición. Aquí no se usa: los
  permisos ya se leen con caché en `PermisoHandler`.
- `[Authorize(Policy = ...)]` con `RequireClaim("cta")` exige que el claim
  exista; con `RequireClaim("cta", "1")`, además, que tenga ese valor.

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
| Por recurso | `await autorizacion.AuthorizeAsync(User, hotel, "AccesoAlHotel")` | Cuando la decisión depende del dato: un recepcionista con permiso para ver reservas solo puede ver las de su hotel. El atributo no conoce el hotel; el código sí, después de leerlo. |

En este sistema se combinan dos: la política dice si el rol puede crear
reservas, y el filtro por `id_cuenta` y `id_hotel` (o la autorización por
recurso) evita que vea los datos de otro cliente o de un hotel que no le
toca. Saltarse la segunda es el error número uno de OWASP: Broken Access
Control (pedir `/api/hoteles/15` y recibir el hotel de otro cliente porque
solo se revisó el rol).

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
token viejo si alguien lo reutiliza. Un proceso de limpieza borra los
tokens de las sesiones vencidas hace más de 7 días; la sesión se guarda 12
meses como historial de ingresos y salidas.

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

Una cuenta tiene roles y usuarios; cada usuario tiene un rol. Cada login
crea una sesión, y cada refresco crea un token de refresco dentro de esa
sesión:

```text
cuenta  1 ---- n rol
cuenta  1 ---- n usuario n ---- 1 rol
usuario 1 ---- n sesion  1 ---- n token_refresco
```

Qué empresas y hoteles de la cuenta puede operar cada usuario (el
administrador todos, el recepcionista solo el suyo) lo decide la tabla
`usuario_acceso`, no el token. Su diseño está al final de la guía, en "Varios
RUC por cliente y series compartidas".

Ana con dos turnos: 2 filas en `sesion`, y en cada una unas 48 filas en
`token_refresco` si trabaja las 12 horas.

Este script no lo ejecutas tú: las migraciones de EF Core crean estas tablas
a partir de las entidades y sus configuraciones (fase de Seguridad). Sirve
para ver qué debe quedar en la base, y para comparar con lo que genera
`Script-Migration`. Las columnas de auditoría (`usuario_crea`, `fecha_crea`,
...) se omiten para que se lean las relaciones.

```sql
CREATE TABLE cuenta (
    id     integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre varchar(150) NOT NULL,
    activo boolean      NOT NULL DEFAULT true
);

CREATE TABLE rol (
    id        integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_cuenta integer     NOT NULL REFERENCES cuenta (id),
    nombre    varchar(50) NOT NULL,
    UNIQUE (id_cuenta, nombre),
    UNIQUE (id, id_cuenta)               -- para la FK compuesta de usuario
);

CREATE TABLE usuario (
    id              integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_cuenta       integer      REFERENCES cuenta (id),  -- vacía solo en el superadministrador
    id_rol          integer,                              -- vacía solo en el superadministrador
    es_superadmin   boolean      NOT NULL DEFAULT false,
    correo          varchar(150) NOT NULL UNIQUE,
    hash_contrasena varchar(100) NOT NULL,   -- BCrypt, nunca la contraseña
    activo          boolean      NOT NULL DEFAULT true,
    FOREIGN KEY (id_rol, id_cuenta) REFERENCES rol (id, id_cuenta),
    CONSTRAINT ck_usuario_superadmin CHECK (
           (es_superadmin AND id_cuenta IS NULL AND id_rol IS NULL)
        OR (NOT es_superadmin AND id_cuenta IS NOT NULL AND id_rol IS NOT NULL))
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
CREATE INDEX ix_sesion_fecha_inicio ON sesion (fecha_inicio);   -- KPI de sesiones por fecha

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
| `ON DELETE CASCADE` solo en `token_refresco` | Cuando la limpieza borra una sesión vieja, sus tokens se van con ella. Usuario, rol y cuenta no se borran en cascada: borrar un usuario no debe llevarse nada en silencio |
| Tokens se borran a los 7 días, sesiones a los 12 meses | Los tokens son muchos (unos 48 por turno) y vencida la sesión ya no sirven ni para detectar reutilización. La sesión es una fila por login y es el historial de ingresos y salidas que mira el superadministrador |
| `id_cuenta` e `id_rol` aceptan vacío, con el `CHECK` | Solo el superadministrador las deja vacías. El `CHECK` obliga a que las dos estén llenas o las dos vacías según `es_superadmin` (ver "El superadministrador") |
| Índices en `id_usuario` e `id_sesion` | PostgreSQL no crea índice en las llaves foráneas por sí solo. Sin ellos, "cerrar todas las sesiones de Ana" o la cascada recorren la tabla entera |
| FK compuesta `(id_rol, id_cuenta)` | La base rechaza un usuario con el rol de otra cuenta, aunque el código se equivoque |
| `timestamptz` | Guarda el instante exacto. El servidor en UTC y Ana en Lima ven la misma hora sin confusiones |

Lo que hace la API con estas tablas:

```sql
-- Login: una sesión y su primer token
INSERT INTO sesion (id, id_usuario, fecha_inicio, expira, ip, agente)
VALUES (@sid, @id_usuario, now(), now() + interval '12 hours', @ip, @agente);
INSERT INTO token_refresco (id_sesion, hash, creado_en) VALUES (@sid, @hash_r1, now());

-- Refresco: buscar el token por su hash, con su sesión y su usuario
SELECT t.id, t.usado_en, s.id AS id_sesion, s.expira, s.revocada_en,
       u.id AS id_usuario, u.id_rol, u.id_cuenta, u.activo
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

-- Limpieza diaria (Hangfire): tokens de sesiones vencidas hace más de 7 días,
-- y las sesiones mismas después de 12 meses (son el historial de ingresos)
DELETE FROM token_refresco t USING sesion s
WHERE s.id = t.id_sesion AND s.expira < now() - interval '7 days';
DELETE FROM sesion WHERE expira < now() - interval '12 months';
```

En C# no escribirás este SQL: lo hace EF Core con LINQ. El `UPDATE ...
WHERE usado_en IS NULL` sí conviene escribirlo con `ExecuteUpdateAsync`,
porque así la condición la evalúa la base y no la memoria de la API.

Probado en PostgreSQL 18 con las filas de las 08:31:

| Prueba | Resultado |
|---|---|
| Buscar R3 por su hash | Trae el token, la sesión (vence 20:00) y el usuario con su rol y cuenta |
| Crear un segundo token vigente en la misma sesión | Error: viola `ux_token_refresco_vigente` |
| Dos pestañas marcan R3 como usado a la vez | La primera actualiza 1 fila, la segunda 0 |
| Usuario de la cuenta 2 con el rol de la cuenta 1 | Error: viola la llave foránea compuesta |
| Reutilización de R1 | La sesión queda con `revocada_en` y motivo `reutilizacion` |
| Borrar la sesión vencida | Sus tres tokens se borran con ella |
| Superadministrador sin cuenta ni rol | Se guarda |
| Superadministrador con cuenta, o usuario normal sin rol | Error: viola `ck_usuario_superadmin` |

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
| `cta` | `"1"` | Id de la cuenta, para el filtro por cliente de cada consulta |
| `sid` (sesión) | `"b5ca795c-..."` | Id de la sesión: une el token de acceso con su sesión, para cerrarla o revisarla |
| `jti` (id del token) | `"284f4693-..."` | Id único de este token, por si algún día hace falta una lista de tokens revocados |
| `amb` (ámbito) | `"sistema"` | Solo en el token del superadministrador, que no lleva `rol` ni `cta`. Lo exige la política `Sistema` |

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

#### Hoteles.Infrastructure/Seguridad/GeneradorTokens.cs (no escribir todavía)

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
    public string CrearTokenAcceso(int idUsuario, int idRol, int idCuenta, Guid idSesion)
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
                ["cta"] = idCuenta.ToString(CultureInfo.InvariantCulture),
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

##### El superadministrador: supervisar todas las cuentas

Es la persona de sistemas del proveedor (tú) que vigila que todos los
clientes funcionen bien. No es un administrador con más poder: es otro tipo
de usuario, que mira desde fuera y no opera.

| | Administrador de una cuenta | Superadministrador |
|---|---|---|
| Alcance | Su cuenta, sus empresas y sus hoteles | Todas las cuentas |
| Qué hace | Todo en su cuenta: reservas, ventas, almacén, roles | Solo mira KPI |
| Cómo se autoriza | Permisos de su rol en `rol_permiso`, editables | Política fija `Sistema`, no se edita desde ninguna pantalla |
| Qué datos ve | Todo el detalle de su cuenta | Totales por cuenta y hotel, y el detalle de las sesiones (quién entró, cuándo, desde qué IP, cómo salió) |
| Cómo se crea | Desde la pantalla de usuarios | Sin endpoint: con un INSERT en el servidor |

Las cuatro reglas, y por qué:

1. Solo lectura. En `/api/sistema` solo hay GET. Si mañana hace falta una
   acción (cerrar la sesión de una cuenta robada), se agrega como un endpoint
   puntual, con su propia política, y queda en el log.
2. No entra a los módulos de negocio. Su token no lleva `rol` ni `cta`, así
   que `PermisoHandler` no encuentra permisos y responde 403 en reservas,
   ventas o almacén. Es el principio de mínimo privilegio: si roban esta
   cuenta, el ladrón ve totales, pero no puede vender, anular ni mover stock.
3. Ve totales, no huéspedes. Ocupación e ingresos por hotel, nunca nombres,
   DNI ni consumos de un huésped. La Ley 29733 pide tratar solo los datos que
   cada función necesita, y para supervisar no hacen falta.
4. No se crea por la API. Si existiera un endpoint para crearlo, un error en
   sus permisos dejaría que un administrador se convierta en
   superadministrador. Sin endpoint, hace falta acceso al servidor.

###### En la base

Es un usuario más, con `es_superadmin = true` y sin cuenta ni rol (ver
`ck_usuario_superadmin` en el script de tablas). Así reutiliza el login, la
sesión y el token de refresco, y sus propios ingresos quedan registrados como
los de cualquiera.

Por qué no de otra forma:

| Alternativa | Problema |
|---|---|
| Una tabla aparte `superadmin` | `sesion.id_usuario` apunta a `usuario`. Habría que duplicar login, sesiones y refresco |
| Una "cuenta del sistema" con un rol que tenga todos los permisos | Sus permisos serían editables desde la pantalla de roles, y el filtro por cuenta le escondería las demás. Un error que le dé ese permiso a otro rol abriría todas las cuentas |
| Rol con nombre `superadmin` en cada cuenta | Mezcla dos cosas distintas: un rol es de una cuenta; el superadministrador no es de ninguna |

Un detalle de la llave foránea compuesta `(id_rol, id_cuenta)`: PostgreSQL
y SQL Server no la revisan si alguna de sus columnas es NULL. Por eso el
`CHECK`: o las dos están llenas (usuario normal, y entonces la FK sí se
revisa) o las dos vacías (superadministrador).

En EF Core, `Usuario.IdCuenta` e `Usuario.IdRol` son `int?`, y el `CHECK` se
declara en la configuración:

```csharp
builder.ToTable(t => t.HasCheckConstraint("ck_usuario_superadmin",
    "(es_superadmin AND id_cuenta IS NULL AND id_rol IS NULL) OR " +
    "(NOT es_superadmin AND id_cuenta IS NOT NULL AND id_rol IS NOT NULL)"));
```

Para crearlo, genera el hash de la contraseña con un archivo C# suelto
(desde .NET 10, `dotnet run` ejecuta un `.cs` sin proyecto). Guárdalo fuera
del repositorio, por ejemplo en `C:\temp\hash.cs`:

```csharp
#:package BCrypt.Net-Next@4.0.3

Console.Write("Contraseña del superadmin: ");
var clave = Console.ReadLine() ?? "";
if (clave.Length < 16)
{
    Console.WriteLine("Usa al menos 16 caracteres.");
    return 1;
}
Console.WriteLine(BCrypt.Net.BCrypt.HashPassword(clave, workFactor: 12));
return 0;
```

```powershell
cd C:\temp
dotnet run hash.cs
```

Copia el hash (empieza con `$2a$12$`) y, conectado a la base del servidor:

```sql
INSERT INTO usuario (correo, hash_contrasena, es_superadmin, usuario_crea, fecha_crea)
VALUES ('sistemas@tu-dominio.pe', '$2a$12$...', true, 1, now());
```

Cuando exista la entidad `Usuario`, este paso lo reemplaza el comando
`crear-superadmin` de la fase 7 ("Datos iniciales"): hace lo mismo sin copiar
hashes a mano.

El `workFactor` debe ser el mismo que use `HasherContrasenas`. Es la cuenta
más valiosa del sistema: contraseña larga, y en la parte de Seguridad, segundo
factor (TOTP) obligatorio para ella.

###### En el token y en la autorización

En el login, si el usuario es superadministrador, `GeneradorTokens` pone el
claim `amb = "sistema"` y no pone `rol` ni `cta`. Lo demás es igual
(`sub`, `sid`, `jti`, 15 minutos, sesión de 12 horas).

La política se registra junto a la `FallbackPolicy`:

```csharp
builder.Services.AddAuthorization(opciones =>
{
    opciones.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    opciones.AddPolicy("Sistema", p => p.RequireClaim("amb", "sistema"));
});
```

`PermisoPolicyProvider` arma al vuelo las políticas con punto
(`reservas.crear`); para un nombre sin punto, como `Sistema`, debe devolver la
política registrada aquí (lo hace llamando al proveedor por defecto).

Las dos puertas quedan cerradas en los dos sentidos:

| Quién | `/api/reservas` (`reservas.crear`) | `/api/sistema/...` (`Sistema`) |
|---|---|---|
| Administrador de una cuenta | 200, si su rol tiene el permiso | 403: su token no tiene `amb` |
| Superadministrador | 403: su token no tiene `rol` | 200 |
| Sin token | 401 | 401 |

Y una tercera defensa: `UsuarioActual.IdCuenta` lanza
`UnauthorizedAccessException` si el token no trae `cta`. Si alguien olvida la
política en un endpoint de negocio que solo tiene `[Authorize]`, el
superadministrador recibe un error (que el manejador de errores convierte en
403) en vez de datos de una cuenta cualquiera.

###### Los KPI que ve, por ahora

De sesiones (ingresos y salidas de los usuarios), por cuenta y rango de
fechas:

| KPI | Cómo se calcula con la tabla `sesion` | Para qué le sirve |
|---|---|---|
| Ingresos | Sesiones con `fecha_inicio` en el rango | Uso del sistema por cliente. Una cuenta sin ingresos en días puede estar por irse |
| Usuarios | Usuarios distintos que entraron | Si pagan por 10 usuarios y entran 25, o al revés |
| Abiertas ahora | `revocada_en` vacía y `expira` futura | Quién está trabajando en este momento |
| Salidas con logout | `motivo = 'logout'` | Personal que cierra sesión al terminar el turno |
| Cerradas por vencer | `revocada_en` vacía y `expira` pasada | Personal que deja la sesión abierta en una PC compartida: hay que capacitar |
| Alertas de reutilización | `motivo = 'reutilizacion'` | Posible robo de un token de refresco. Es lo primero que revisa sistemas |

Y el detalle: la lista de sesiones de una cuenta (correo, inicio, salida,
motivo, IP, navegador), paginada, para investigar una alerta.

De los otros módulos, cuando existan, por cuenta y por hotel: ocupación de
hoy, ingresos del día y del mes en S/, reservas web pagadas y pendientes de
pago, y habitaciones en limpieza. Se leen de `hotel_resumen_dia`, la tabla de
KPI que se actualiza en la misma transacción de cada operación (parte de
KPI), no de las tablas de ventas o reservas.

No lleva SignalR: el panel se carga al abrirlo y, si quieres, cada minuto.
Con el índice en `sesion (fecha_inicio)` y los totales ya resumidos, son
consultas de milisegundos.

###### El caso de uso y el controller

En Application, una carpeta `Sistema` con un archivo por consulta:

#### Hoteles.Application/Sistema/ResumenSesiones.cs (no escribir todavía)

```csharp
using Hoteles.Application.Comun;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Sistema;

public sealed record ResumenSesionesCuenta(
    int IdCuenta,
    string Cuenta,
    int Ingresos,
    int Usuarios,
    int AbiertasAhora,
    int SalidasLogout,
    int CerradasPorVencer,
    int AlertasReutilizacion);

public sealed class ResumenSesiones(IAppDbContext db, TimeProvider reloj)
{
    public async Task<List<ResumenSesionesCuenta>> EjecutarAsync(
        DateTimeOffset desde, DateTimeOffset hasta, CancellationToken ct)
    {
        var ahora = reloj.GetUtcNow();

        return await db.Sesiones
            .IgnoreQueryFilters()                          // a propósito: mira todas las cuentas
            .AsNoTracking()
            .Where(s => s.FechaInicio >= desde && s.FechaInicio < hasta
                        && s.Usuario.IdCuenta != null)     // las sesiones del superadmin no cuentan
            .GroupBy(s => new { IdCuenta = s.Usuario.IdCuenta!.Value, s.Usuario.Cuenta!.Nombre })
            .OrderBy(g => g.Key.Nombre)
            .Select(g => new ResumenSesionesCuenta(
                g.Key.IdCuenta,
                g.Key.Nombre,
                g.Count(),
                g.Select(s => s.IdUsuario).Distinct().Count(),
                g.Count(s => s.RevocadaEn == null && s.Expira > ahora),
                g.Count(s => s.Motivo == "logout"),
                g.Count(s => s.RevocadaEn == null && s.Expira <= ahora),
                g.Count(s => s.Motivo == "reutilizacion")))
            .ToListAsync(ct);
    }
}
```

- `IgnoreQueryFilters()`: apaga el filtro global por cuenta de esta
  consulta. Es la única carpeta donde se permite. Una búsqueda de
  `IgnoreQueryFilters` en el código debe devolver solo archivos de
  `Application/Sistema`; si aparece en otro lado, es un hueco de seguridad.
- `TimeProvider` en vez de `DateTimeOffset.UtcNow`: en las pruebas le pasas
  un reloj fijo y los conteos de "abiertas ahora" no dependen de la hora en
  que corras la prueba.
- Todo se calcula en la base: EF Core lo traduce a un solo `SELECT ... GROUP
  BY` con `count(*) FILTER (WHERE ...)`. No trae las sesiones a memoria.
- "Abiertas ahora" cuenta solo las que empezaron en el rango. Como una sesión
  dura 12 horas como máximo, con `hasta` = ahora y `desde` de hace 12 horas o
  más, son todas las abiertas.
- `OrderBy` va antes del `Select`. Probado con EF Core 11: ordenar después,
  por una propiedad del record (`.OrderBy(r => r.Cuenta)`), no se traduce y
  responde 500 con `The LINQ expression ... could not be translated`. EF Core
  traduce el constructor del record al final, pero no sabe leer sus
  propiedades dentro de la consulta.

#### Hoteles.Api/Controllers/SistemaController.cs (no escribir todavía)

```csharp
using Hoteles.Application.Sistema;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hoteles.Api.Controllers;

[ApiController]
[Route("api/sistema")]
[Authorize(Policy = "Sistema")]
public sealed class SistemaController(ResumenSesiones resumenSesiones) : ControllerBase
{
    [HttpGet("sesiones/resumen")]
    public async Task<ActionResult<List<ResumenSesionesCuenta>>> ResumenDeSesiones(
        DateTimeOffset desde, DateTimeOffset hasta, CancellationToken ct)
    {
        if (hasta <= desde || hasta - desde > TimeSpan.FromDays(92))
        {
            return Problem("El rango debe ser de 1 segundo a 92 días.", statusCode: StatusCodes.Status400BadRequest);
        }

        return await resumenSesiones.EjecutarAsync(desde, hasta, ct);
    }
}
```

- `[Authorize(Policy = "Sistema")]` en la clase: vale para todos los
  endpoints del controller. Un endpoint nuevo aquí nace protegido.
- El límite de 92 días evita que alguien pida diez años de sesiones y deje la
  base ocupada. El detalle paginado sigue la misma regla.
- Se registra en `Program.cs` con `builder.Services.AddScoped<ResumenSesiones>();`
  y `builder.Services.AddSingleton(TimeProvider.System);`.

Probado con .NET 11, EF Core 11 y PostgreSQL 18 (datos de dos cuentas y una
sesión del superadministrador):

| Prueba | Resultado |
|---|---|
| Sin token | 401 |
| Token de administrador de una cuenta (`rol`, `cta`) | 403 |
| Token de superadministrador (`amb = sistema`) | 200, una fila por cuenta con los mismos números que el SQL a mano; su propia sesión no cuenta |
| `desde` mayor que `hasta` | 400 con ProblemDetails |
| Compilar con las reglas de `Directory.Build.props` | 0 avisos |

Queda para después, si hace falta: intentos de login fallidos (hoy no se
guardan; se agregan con una tabla `intento_login` cuando sistemas los
necesite) y que el superadministrador lea con un usuario de base de solo
lectura.

### CORS (solo lectura)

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

### Paso 3. appsettings.json (escribir)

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

#### Qué vale en local y qué en producción

ASP.NET Core siempre lee `appsettings.json` y después
`appsettings.{Ambiente}.json`, que pisa al primero. El ambiente sale de la
variable `ASPNETCORE_ENVIRONMENT`: en tu PC Visual Studio pone `Development`
(desde `Properties/launchSettings.json`); en el servidor no se define y vale
`Production`.

| Clave de `appsettings.json` | En local | En producción |
|---|---|---|
| `BaseDatos:Motor` | Se usa tal cual | Se usa tal cual. Si el servidor usa otro motor, variable `BaseDatos__Motor` |
| `ConnectionStrings:PostgreSql` | No se usa así: los secretos de usuario la reemplazan con la versión que trae clave (paso 4) | No se usa así: la reemplaza la variable de entorno `ConnectionStrings__PostgreSql`, con su host y su clave |
| `ConnectionStrings:SqlServer` | Se usa si `Motor` es `SqlServer`. `Trusted_Connection` entra con tu usuario de Windows, sin clave | Igual que la de PostgreSQL: variable `ConnectionStrings__SqlServer` con usuario y clave |
| `Logging` | Se usa, salvo lo que cambie `appsettings.Development.json` | Se usa. En la fase 9 Serilog lo reemplaza |
| `AllowedHosts` | Se usa | Se usa. Puedes restringirlo al dominio con `AllowedHosts=hoteles.midominio.com` |

En resumen: `appsettings.json` sirve para los dos ambientes y solo guarda lo
que no es secreto. Lo que cambia por ambiente y es secreto (la clave) nunca
está en un archivo del repositorio:

| Dónde corre | De dónde sale la clave | Cómo se define |
|---|---|---|
| Tu PC | Secretos de usuario | Paso 4 |
| IIS | Variable de entorno del pool | `GUIA_DESPLIEGUE.md`, parte B |
| Docker | Variable `environment` del compose, que lee `.env` del servidor | `GUIA_DESPLIEGUE.md`, parte C |

En la variable, los dos puntos de la clave se escriben como dos guiones
bajos: `ConnectionStrings:PostgreSql` pasa a `ConnectionStrings__PostgreSql`.
Por ejemplo, en Docker:

```yaml
environment:
  ConnectionStrings__PostgreSql: Host=db;Database=hoteles;Username=hoteles_app;Password=${DB_CLAVE_APP}
```

¿Y un `appsettings.Production.json`? Sirve, y se lee solo en el servidor,
pero también se sube a Git: nunca lleva claves. Créalo solo cuando haya algo
de producción que no sea secreto (por ejemplo, otro nivel de log). Hoy no
hace falta. El nombre debe ser exacto: `appsettings.Production.json`; con
otro nombre no se lee y no hay aviso.

No pongas `ASPNETCORE_ENVIRONMENT=Development` en el servidor: mostraría
Scalar y los detalles de los errores a cualquiera.

### Paso 4. La contraseña en secretos de usuario (escribir)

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
dotnet user-secrets set "ConnectionStrings:PostgreSql" "Host=localhost;Port=5432;Database=hoteles;Username=hoteles_app;Password=j@vierd764_" --project Hoteles.Api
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
    Un claim es un dato del usuario dentro del token (id, rol, cuenta). El
    `ClaimsPrincipal` es el usuario de la petición, con una o varias
    identidades, cada una con sus claims.
16. ¿Qué diferencia hay entre autorizar por rol, por política y por recurso?
    Por rol compara un nombre fijo. Por política evalúa una regla con
    requisitos y handlers, que puede consultar la base. Por recurso decide con
    el dato ya leído (este hotel es de los que puedes operar), usando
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
    otro cliente porque solo se revisó su rol. Se evita validando también la
    pertenencia del dato (filtro por cuenta o autorización por recurso).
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
    `iss`, `aud`, `iat`, `nbf`, `exp`, `sub` (usuario), `rol`, `cta`
    (cuenta), `sid` (sesión) y `jti`. No lleva datos sensibles, porque se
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
    emite: `sub = 7`, `cta = 1`. La API le cree porque viene en un token con
    su firma. En .NET forman una `ClaimsIdentity` dentro del
    `ClaimsPrincipal` (`User`).
33. ¿Qué diferencia hay entre un rol y un claim?
    Un rol es un claim más, del tipo configurado en `RoleClaimType`.
    `IsInRole` solo busca ese claim. La autorización por roles es un caso
    particular de la autorización por claims.
34. ¿Por qué la cuenta se lee del token y no del cuerpo de la petición?
    Porque el cuerpo lo escribe el cliente y puede cambiarlo. El claim está
    protegido por la firma. Leer `idCuenta` del JSON permitiría crear datos
    en la cuenta de otro cliente. Si el JSON trae otro id (una empresa, un
    hotel), se acepta solo después de leerlo con el filtro de la cuenta.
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
47. ¿Para qué sirve una llave foránea compuesta con `id_cuenta`?
    Para que la base rechace datos cruzados entre clientes, por ejemplo un
    usuario con el rol de otra cuenta, aunque el código tenga un error.
48. ¿Qué es una instancia?
    Es un objeto concreto creado a partir de una clase. La clase es el molde
    (qué datos tiene y qué sabe hacer); la instancia es cada objeto real en
    memoria, con sus propios valores. `new Hotel(empresa, "Miraflores", "Av.
    Larco 123")` y `new Hotel(empresa, "Cusco", "Calle Plateros 5")` son dos
    instancias de la misma clase `Hotel`: cambiar el nombre de una no toca la
    otra.
    Lo que es `static` pertenece a la clase y no a una instancia: se usa sin
    `new` (`GeneradorTokens.Hashear(token)`) y hay uno solo para toda la
    aplicación.
    En inyección de dependencias, el tiempo de vida dice cuántas instancias
    crea el contenedor: Singleton, una para toda la aplicación; Scoped, una
    por petición; Transient, una nueva cada vez que alguien la pide. Por eso
    el `DbContext` es Scoped: cada petición trabaja con su propia instancia y
    no se mezcla con la de otro usuario.
49. ¿Por qué el superadministrador no es un rol con todos los permisos?
    Porque un rol pertenece a una cuenta y sus permisos se editan desde la
    pantalla: un error ahí abriría todas las cuentas a quien no debe. El
    superadministrador es otro tipo de usuario, sin cuenta ni rol, con una
    política fija (`Sistema`) que no se edita, y solo lectura.
50. ¿Qué es el principio de mínimo privilegio y cómo se aplica aquí?
    Cada cuenta tiene solo lo que su función necesita. El superadministrador
    supervisa, así que ve totales y sesiones pero no puede vender, anular ni
    ver datos de huéspedes. Si le roban la cuenta, el daño es limitado.
51. Una llave foránea compuesta con una columna NULL, ¿se revisa?
    No. Con la coincidencia por defecto (MATCH SIMPLE) de PostgreSQL y SQL
    Server, si alguna columna es NULL la FK no se revisa. Por eso se agrega un
    `CHECK` que obliga a que estén las dos llenas o las dos vacías.
52. ¿Qué riesgo tiene `IgnoreQueryFilters()`?
    Apaga el filtro global por cuenta: la consulta ve datos de todas. Por
    eso se usa solo en `Application/Sistema`, detrás de la política
    `Sistema`, y se revisa que no aparezca en otra carpeta.
53. ¿Por qué el superadministrador no se crea con un endpoint?
    Porque cualquier error en la autorización de ese endpoint permitiría
    escalar privilegios desde la web. Sin endpoint, crearlo exige acceso al
    servidor y a la base, que ya está restringido.

</details>

---

## Fase 7. La primera migración

Una migración es una clase C# que describe un cambio en la base (crear la
tabla `hotel`, agregar una columna). EF Core la genera comparando tus
entidades con la última foto del modelo (el archivo `AppDbContextModelSnapshot`).

> Qué haces en esta fase, y nada más:
>
> 1. En Visual Studio: generar la migración de PostgreSQL, aplicarla y
>    generar la de SQL Server (sin aplicarla).
> 2. Opcional: `Hoteles.Infrastructure/Datos/DatosDemo.cs` y sus dos líneas
>    en `Program.cs`.
>
> "Por consola" es lo mismo que el punto 1, para quien no usa Visual
> Studio. `DatosIniciales.cs` y el comando `crear-superadmin` se explican
> aquí, pero se escriben en la parte de Seguridad, cuando exista la entidad
> `Usuario`. Listo cuando: `Update-Database` dice "Done." y las tablas
> `cuenta`, `empresa` y `hotel` están en la base.

### En Visual Studio (ejecutar)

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

### Por consola (solo si no usas Visual Studio)

Desde `hoteles\backend`:

```powershell
dotnet ef migrations add Inicial --project Hoteles.Migrations.PostgreSql --startup-project Hoteles.Api
dotnet ef database update --project Hoteles.Migrations.PostgreSql --startup-project Hoteles.Api
dotnet ef migrations add Inicial --project Hoteles.Migrations.SqlServer --startup-project Hoteles.Api -- --BaseDatos:Motor=SqlServer
```

Lo que va después del `--` suelto se pasa a la aplicación.

### Qué se creó (solo lectura)

En `Hoteles.Migrations.PostgreSql/Migrations/`:

- `2026..._Inicial.cs`: métodos `Up` (aplicar) y `Down` (revertir). Ábrelo y
  léelo: verás `CreateTable("cuenta", ...)`, `CreateTable("empresa", ...)`,
  las FK (la de hotel con dos columnas) y los índices.
- `2026..._Inicial.Designer.cs`: metadatos, no se toca.
- `AppDbContextModelSnapshot.cs`: la foto del modelo actual, para comparar en
  la próxima migración.

En la base, además de `cuenta`, `empresa` y `hotel`, aparece
`__EFMigrationsHistory`: la lista de migraciones ya aplicadas. Así
`Update-Database` sabe cuáles faltan.

Para ver el SQL sin aplicarlo (útil para pasarlo a un DBA):

```powershell
Script-Migration -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
```

### Errores comunes (solo lectura)

| Error | Causa | Solución |
|---|---|---|
| `El término 'Add-Migration' no se reconoce` | Falta el paquete Tools | Instalar `Microsoft.EntityFrameworkCore.Tools` en Api (fase 3). |
| `Unable to create a 'DbContext'` | El proyecto de inicio no es Api, o falta la configuración | Revisar `-StartupProject` y el mensaje interno (por ejemplo "Falta la cadena de conexión"). |
| `password authentication failed for user "hoteles_app"` | Contraseña errada en secretos | Revisar `secrets.json`. |
| `Your target project 'Hoteles.Api' doesn't match your migrations assembly` | Falta `-Project` | Agregar `-Project Hoteles.Migrations.PostgreSql`. |
| Migración equivocada, aún no aplicada | | `Remove-Migration -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api` |

Listo cuando: en psql, `psql -U hoteles_app -d hoteles` y luego `\dt`,
aparecen `cuenta`, `empresa`, `hotel` y `__EFMigrationsHistory`.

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

### Datos iniciales (solo lectura, salvo DatosDemo)

Al levantar el sistema por primera vez, la base necesita algunos datos para
funcionar: tipos de documento, el usuario "sistema", un administrador. No
todos se cargan igual. La pregunta que decide es: ¿el dato es el mismo en
todas las instalaciones o depende de cada cliente?

| Dato | Ejemplo | Cómo se carga | Por qué |
|---|---|---|---|
| Catálogo fijo, igual para todos | Tipo de documento (catálogo 06 de SUNAT: `6` RUC, `1` DNI, `4` Carné de extranjería), moneda, unidad de medida | `HasData` en la configuración: entra en la migración | Viaja con el código, es igual en los dos motores y llega a producción en el script idempotente. Ya está en GUIA_CATALOGOS (`CatalogosModelo`) |
| Usuario 1 "sistema" | Quien figura en `usuario_crea` de las semillas y de los procesos de Hangfire | `HasData`, cuando llegue el módulo Seguridad, sin contraseña válida y con `activo = false` | Las semillas de los catálogos ya lo usan. Nadie puede iniciar sesión con él |
| Superadministrador | El dueño del sistema | Comando `crear-superadmin` de la propia API, con la clave en una variable de entorno (abajo). Mientras no exista la entidad `Usuario`, el `INSERT` a mano de la fase 6 | Su contraseña no puede estar en el código ni en Git. Un `HasData` la dejaría en la migración |
| Roles base de cada cuenta | Administrador, Recepción, Limpieza, Almacén | El caso de uso que crea la cuenta los crea en la misma transacción | Cada rol pertenece a una cuenta (`rol.id_cuenta`). Una semilla global no sabe a qué cuenta ponerlos |
| Primera cuenta, sus empresas y su administrador en producción | El cliente que contrató | Un script de alta por cliente, o un caso de uso del panel cuando exista | Son datos del cliente: no van en el código |
| Datos de prueba | Una cuenta con dos empresas y tres hoteles para practicar | `DatosDemo` al arrancar, solo en Development | Nunca deben llegar a producción |

Dos reglas que salen de la tabla:

- `HasData` solo para lo que es igual en todas las instalaciones y no tiene
  secretos. La fecha de la semilla va fija (`new DateTime(2027, 1, 1, 0, 0, 0,
  DateTimeKind.Utc)`): con `DateTime.UtcNow`, cada `Add-Migration` vería un
  cambio y generaría una migración nueva.
- En `HasData` el `Id` se escribe a mano. Probé en PostgreSQL 18 y SQL Server
  que, después de la semilla con ids 1 y 2, el siguiente registro creado por
  la aplicación recibe el 3 sin chocar.

#### Hoteles.Infrastructure/Datos/DatosDemo.cs (escribir, opcional)

```csharp
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hoteles.Infrastructure.Datos;

public static class DatosDemo
{
    public static async Task CargarAsync(IServiceProvider servicios, CancellationToken ct = default)
    {
        await using var alcance = servicios.CreateAsyncScope();
        var db = alcance.ServiceProvider.GetRequiredService<AppDbContext>();
        if (await db.Cuentas.AnyAsync(ct))
            return;

        var cuenta = new Cuenta("Hoteles Demo");
        db.Cuentas.Add(cuenta);
        await db.SaveChangesAsync(ct);

        var lima = new Empresa(cuenta.Id, "20100000009", "Hoteles Demo S.A.C.");
        var cusco = new Empresa(cuenta.Id, "20200000006", "Turismo Andino Demo E.I.R.L.");
        db.Empresas.AddRange(lima, cusco);
        await db.SaveChangesAsync(ct);

        db.Hoteles.AddRange(
            new Hotel(lima, "Hotel Centro", "Av. Abancay 123, Lima"),
            new Hotel(lima, "Hotel Miraflores", "Av. Larco 456, Miraflores"),
            new Hotel(cusco, "Hotel Cusco", "Calle Plateros 5, Cusco"));
        await db.SaveChangesAsync(ct);
    }
}
```

En `Program.cs` (escribir), después de `var app = builder.Build();`:

```csharp
if (app.Environment.IsDevelopment())
    await DatosDemo.CargarAsync(app.Services);
```

Agrega `using Hoteles.Infrastructure.Datos;`.

Por qué así:

- `if (await db.Cuentas.AnyAsync(ct)) return;` la hace idempotente: corre en
  cada arranque, pero solo carga la primera vez. Probado: arrancar dos veces
  deja 1 cuenta, 2 empresas y 3 hoteles, no el doble. Pregunta por
  `Cuentas` y no por `Empresas` porque, desde la fase 10, `Empresas` pasa por
  el filtro de la cuenta y `Cuentas` no.
- `CreateAsyncScope()`: `AppDbContext` es Scoped (fase 6). Fuera de una
  petición no hay alcance, así que se crea uno para esta carga.
- Tres `SaveChangesAsync`: la cuenta necesita su `Id` antes de crear las
  empresas, y cada empresa el suyo antes de crear sus hoteles (`new
  Hotel(lima, ...)` lanza error si `lima.Id` todavía es 0).
- `IsDevelopment()`: en producción no corre nunca.
- No aplica migraciones. Primero corres `Update-Database` y después levantas
  la API. Aplicar migraciones al arrancar (`Database.MigrateAsync()`) es
  cómodo en tu PC, pero en producción las aplica el script idempotente (GUIA_DESPLIEGUE).
- Los RUC `20100000009` y `20200000006` cumplen el dígito verificador de
  `Empresa.RucValido`. Son solo para tu base local.
- No ejecutas nada aparte: los datos se cargan solos cuando arrancas la API
  (F5).
- Hasta la fase 10 las filas quedan con `usuario_crea = 0` y `fecha_crea =
  -infinity`, porque todavía no hay quien llene la auditoría. Es normal.
  Después de la fase 10, deshaz todas las migraciones (borra las tablas, no
  la base) y aplícalas de nuevo, para que la demo se cargue con la auditoría
  llena. No uses `Drop-Database`: `hoteles_app` no tiene permiso `CREATEDB`
  y no podría volver a crear la base.

  ```powershell
  Update-Database 0 -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
  Update-Database -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
  ```

#### Comandos de la API, como en izitax y trel (solo lectura)

izitax y trel no usan un script SQL para los datos iniciales. Usan programas
que el mismo proyecto ejecuta:

| Proyecto | Cómo carga | Qué está bien | Qué no copiar |
|---|---|---|---|
| izitax | `scripts/seed.ts` (`bun db:seed`): usuario, organización y empresa de prueba con ids fijos y `onConflictDoNothing` | Idempotente y solo para desarrollo | La contraseña de prueba escrita en el código. Pasa solo porque es local |
| izitax | `src/db/seed-admin.ts`: crea el administrador leyendo `ADMIN_EMAIL` y `ADMIN_PASSWORD` del entorno, y se corre a mano | La contraseña nunca está en el código. Es el patrón para producción | |
| trel | `prisma/seed.ts` con `upsert`, que `docker-entrypoint.sh` ejecuta en cada arranque salvo `RUN_SEED=false` | Idempotente | La contraseña del administrador escrita en `seed.ts`, y que corra en producción en cada arranque con los errores ignorados (`\|\| echo ...`) |
| trel | Migraciones `seed_missing_catalogs` con `INSERT ... ON CONFLICT DO NOTHING` | Los catálogos llegan a producción con la migración | Al principio estaban solo en `seed.ts`, que era de desarrollo, y faltaban en producción |

Lo último de trel es justo lo que hace `HasData`: el catálogo viaja en la
migración. El equivalente en .NET de `seed-admin.ts` es un comando de la
misma API:

```powershell
dotnet run --project Hoteles.Api -- crear-superadmin
```

Cuando recibe ese argumento, la API crea el superadministrador y termina sin
levantar el servidor web. No lo ejecutes todavía: necesita la entidad
`Usuario`, que llega en la parte de Seguridad.

#### Hoteles.Infrastructure/Datos/DatosIniciales.cs (no escribir todavía: cuando exista la entidad Usuario)

```csharp
using Hoteles.Domain.Seguridad;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Hoteles.Infrastructure.Datos;

public static class DatosIniciales
{
    public static async Task<int> CrearSuperadminAsync(IServiceProvider servicios, string? correo, string? clave, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(correo) || clave is null || clave.Length < 16)
        {
            Console.Error.WriteLine("Faltan Inicial__Correo o Inicial__Clave (mínimo 16 caracteres).");
            return 1;
        }

        await using var alcance = servicios.CreateAsyncScope();
        var db = alcance.ServiceProvider.GetRequiredService<AppDbContext>();
        correo = correo.Trim().ToLowerInvariant();
        if (await db.Usuarios.AnyAsync(u => u.Correo == correo, ct))
        {
            Console.WriteLine($"El usuario {correo} ya existe. No se cambió nada.");
            return 0;
        }

        var hash = BCrypt.Net.BCrypt.HashPassword(clave, workFactor: 12);
        db.Usuarios.Add(Usuario.CrearSuperadmin(correo, hash));
        await db.SaveChangesAsync(ct);
        Console.WriteLine($"Superadministrador {correo} creado.");
        return 0;
    }
}
```

En `Program.cs`, después de `var app = builder.Build();` y antes de
`app.Run()`:

```csharp
if (args is ["crear-superadmin", ..])
    return await DatosIniciales.CrearSuperadminAsync(app.Services, app.Configuration["Inicial:Correo"], app.Configuration["Inicial:Clave"]);
```

Si usas `return` con un número aquí, el final de `Program.cs` también debe
devolver uno: cambia `app.Run();` por `await app.RunAsync(); return 0;`.

Cómo se corre:

```powershell
# En tu PC (PowerShell)
$env:Inicial__Correo = "sistemas@tu-dominio.pe"
$env:Inicial__Clave  = "una clave de 16 o más caracteres"
dotnet run --project Hoteles.Api -- crear-superadmin
Remove-Item Env:Inicial__Clave
```

```bash
# En el servidor con Docker: ENTRYPOINT ya es "dotnet Hoteles.Api.dll"
docker compose run --rm -e Inicial__Correo=sistemas@tu-dominio.pe -e Inicial__Clave api crear-superadmin
```

En Docker, `-e Inicial__Clave` sin `=valor` toma la variable de tu sesión
(`export Inicial__Clave=...` antes). Así la clave no queda en el historial
de comandos.

Por qué así:

- La clave llega por variable de entorno, como `ADMIN_PASSWORD` en izitax.
  Nunca está en el código, en Git ni en `appsettings.json`. El doble guion
  bajo (`Inicial__Clave`) es como .NET lee `Inicial:Clave` desde el entorno.
- Es idempotente: si el correo ya existe, no cambia nada. Correrlo dos veces
  no crea dos usuarios ni cambia la clave.
- Es la misma API, con su `AppDbContext`, sus reglas y su hasher. No es otro
  proyecto que haya que mantener aparte.
- No corre al arrancar. Lo corres tú una vez, como `seed-admin.ts`, no como
  el `seed.ts` de trel en cada inicio.
- Devuelve 1 si falta algo. Así un pipeline o un script se dan cuenta de que
  falló.
- El interceptor de auditoría (fase 10) guarda `usuario_crea = 1`
  ("sistema"), porque no hay petición HTTP.

Lo probé con .NET 11, EF Core 11, BCrypt.Net-Next y SQL Server Express:

| Prueba | Resultado |
|---|---|
| Sin variables | "Faltan Inicial__Correo o Inicial__Clave", código de salida 1 |
| Primera vez, con `Sistemas@Hotel.pe` | "Superadministrador sistemas@hotel.pe creado." |
| Segunda vez | "El usuario sistemas@hotel.pe ya existe. No se cambió nada." |
| En la base | `es_superadmin = true`, hash `$2a$12$...` y `BCrypt.Verify` con la clave da verdadero |

Con el mismo patrón puedes agregar otros comandos cuando hagan falta, por
ejemplo `alta-cliente` para crear una cuenta con su empresa, su administrador y sus
roles base. Sigue la misma regla: los datos del cliente y las claves llegan
por variables o por un archivo que no va a Git, nunca escritos en el código.

EF Core 9 también trae `UseSeeding` y `UseAsyncSeeding` en las opciones del
contexto. Corren con `Update-Database` y `Database.MigrateAsync()`, pero no
con el script SQL idempotente que se usa en producción. Por eso aquí no se
usan.

<details><summary>Preguntas de entrevista</summary>

1. ¿Cuándo usas `HasData` y cuándo un proceso que carga datos al arrancar?
   `HasData` para datos fijos, iguales en todas las instalaciones y sin
   secretos: quedan en la migración y llegan a producción con ella. Los
   datos que dependen del cliente o del ambiente, o que llevan una
   contraseña, van por un proceso aparte o un script.
2. ¿Cómo evitas que la carga inicial duplique datos?
   Haciéndola idempotente: revisa si ya existe antes de insertar.
3. ¿Por qué no poner la contraseña del administrador en una semilla?
   Quedaría en el código, en Git y en cada migración generada. Se crea con
   un hash fuera del código.

</details>

---

## Fase 8. El primer endpoint

> Qué escribes en esta fase, y nada más:
>
> 1. Paso 1: `Hoteles.Api/Controllers/HotelesController.cs` con `Listar`, y
>    probarlo en Scalar.
> 2. Paso 2: `Hoteles.Application/Comun/Resultado.cs`,
>    `Hoteles.Application/Empresas/CrearHotel.cs`,
>    `Hoteles.Api/Middleware/ManejadorReglas.cs`, el paquete
>    `Microsoft.AspNetCore.Authentication.JwtBearer`, las líneas nuevas de
>    `Program.cs`, `[Authorize]` y la acción `Crear` en `HotelesController`,
>    y un token de desarrollo con `dotnet user-jwts`.
>
> Entre los dos pasos hay teoría (métodos HTTP, códigos de estado, JSON y
> OWASP), marcada "(solo lectura)". Listo cuando: `GET /api/hoteles`
> devuelve los hoteles y `POST /api/hoteles` crea uno (201) y rechaza el
> nombre repetido (409).

### Paso 1. Listar hoteles (escribir)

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

### Probarlo (hacer)

1. Inserta un dato de prueba en psql (todavía no hay endpoint para crear):

```sql
INSERT INTO cuenta (nombre, activo, usuario_crea, fecha_crea)
VALUES ('Hoteles de Prueba', true, 1, now());
INSERT INTO empresa (id_cuenta, ruc, razon_social, activo, usuario_crea, fecha_crea)
VALUES (1, '20100000009', 'Hoteles de Prueba SAC', true, 1, now());
INSERT INTO hotel (id_cuenta, id_empresa, nombre, direccion, activo, usuario_crea, fecha_crea)
VALUES (1, 1, 'Hotel Centro', 'Av. Arequipa 123, Lima', true, 1, now());
```

Si ya corriste `DatosDemo` (fase 7), no hace falta: los datos ya están.

2. En Visual Studio, F5. Se abre el navegador.
3. Ve a `https://localhost:<puerto>/scalar/v1` (el puerto está en
   `Properties/launchSettings.json`). Abre `GET /api/hoteles`, pulsa Send.
   Debe responder 200 con el hotel.

Por consola: `dotnet run --project Hoteles.Api` y abre la misma dirección.

Listo cuando: Scalar muestra el hotel.

### Métodos HTTP (solo lectura)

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

### Códigos de estado (solo lectura)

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
| 404 | Not Found | El recurso no existe, o no es tuyo | `NotFound()` | Id inexistente o de otra cuenta |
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

- 404 en vez de 403 para datos de otra cuenta: si pides
  `/api/hoteles/15` y es de otra cuenta, la API responde 404. Con 403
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

### JSON, DTO y OWASP (solo lectura)

##### Serializar, validar y sanitizar

Son tres cosas distintas que se suelen confundir:

| Concepto | Qué hace | Ejemplo |
|---|---|---|
| Serializar | Convierte un objeto en texto (JSON) para enviarlo; deserializar es al revés | `new HotelDto(1, "Centro", ...)` sale como `{"id":1,"nombre":"Centro",...}` |
| Validar | Revisa que el dato cumpla las reglas y lo rechaza si no | RUC inválido: 400 |
| Sanitizar | Limpia el dato: quita lo peligroso y deja pasar el resto | `<b>Hola</b><script>robar()</script>` queda `<b>Hola</b>` |

La serialización la hace `System.Text.Json` solo, en cada petición y
respuesta. Toca la seguridad en qué campos salen, qué campos entran y en no
dejar que el JSON elija qué clase crear.

La sanitización no es la defensa principal que pide OWASP: limpiar es
difícil de hacer bien, siempre hay una variante que el filtro no conoce
(`<scr<script>ipt>` burla un `Replace("<script>", "")`). El orden es:

1. Validar la entrada con lista blanca: aceptar solo lo esperado y rechazar
   lo demás. Es lo que hace `Empresa.RucValido`: no limpia el RUC, lo
   rechaza.
2. Codificar la salida según dónde se usa. El dato se guarda tal cual y se
   vuelve inofensivo al mostrarlo:

   | Dónde termina el dato | Quién lo protege |
   |---|---|
   | SQL | EF Core manda todo como parámetro: `' OR 1=1 --` se guarda como texto |
   | Pantalla | React escapa lo que pones en `{hotel.nombre}`: un `<script>` se ve como texto. No usar `dangerouslySetInnerHTML` con datos del usuario |
   | Log | Serilog con plantillas: `{IdUsuario}` va como dato |
   | Correo HTML | El motor de plantillas escapa cada valor (ver "Plantillas de correo", en Siguientes partes) |

3. Sanitizar solo cuando hay que aceptar HTML (una plantilla de correo que
   edita el admin), y con una librería probada como `HtmlSanitizer`, nunca
   con expresiones regulares propias.

##### Mayúsculas y minúsculas en el JSON

ASP.NET Core ya lo resuelve; no hay que configurar nada:

| Dirección | Por defecto | Ejemplo |
|---|---|---|
| Respuesta (C# a JSON) | camelCase | `RazonSocial` sale como `razonSocial` |
| Petición (JSON a C#) | No distingue mayúsculas | `razonSocial`, `RazonSocial` o `RAZONSOCIAL` llenan `RazonSocial` |

Se deja así: camelCase es la convención de JSON y de JavaScript, y React la
usa natural (`hotel.razonSocial`). `[JsonPropertyName]` solo para un sistema
externo que exija otro nombre, como una pasarela de pago.

Un detalle que aparece al probar: dentro de un string JSON, un salto de línea
va escrito como `\n` (barra y n). Si llega un Enter real sin escapar, el JSON
es inválido y la API responde 400 antes de llegar a tu código.

##### Lo que pide OWASP

| Riesgo | Qué pasa | Cómo se evita |
|---|---|---|
| Exposición excesiva de datos (API3) | Devuelves `Usuario` y sale `hashContrasena` | DTO de salida con lo que la pantalla necesita, nunca la entidad |
| Asignación masiva (API3) | El cliente manda `"idCuenta": 2` o `"activo": true` y el servidor lo copia | DTO de entrada por operación, sin esos campos. La cuenta sale del token |
| Referencia a un dato ajeno (BOLA, API1) | El cliente manda `"idEmpresa": 7`, que es de otro cliente | Leer esa empresa con el filtro de la cuenta antes de usarla: si no la encuentra, 404 |
| Deserialización insegura (A08) | Newtonsoft con `TypeNameHandling` deja que el JSON elija la clase | `System.Text.Json`, que no lo permite |
| Fuga de información (A05) | El error devuelve el stack trace o el SQL | ProblemDetails sin detalles internos; el detalle va al log |
| Datos sin validar | Un nombre de 10 000 caracteres | `[Required]` y `[StringLength]` en el DTO, más las reglas de la entidad |

##### Por qué no un envoltorio `ApiResponse`

Es común ver todas las respuestas envueltas así:

```json
{ "success": false, "message": "No encontrado", "data": null }
```

Ese envoltorio repite lo que HTTP ya dice. Si se devuelve con 200 y
`success: false`, el navegador, Serilog, el proxy y cualquier monitoreo lo
cuentan como éxito. Y el frontend tiene que leer dos formas de error: la del
envoltorio y la del 400 automático de `[ApiController]`. Aquí:

| Caso | Respuesta |
|---|---|
| Éxito | El DTO directo, con 200, 201 o 204 |
| Lista paginada | `Pagina<T>`, que sí agrega un dato: el total |
| Error | ProblemDetails con 400, 404 o 409, la misma forma en toda la API |

### Paso 2. Crear hoteles (escribir)

#### Resultado: el caso de uso dice si salió bien

Un caso de uso tiene dos tipos de final: salió bien, con un dato, o no se
pudo por una razón que el usuario debe leer ("ya existe"). Lanzar una
excepción para eso es caro y esconde el flujo. Se devuelve un `Resultado`:

#### Hoteles.Application/Comun/Resultado.cs (escribir)

```csharp
namespace Hoteles.Application.Comun;

public sealed record Resultado<T>(T? Valor, string? Error, string? Codigo, int Estado)
{
    public bool Exito => Error is null;
}

public static class Resultado
{
    public static Resultado<T> Ok<T>(T valor) => new(valor, null, null, 200);
    public static Resultado<T> NoEncontrado<T>(string error) => new(default, error, "no_encontrado", 404);
    public static Resultado<T> Conflicto<T>(string error, string codigo) => new(default, error, codigo, 409);
}

public sealed record Pagina<T>(IReadOnlyList<T> Items, int Total);
```

- Dos clases con el mismo nombre: `Resultado<T>` es el dato y `Resultado`
  (sin `<T>`) tiene los métodos que lo crean. Si los métodos `static`
  estuvieran dentro de `Resultado<T>`, la regla CA1000 ("no declarar
  miembros estáticos en tipos genéricos") da error con las reglas de la
  fase 1: habría que escribir `Resultado<HotelDto>.Ok(...)` en cada llamada.
  Así basta `Resultado.Ok(dto)` y C# deduce el tipo.
- `Error` es el mensaje para la persona, y se arma con los datos reales:
  "La habitación 204 ya está reservada del 08/12 al 10/12."
- `Codigo` es para el programa: el frontend decide qué hacer
  (`habitacion_ocupada` abre el calendario) sin leer el texto, que puede
  cambiar.
- `Pagina<T>` se usará en los listados con muchos registros. Va en este
  archivo por ahora; si crece, pasa al suyo.

Los dos casos de error tienen su lugar:

| Error | Ejemplo | Quién lo detecta | Cómo llega al cliente |
|---|---|---|---|
| Regla de la entidad | Nombre vacío, RUC inválido | La entidad, con `ReglaException` | 400, por `ManejadorReglas` |
| Choca con lo que ya hay | El nombre ya existe | El caso de uso, consultando la base | 409, con `Resultado.Conflicto` |

#### Hoteles.Application/Empresas/CrearHotel.cs (escribir)

```csharp
using System.ComponentModel.DataAnnotations;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Empresas;

public sealed record CrearHotelPedido(
    [Range(1, int.MaxValue)] int IdEmpresa,
    [Required, StringLength(150)] string Nombre,
    [Required, StringLength(250)] string Direccion);

public sealed record HotelDto(int Id, int IdEmpresa, string Nombre, string Direccion);

public sealed class CrearHotel(IAppDbContext db, IUsuarioActual usuario)
{
    public async Task<Resultado<HotelDto>> Ejecutar(CrearHotelPedido pedido, CancellationToken ct)
    {
        var empresa = await db.Empresas
            .FirstOrDefaultAsync(e => e.Id == pedido.IdEmpresa && e.IdCuenta == usuario.IdCuenta, ct);
        if (empresa is null)
            return Resultado.NoEncontrado<HotelDto>("La empresa no existe.");

        var nombre = Texto.Linea(pedido.Nombre);
        if (await db.Hoteles.AnyAsync(h => h.IdCuenta == usuario.IdCuenta && h.Nombre == nombre, ct))
            return Resultado.Conflicto<HotelDto>($"Ya existe un hotel llamado {nombre}.", "hotel_duplicado");

        var hotel = new Hotel(empresa, nombre, pedido.Direccion);
        db.Hoteles.Add(hotel);
        await db.SaveChangesAsync(ct);
        return Resultado.Ok(new HotelDto(hotel.Id, hotel.IdEmpresa, hotel.Nombre, hotel.Direccion));
    }
}
```

- `CrearHotelPedido` no tiene `IdCuenta`, `Id` ni `Activo`: aunque el
  cliente los mande, no hay dónde ponerlos. La cuenta sale del token, por
  `IUsuarioActual`.
- `IdEmpresa` sí viene en el pedido, porque una cuenta puede tener varios
  RUC y hay que decir de cuál es el hotel. Por eso lo primero es leer esa
  empresa con `e.IdCuenta == usuario.IdCuenta`: si el número es de otro
  cliente, no la encuentra y responde 404, igual que si no existiera. Así
  no revela que la empresa 7 existe en otra cuenta. Desde la fase 10 el
  filtro global hace lo mismo solo; la condición escrita queda como segunda
  defensa y como lo que hay que mirar al leer el código.
- `[Range(1, int.MaxValue)]`: sin él, si el JSON no trae `idEmpresa`, llega
  0 y la consulta simplemente no encuentra nada. Con él, la respuesta es un
  400 que dice qué campo falta.
- El duplicado se busca con el nombre ya limpio: `"  Hotel   Centro"` y
  `"Hotel Centro"` encuentran al `"Hotel Centro"` que ya existe. El
  índice único de la fase 5 es la última defensa si dos personas crean el
  mismo hotel a la vez.
- `[Required]` y `[StringLength]` son de `System.ComponentModel.DataAnnotations`,
  que viene con .NET: Application no depende de ASP.NET Core para declararlos.

#### Hoteles.Api/Middleware/ManejadorReglas.cs (escribir)

```csharp
using Hoteles.Domain.Comun;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Hoteles.Api.Middleware;

public sealed class ManejadorReglas(IProblemDetailsService problemas) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ReglaException regla)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        var detalle = new ProblemDetails { Title = regla.Message, Status = StatusCodes.Status400BadRequest };
        if (regla.Campo is not null)
            detalle.Extensions["errors"] = new Dictionary<string, string[]> { [regla.Campo] = [regla.Message] };
        return await problemas.TryWriteAsync(new ProblemDetailsContext { HttpContext = httpContext, ProblemDetails = detalle, Exception = exception });
    }
}
```

- `IExceptionHandler` (desde .NET 8): ASP.NET Core le pasa cada excepción
  que nadie atrapó. Si devuelve `false`, la deja seguir y termina en 500.
- `errors` con el campo tiene la misma forma que el 400 automático de
  `[ApiController]`: el frontend marca el campo con un solo código.
- Los nombres de los parámetros (`httpContext`, `exception`,
  `cancellationToken`) son los de la interfaz: con otros, la regla CA1725
  da error.

`CrearHotel` pide `IUsuarioActual` para saber la cuenta, y `UsuarioActual`
(fase 6) la lee del claim `cta` del token. El login que emite tokens llega
en la parte de Seguridad. Mientras tanto no se inventa un usuario en el
código: .NET trae `dotnet user-jwts`, que firma tokens de prueba con los
claims que le pidas. Así `UsuarioActual` ya es el definitivo y no queda nada
que borrar antes de producción.

#### El token de desarrollo (hacer)

1. Instala `Microsoft.AspNetCore.Authentication.JwtBearer` 11.0.0 en
   `Hoteles.Api`, como los otros paquetes de la fase 3.
2. En la terminal, dentro de `backend/Hoteles.Api`:

```powershell
dotnet user-jwts create --name 1 --claim cta=1 --claim rol=1
```

- `--name 1` llega como claim `sub`: el id del usuario.
- `--claim cta=1` es la cuenta que crea `DatosDemo` (fase 7). Crea otro
  token con `cta=2` para ver cómo la cuenta 2 no encuentra las empresas de
  la 1.
- Copia el `Token:` que imprime. Si lo pierdes: `dotnet user-jwts list` y
  `dotnet user-jwts print <id>`. Vence en 3 meses.

  Token: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6IjEiLCJzdWIiOiIxIiwianRpIjoiN2JiMWU3YjUiLCJjdGEiOiIxIiwicm9sIjoiMSIsImF1ZCI6WyJodHRwOi8vbG9jYWxob3N0OjUyMzciLCJodHRwczovL2xvY2FsaG9zdDo3MDc5Il0sIm5iZiI6MTc5Njc4NjIxMiwiZXhwIjoxODA0NTYyMjEyLCJpYXQiOjE3OTY3ODYyMTIsImlzcyI6ImRvdG5ldC11c2VyLWp3dHMifQ.ebwBRyLm0z_DcivC60z0flXU8ganAupsHYujmu96gpE

Qué cambió en tu proyecto, y por qué no llega a producción:

| Dónde | Qué agrega | En producción |
|---|---|---|
| `appsettings.Development.json` | `Authentication:Schemes:Bearer` con el emisor `dotnet-user-jwts` y las direcciones de `launchSettings.json` como audiencia | No se lee: solo carga con `ASPNETCORE_ENVIRONMENT=Development` |
| Secretos de usuario (`secrets.json`) | La clave con que se firmó el token | No existen: están en tu perfil de Windows, no en el repositorio |

En producción `AddJwtBearer` no tiene con qué validar y todo token da 401
(probado con el mismo token y `ASPNETCORE_ENVIRONMENT=Production`). En la
parte de Seguridad le das a `AddJwtBearer` tu propia clave y emisor; ese
código reemplaza estos valores, y los tokens de `user-jwts` dejan de valer
también en desarrollo, porque desde ahí usas el login.

En `Program.cs` (escribir), con los `using` de `Hoteles.Api.Seguridad`,
`Hoteles.Application.Comun` y `Hoteles.Application.Empresas`:

```csharp
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorReglas>();
builder.Services.AddAuthentication().AddJwtBearer(o => o.MapInboundClaims = false);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUsuarioActual, UsuarioActual>();
builder.Services.AddScoped<CrearHotel>();
// ...
var app = builder.Build();
app.UseExceptionHandler();   // antes de lo demás, para atrapar todo lo que viene después
// ...
app.UseAuthentication();     // justo antes de UseAuthorization
app.UseAuthorization();
```

- `AddJwtBearer()` sin opciones lee `Authentication:Schemes:Bearer` de la
  configuración, que es justo lo que escribió `user-jwts`.
- `MapInboundClaims = false`: sin esto, .NET renombra `sub` a un nombre
  largo de Microsoft y `UsuarioActual` no lo encuentra.
- `AddHttpContextAccessor()`: `UsuarioActual` lo pide para leer el token de
  la petición en curso.

Y `[Authorize]` sobre la clase `HotelesController`, debajo de
`[ApiController]` (con `using Microsoft.AspNetCore.Authorization;`). Sin
token responde 401 en vez de un 500 por el claim que falta.

Y en `HotelesController`, junto a `Listar` (escribir):

```csharp
[HttpPost]
public async Task<IActionResult> Crear(CrearHotelPedido pedido, CrearHotel crear, CancellationToken ct)
{
    var resultado = await crear.Ejecutar(pedido, ct);
    return resultado.Exito
        ? Created($"/api/hoteles/{resultado.Valor!.Id}", resultado.Valor)
        : Problem(title: resultado.Error, statusCode: resultado.Estado,
            extensions: new Dictionary<string, object?> { ["codigo"] = resultado.Codigo });
}
```

`CrearHotel` llega como parámetro de la acción: ASP.NET Core lo saca del
contenedor porque está registrado. Así el controller no tiene un constructor
con un caso de uso por cada acción.

Probado con .NET 11, las reglas de la fase 1 y un token de `user-jwts` con
`cta=1`. Sin token, o con el token alterado en un carácter, da 401. La cuenta 1 tiene las empresas 1 y 2; la empresa 3 es de la
cuenta 2:

| Petición | Respuesta |
|---|---|
| `{"IDEMPRESA":1,"NOMBRE":"Hotel Norte","Direccion":"Av. Peru 1"}` | 201: las mayúsculas del JSON no importan |
| `{"idEmpresa":2,"nombre":"  Hotel   Centro","direccion":"x"}` | 201, guardado como `Hotel Centro` en la empresa 2 |
| Otro hotel con el mismo nombre, aunque sea de la otra empresa de la cuenta | 409, `"title":"Ya existe un hotel llamado Hotel Centro."` y `"codigo":"hotel_duplicado"` |
| `{"idEmpresa":3,...}` (empresa de otra cuenta) | 404, `"La empresa no existe."` |
| Sin `idEmpresa` | 400 de `[ApiController]`, en el campo `IdEmpresa` |
| `{"idEmpresa":1,"nombre":"Hotel Sur",...,"idCuenta":2,"activo":false,"id":500}` | 201 con un id nuevo y la cuenta del usuario: los campos de más se ignoran |
| `{"idEmpresa":1,"nombre":"","direccion":"x"}` | 400 de `[ApiController]`: `"errors":{"Nombre":["The Nombre field is required."]}` |
| Nombre con solo un espacio de ancho cero (`​`) | 400 de `ManejadorReglas`: `"title":"Es obligatorio."`, `"errors":{"nombre":["Es obligatorio."]}`. Sin el manejador era 500 |
| Un Enter real dentro del string, sin escapar | 400: `'0x0A' is invalid within a JSON string` |
| `GET /api/hoteles` | 200, en camelCase: `[{"id":1,"nombre":"Hotel Centro",...}]` |

Para mandar el token, lo más cómodo es `Hoteles.Api/Hoteles.Api.http`
(Visual Studio muestra "Enviar solicitud" encima de cada petición). Borra
lo que trae de la plantilla y deja:

```http
@Hoteles.Api_HostAddress = http://localhost:5237
@token = pega_aqui_el_token

GET {{Hoteles.Api_HostAddress}}/api/hoteles
Authorization: Bearer {{token}}

###

POST {{Hoteles.Api_HostAddress}}/api/hoteles
Authorization: Bearer {{token}}
Content-Type: application/json

{"idEmpresa":1,"nombre":"Hotel Norte","direccion":"Av. Peru 1"}
```

En Scalar también se puede: en la petición, pestaña de headers, agrega
`Authorization` con `Bearer <token>`.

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
14. ¿Por qué responder 404 y no 403 a un dato de otra cuenta?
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
18. ¿Qué diferencia hay entre serializar, validar y sanitizar?
    Serializar es convertir objetos a JSON y al revés. Validar es rechazar
    lo que no cumple las reglas. Sanitizar es limpiar la entrada quitando lo
    peligroso. La defensa principal no es sanitizar: valido con lista
    blanca, parametrizo el SQL y codifico la salida según dónde se muestra.
    Sanitizo solo si tengo que aceptar HTML, y con una librería probada.
19. ¿Cómo maneja ASP.NET Core las mayúsculas en el JSON?
    Responde en camelCase y al leer no distingue mayúsculas. Se deja así
    por convención de JSON y JavaScript; `[JsonPropertyName]` solo para
    sistemas externos.
20. ¿Qué es la asignación masiva (mass assignment) y cómo la evitas?
    Que el cliente mande campos que no debería cambiar (`idCuenta`,
    `activo`, `esAdmin`) y el servidor los copie a la entidad. Se evita con
    un DTO de entrada por operación que solo tiene los campos permitidos, y
    con los datos sensibles saliendo del token, no del body.
21. ¿Por qué no envolver todas las respuestas en `{ success, message, data }`?
    Porque HTTP ya dice el éxito con el código de estado y los errores
    tienen un estándar, ProblemDetails. El envoltorio duplica eso, y si
    responde 200 con `success: false`, el monitoreo y los proxys lo cuentan
    como éxito.
22. ¿Por qué un `Resultado<T>` y no lanzar excepciones para todo?
    Porque "ya existe" o "no está disponible" son finales esperados del caso
    de uso, no fallas. Con `Resultado<T>` el flujo se lee en la firma del
    método y no cuesta lo que cuesta una excepción. Las excepciones quedan
    para lo que no debería pasar (`ReglaException` en la entidad, errores de
    programación).
23. ¿Para qué sirve `IExceptionHandler`?
    Para convertir en una respuesta HTTP las excepciones que nadie atrapó,
    en un solo lugar. Aquí `ManejadorReglas` vuelve 400 las
    `ReglaException` y deja pasar las demás, que terminan en 500.
24. ¿Por qué la regla CA1000 pide no poner métodos `static` en un tipo genérico?
    Porque para llamarlos hay que escribir el tipo completo
    (`Resultado<HotelDto>.Ok(dto)`), ya que C# no deduce `T` en esa
    posición. Con una clase no genérica aparte (`Resultado.Ok(dto)`), C# lo
    deduce del argumento.
25. Si el pedido trae un id permitido, como `idEmpresa`, ¿basta con
    validarlo como número?
    No. Es BOLA (Broken Object Level Authorization, API1 de OWASP): el
    número puede ser de otro cliente. Antes de usarlo, se lee esa empresa con
    el filtro de la cuenta del token; si no aparece, 404.
26. ¿Cómo pruebas una API con JWT si todavía no tienes login?
    Con `dotnet user-jwts create --claim ...`: firma un token de prueba y
    deja la clave en los secretos de usuario y el emisor en
    `appsettings.Development.json`. El código que lee el token es el
    definitivo, sin clases falsas que haya que borrar, y en producción ese
    token no vale porque esa configuración no existe allí.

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
    builder.Services.AddAuthentication().AddJwtBearer(o => o.MapInboundClaims = false);   // fase 8
    builder.Services.AddHttpContextAccessor();                   // fase 8
    builder.Services.AddScoped<IUsuarioActual, UsuarioActual>(); // fase 8
    builder.Services.AddScoped<CrearHotel>();                    // fase 8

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

Reemplaza `Logging` por `Serilog` y deja intacta la sección
`Authentication` que escribió `dotnet user-jwts` en la fase 8. Si la borras,
todo token da 401 con `"The signature key was not found"`.

```json
{
  "Serilog": {
    "MinimumLevel": {
      "Override": {
        "Microsoft.EntityFrameworkCore.Database.Command": "Information"
      }
    }
  },
  "Authentication": {
    "Schemes": {
      "Bearer": {
        "ValidAudiences": [
          "http://localhost:5237",
          "https://localhost:7079"
        ],
        "ValidIssuer": "dotnet-user-jwts"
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

## Fase 10. Filtro por cuenta, auditoría y errores de la base

Esta fase agrega tres cosas que EF Core hace solo, sin que cada caso de uso
las recuerde: filtrar por la cuenta del usuario en cada consulta, llenar la
auditoría en cada guardado y traducir los errores de la base.

Hasta aquí, `usuario_crea`, `fecha_crea`, `usuario_edita` y `fecha_edita`
(fase 4) quedan en cero porque nadie los llena. En esta fase los llena EF
Core solo, en cada `SaveChangesAsync`. Además se guarda un historial de qué
cambió, quién lo cambió y desde dónde, y los errores de la base (duplicado,
registro en uso) llegan al cliente como 409 y no como 500.

### Cómo lo hacía zenda y por qué aquí no

En zenda cada método del repositorio llamaba a
`_auditoriaWriter.ApplyAsync(db, _auditoriaProvider.Get())`. Eso guardaba el
usuario en `sp_set_session_context` de SQL Server, y los triggers de la base
lo leían para escribir la auditoría.

| Problema en zenda | Qué pasa | Aquí |
|---|---|---|
| La llamada se repite en cada método de cada repositorio | Un método nuevo que la olvide guarda cambios sin auditar, y nadie se entera | Un interceptor la aplica en todo `SaveChangesAsync`. No hay forma de olvidarla |
| `IAuditoriaContextWriter` está en Application y recibe `NPoco.Database` y `SqlConnection` | Application depende de detalles de infraestructura. Rompe la regla de las capas y la D de SOLID | Application solo define `IContextoAuditoria`. Todo lo de EF Core queda en Infrastructure |
| `sp_set_session_context` y triggers | Solo existe en SQL Server | El interceptor funciona igual en PostgreSQL y SQL Server |
| `catch (Exception ex) { _logger.RepoError(ex); }` y devolver una lista vacía o "Error general: {ex.Message}" | Si la base falla, la pantalla dice "no hay datos". El mensaje interno puede llegar al cliente | Sin `try/catch` en el acceso a datos. `UseExceptionHandler` (fase 8) responde 500 con ProblemDetails y Serilog (fase 9) registra el error completo |

La idea de zenda de separar "quién es el usuario" (el proveedor) de "dónde
se usa" (el escritor) es buena y se mantiene. Lo que cambia es dónde vive
cada pieza.

| Pieza | Capa y archivo | Equivale en zenda a |
|---|---|---|
| `IContextoAuditoria` y `DatosAuditoria` | `Application/Comun/IContextoAuditoria.cs` | `IAuditoriaContextProvider` |
| `ContextoAuditoriaHttp` | `Api/Seguridad/ContextoAuditoriaHttp.cs` | `AuditoriaContextFromHttpContext`, el constructor para la API |
| `ContextoAuditoriaSistema` | `Infrastructure/Jobs/ContextoAuditoriaSistema.cs` | El segundo constructor, "para JOBS" |
| `AuditoriaInterceptor` | `Infrastructure/Datos/Interceptores/AuditoriaInterceptor.cs` | `ApplyAsync` más los triggers |
| `AuditoriaCambio` | `Infrastructure/Datos/Auditoria/AuditoriaCambio.cs` | Las tablas de auditoría que llenaban los triggers |

En zenda una sola clase tenía dos constructores, uno para la API y otro para
los jobs. Aquí son dos clases, cada una con un solo motivo para cambiar (la S
de SOLID), y cada programa registra la suya.

### Paso 1. El filtro global por cuenta

Cada empresa, hotel, reserva o producto pertenece a una cuenta. Si una
consulta olvida `Where(x => x.IdCuenta == ...)`, un usuario ve los datos de
otro cliente (Broken Access Control, A01 de OWASP). En vez de confiar en que
nadie lo olvide, el `DbContext` lo agrega solo a todas las consultas.

#### Hoteles.Domain/Comun/IPerteneceACuenta.cs

```csharp
namespace Hoteles.Domain.Comun;

public interface IPerteneceACuenta
{
    int IdCuenta { get; }
}
```

`Empresa` y `Hotel` la implementan: `public class Hotel : EntidadAuditable,
IPerteneceACuenta`. Ya tienen `IdCuenta`, así que no cambia nada más. Cada
entidad nueva con `IdCuenta` (rol, usuario, habitación, reserva, producto)
hace lo mismo.

#### Hoteles.Infrastructure/Datos/AppDbContext.cs

```csharp
using System.Reflection;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Infrastructure.Datos;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options, IUsuarioActual usuario) : DbContext(options), IAppDbContext
{
    public DbSet<Cuenta> Cuentas => Set<Cuenta>();
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Hotel> Hoteles => Set<Hotel>();

    private int IdCuentaActual => usuario.IdCuenta;

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        if (Database.IsNpgsql())
            configurationBuilder.Properties<string>().UseCollation("sin_mayusculas");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        if (Database.IsNpgsql())
            modelBuilder.HasCollation("sin_mayusculas", locale: "und-u-ks-level2", provider: "icu", deterministic: false);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        var filtrar = typeof(AppDbContext).GetMethod(nameof(FiltrarPorCuenta), BindingFlags.NonPublic | BindingFlags.Instance)!;
        foreach (var tipo in modelBuilder.Model.GetEntityTypes().Where(t => typeof(IPerteneceACuenta).IsAssignableFrom(t.ClrType)))
            filtrar.MakeGenericMethod(tipo.ClrType).Invoke(this, [modelBuilder]);
    }

    private void FiltrarPorCuenta<T>(ModelBuilder modelBuilder) where T : class, IPerteneceACuenta
        => modelBuilder.Entity<T>().HasQueryFilter(x => x.IdCuenta == IdCuentaActual);
}
```

Qué hace cada parte:

| Código | Qué hace |
|---|---|
| `IUsuarioActual usuario` en el constructor | El contexto sabe de qué cuenta es el usuario de la petición (claim `cta`, fase 6) |
| `IdCuentaActual` | EF Core lo lee cada vez que ejecuta una consulta, no una sola vez. Cada petición filtra por su propia cuenta |
| `GetEntityTypes().Where(...)` | Busca todas las entidades que implementan `IPerteneceACuenta`. Una entidad nueva queda filtrada sin tocar este archivo |
| `MakeGenericMethod(...).Invoke(...)` | `HasQueryFilter` necesita el tipo concreto (`Hotel`). Como el bucle lo conoce recién al ejecutar, llama al método genérico con reflexión |
| `HasQueryFilter(x => x.IdCuenta == IdCuentaActual)` | El filtro que EF Core agrega al WHERE de toda consulta sobre esa entidad, incluidos `Include`, `Count` y `ExecuteUpdate` |

El orden importa: `ApplyConfigurationsFromAssembly` va antes del bucle, para
que las entidades ya estén en el modelo.

##### Mayúsculas iguales en los dos motores

`ConfigureConventions` y `HasCollation` corrigen una diferencia entre
motores que apareció al probar la API completa. SQL Server compara texto sin
distinguir mayúsculas (`'Hotel Sur' = 'hotel sur'` es verdadero) y PostgreSQL
sí las distingue. Sin estas líneas, en PostgreSQL se podían crear "Hotel Sur"
y "hotel sur" en la misma cuenta: la revisión de `CrearHotel` y el índice
único las veían como distintas. En SQL Server, el segundo daba 409.

| Código | Qué hace |
|---|---|
| `HasCollation("sin_mayusculas", locale: "und-u-ks-level2", provider: "icu", deterministic: false)` | Crea en PostgreSQL una collation ICU que compara sin distinguir mayúsculas. `ks-level2` sí distingue tildes, igual que la collation por defecto de SQL Server (`CI_AS`) |
| `Properties<string>().UseCollation(...)` | La aplica a todas las columnas de texto del modelo |
| `if (Database.IsNpgsql())` | Solo en PostgreSQL. SQL Server ya se comporta así. La migración de cada motor sale con lo suyo |

Probado con la API completa en PostgreSQL 18 y SQL Server Express:

| Petición | PostgreSQL sin collation | Con collation, en los dos motores |
|---|---|---|
| Crear "Hotel Sur" y después "hotel sur" | 201 las dos | La segunda da 409, `hotel_duplicado` |
| `INSERT` directo de "HOTEL CENTRO" si ya existe "Hotel Centro" | Entra | El índice único lo rechaza |
| `Where(h => h.Nombre == "HOTEL SUR")` | No encuentra nada | Encuentra "Hotel Sur" |
| `StartsWith("hotel")` y `Contains("hotel")` | Sin resultados | Los tres hoteles |

Una collation no determinística no permite `LIKE` en PostgreSQL 17 o
anterior. Desde PostgreSQL 18 sí, y la prueba confirmó que `StartsWith` y
`Contains` funcionan.

Probado con PostgreSQL 18 (cuenta 1 con dos empresas y tres hoteles,
cuenta 2 con una empresa y un hotel):

| Prueba | Resultado |
|---|---|
| Listar hoteles como cuenta 1 | Los tres de la cuenta 1, de sus dos empresas |
| Buscar el hotel de la cuenta 2 como cuenta 1 | No lo encuentra: la API responde 404, no 403 (fase 8) |
| SQL generado | `WHERE h.id_cuenta = @ef_filter__IdCuentaActual` |
| Listar empresas como cuenta 2 | Solo la suya |
| `IgnoreQueryFilters()` | Todos: por eso se usa solo en el panel del superadministrador (fase 6) |
| Token sin claim `cta` | La consulta falla con "El token no trae el claim cta." en vez de mostrar todo |

El último caso es a propósito: si falta la cuenta, es mejor fallar que
devolver datos de todas. Un proceso de Hangfire, que no tiene token, usará
`IgnoreQueryFilters()` y filtrará a mano, o su propia implementación de
`IUsuarioActual`.

La tabla `cuenta` no implementa la interfaz (su clave es `Id`, no
`IdCuenta`). Cuando un caso de uso lea la cuenta del usuario, filtra con
`usuario.IdCuenta` a mano.

### Paso 2. Qué necesita saber Application

#### Hoteles.Application/Comun/IContextoAuditoria.cs

```csharp
namespace Hoteles.Application.Comun;

public sealed record DatosAuditoria(int IdUsuario, string? Ip, string? Navegador, string? TraceId);

public interface IContextoAuditoria
{
    DatosAuditoria Actual();
}
```

`TraceId` es el id de la petición que Serilog ya escribe en cada log (fase
9). Con ese dato, desde una fila del historial llegas a todos los logs de la
petición que hizo el cambio.

### Paso 3. De dónde salen los datos

#### Hoteles.Api/Seguridad/ContextoAuditoriaHttp.cs

```csharp
using System.Diagnostics;
using System.Globalization;
using Hoteles.Application.Comun;

namespace Hoteles.Api.Seguridad;

public sealed class ContextoAuditoriaHttp(IHttpContextAccessor accesor) : IContextoAuditoria
{
    private static readonly DatosAuditoria Sistema = new(1, null, "sistema", null);

    public DatosAuditoria Actual()
    {
        var http = accesor.HttpContext;
        if (http is null)
            return Sistema;

        var sub = http.User.FindFirst("sub")?.Value;
        return new DatosAuditoria(
            sub is null ? 0 : int.Parse(sub, CultureInfo.InvariantCulture),
            http.Connection.RemoteIpAddress?.ToString(),
            http.Request.Headers.UserAgent.ToString(),
            Activity.Current?.TraceId.ToString());
    }
}
```

- Sin petición HTTP (un comando de consola como `crear-superadmin`, fase 7,
  o un proceso en segundo plano dentro de la API), guarda como el usuario 1,
  "sistema".

- No usa `IUsuarioActual` porque ese lanza una excepción si no hay usuario.
  Una petición anónima que guarda algo (el registro de una reserva web, por
  ejemplo) queda con usuario 0 en vez de fallar.
- La IP es la del proxy si la API está detrás de Caddy o IIS. Para que sea la
  del cliente, en producción ya activas los encabezados reenviados
  (`ASPNETCORE_FORWARDEDHEADERS_ENABLED`, GUIA_DESPLIEGUE).

#### Hoteles.Infrastructure/Jobs/ContextoAuditoriaSistema.cs

```csharp
using Hoteles.Application.Comun;

namespace Hoteles.Infrastructure.Jobs;

public sealed class ContextoAuditoriaSistema : IContextoAuditoria
{
    private static readonly DatosAuditoria Sistema = new(1, null, "sistema", null);
    public DatosAuditoria Actual() => Sistema;
}
```

Los procesos de Hangfire no tienen petición ni token. Guardan con el usuario
1, "sistema", el mismo que usan los catálogos globales. Esta clase se usa
cuando llegue Hangfire; hoy solo la creas.

### Paso 4. La tabla del historial

#### Hoteles.Infrastructure/Datos/Auditoria/AuditoriaCambio.cs

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hoteles.Infrastructure.Datos.Auditoria;

public sealed class AuditoriaCambio
{
    public long Id { get; set; }
    public string Entidad { get; set; } = "";
    public string Clave { get; set; } = "";
    public string Accion { get; set; } = "";
    public string Cambios { get; set; } = "";
    public int IdUsuario { get; set; }
    public string? Ip { get; set; }
    public string? TraceId { get; set; }
    public DateTime Fecha { get; set; }
}

public sealed class AuditoriaCambioConfiguracion : IEntityTypeConfiguration<AuditoriaCambio>
{
    public void Configure(EntityTypeBuilder<AuditoriaCambio> builder)
    {
        builder.ToTable("auditoria_cambio");
        builder.Property(x => x.Entidad).HasMaxLength(100);
        builder.Property(x => x.Clave).HasMaxLength(100);
        builder.Property(x => x.Accion).HasMaxLength(10);
        builder.Property(x => x.Ip).HasMaxLength(45);
        builder.Property(x => x.TraceId).HasMaxLength(32);
        builder.HasIndex(x => new { x.Entidad, x.Clave });
    }
}
```

- Va en Infrastructure y no en Domain: no tiene reglas del negocio, es un
  registro técnico de la base.
- No hereda de `EntidadAuditable`: auditar la auditoría sería un bucle.
- `Cambios` guarda un JSON con `{ campo: { antes, despues } }`. Una tabla con
  una fila por campo también vale, pero el JSON se lee entero en una pantalla
  de historial con una sola consulta.
- `Ip` mide 45 porque es el largo máximo de una IPv6 escrita como texto.
- El índice `(entidad, clave)` es para la consulta "historial de este
  hotel".
- `ApplyConfigurationsFromAssembly` (fase 5) la toma sola. No hace falta un
  `DbSet` en `IAppDbContext`, porque Application no la usa; el interceptor la
  escribe con `db.Set<AuditoriaCambio>()`.

### Paso 5. El interceptor

#### Hoteles.Infrastructure/Datos/Interceptores/AuditoriaInterceptor.cs

```csharp
using System.Text.Json;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Hoteles.Infrastructure.Datos.Auditoria;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Hoteles.Infrastructure.Datos.Interceptores;

public sealed class AuditoriaInterceptor(IContextoAuditoria contexto, TimeProvider reloj) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Aplicar(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Aplicar(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void Aplicar(DbContext? db)
    {
        if (db is null)
            return;

        var datos = contexto.Actual();
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var historial = new List<AuditoriaCambio>();

        foreach (var e in db.ChangeTracker.Entries<EntidadAuditable>())
        {
            switch (e.State)
            {
                case EntityState.Added:
                    e.Entity.UsuarioCrea = datos.IdUsuario;
                    e.Entity.FechaCrea = ahora;
                    break;
                case EntityState.Modified:
                    e.Entity.UsuarioEdita = datos.IdUsuario;
                    e.Entity.FechaEdita = ahora;
                    e.Property(x => x.UsuarioCrea).IsModified = false;
                    e.Property(x => x.FechaCrea).IsModified = false;
                    historial.Add(Cambio(e, "editar", datos, ahora));
                    break;
                case EntityState.Deleted:
                    historial.Add(Cambio(e, "eliminar", datos, ahora));
                    break;
            }
        }

        db.Set<AuditoriaCambio>().AddRange(historial);
    }

    private static AuditoriaCambio Cambio(EntityEntry e, string accion, DatosAuditoria datos, DateTime ahora)
    {
        var propiedades = e.Properties
            .Where(p => accion == "eliminar" || (p.IsModified && !Equals(p.OriginalValue, p.CurrentValue)))
            .Where(p => p.Metadata.Name is not (nameof(EntidadAuditable.UsuarioEdita) or nameof(EntidadAuditable.FechaEdita)))
            .ToDictionary(p => p.Metadata.Name, p => new { antes = p.OriginalValue, despues = accion == "eliminar" ? null : p.CurrentValue });

        return new AuditoriaCambio
        {
            Entidad = e.Metadata.ClrType.Name,
            Clave = string.Join(",", e.Properties.Where(p => p.Metadata.IsPrimaryKey()).Select(p => p.CurrentValue)),
            Accion = accion,
            Cambios = JsonSerializer.Serialize(propiedades),
            IdUsuario = datos.IdUsuario,
            Ip = datos.Ip,
            TraceId = datos.TraceId,
            Fecha = ahora,
        };
    }
}
```

Qué hace cada parte:

| Código | Qué hace |
|---|---|
| `SaveChangesInterceptor` | EF Core lo llama justo antes de armar los INSERT, UPDATE y DELETE de `SaveChanges` |
| `SavingChanges` y `SavingChangesAsync` | Las dos versiones. Si solo sobrescribes la async, un `SaveChanges()` sin `Async` se salta la auditoría |
| `Entries<EntidadAuditable>()` | Todas las entidades que heredan de `EntidadAuditable` y que el contexto está siguiendo. Una entidad nueva queda auditada solo por heredar |
| `IsModified = false` en `UsuarioCrea` y `FechaCrea` | Aunque un caso de uso las cambie por error, el UPDATE no las incluye. Quién creó el registro no se puede reescribir |
| `!Equals(p.OriginalValue, p.CurrentValue)` | Solo entran al historial los campos que de verdad cambiaron |
| Sin historial en `Added` | `usuario_crea` y `fecha_crea` ya dicen quién y cuándo. Además, antes de guardar la clave todavía no existe |
| `reloj.GetUtcNow().UtcDateTime` | Siempre UTC. PostgreSQL rechaza un `DateTime` local en `timestamptz` |
| `db.Set<AuditoriaCambio>().AddRange(historial)` | El historial entra en el mismo `SaveChanges`, en la misma transacción. Si el guardado falla, el historial tampoco queda |

`EntidadAuditable` tiene `set` público (fase 4) justamente para que el
interceptor pueda llenarla desde Infrastructure. El constructor y los métodos
de cada entidad nunca tocan esos campos.

### Paso 6. Los errores de la base como 409

Dos peticiones al mismo tiempo pueden pasar la revisión de "el nombre ya
existe" de `CrearHotel` (fase 8), y solo el índice único las frena. Sin nada
más, eso llega como `DbUpdateException` y termina en 500. El paquete
`EntityFrameworkCore.Exceptions` convierte el error de cada motor en una
excepción con nombre.

Instala en `Hoteles.Infrastructure` (la versión 11.0.0 sirve para EF Core
11):

```powershell
dotnet add Hoteles.Infrastructure package EntityFrameworkCore.Exceptions.PostgreSQL
dotnet add Hoteles.Infrastructure package EntityFrameworkCore.Exceptions.SqlServer
```

#### Hoteles.Api/Middleware/ManejadorBaseDatos.cs

```csharp
using EntityFramework.Exceptions.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Hoteles.Api.Middleware;

public sealed class ManejadorBaseDatos(IProblemDetailsService problemas) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var titulo = exception switch
        {
            UniqueConstraintException => "Ya existe un registro con esos datos.",
            ReferenceConstraintException => "El registro está en uso o hace referencia a uno que no existe.",
            _ => null,
        };
        if (titulo is null)
            return false;

        httpContext.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problemas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails { Status = StatusCodes.Status409Conflict, Title = titulo },
            Exception = exception,
        });
    }
}
```

- El mensaje es general a propósito: el nombre del índice o de la tabla no
  sale al cliente. El detalle completo sí queda en el log.
- `ReferenceConstraintException` es, por ejemplo, borrar una empresa que
  tiene hoteles (`OnDelete(Restrict)`, fase 5).
- La revisión previa de `CrearHotel` se queda: da un mensaje claro en el caso
  normal. El 409 de aquí cubre la carrera entre dos peticiones.

### Paso 7. Registrar todo

En `DependencyInjection.cs` (fase 6), `AddDbContext` pasa a recibir también
el proveedor de servicios (`sp`) para pedir el interceptor, y cada motor
activa su traductor de errores:

```csharp
services.AddScoped<AuditoriaInterceptor>();
services.AddDbContext<AppDbContext>((sp, opciones) =>
{
    switch (motor)
    {
        case "PostgreSql":
            opciones.UseNpgsql(cadena, x => x.MigrationsAssembly("Hoteles.Migrations.PostgreSql"));
            EntityFramework.Exceptions.PostgreSQL.ExceptionProcessorExtensions.UseExceptionProcessor(opciones);
            break;
        case "SqlServer":
            opciones.UseSqlServer(cadena, x => x.MigrationsAssembly("Hoteles.Migrations.SqlServer"));
            EntityFramework.Exceptions.SqlServer.ExceptionProcessorExtensions.UseExceptionProcessor(opciones);
            break;
        default:
            throw new InvalidOperationException($"Motor de base de datos no soportado: {motor}");
    }
    opciones.UseSnakeCaseNamingConvention();
    opciones.AddInterceptors(sp.GetRequiredService<AuditoriaInterceptor>());
});
```

Agrega `using Hoteles.Infrastructure.Datos.Interceptores;`.

- `AddScoped<AuditoriaInterceptor>()`: el interceptor pide
  `IContextoAuditoria`, que es de cada petición. Por eso es Scoped y se pide
  dentro de `AddDbContext`, que también es Scoped.
- `UseExceptionProcessor` se llama con el nombre completo de la clase. Los dos
  paquetes tienen un método con el mismo nombre; con los dos `using` a la
  vez, la llamada sería ambigua.

En `Program.cs`:

```csharp
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IContextoAuditoria, ContextoAuditoriaHttp>();
builder.Services.AddExceptionHandler<ManejadorReglas>();
builder.Services.AddExceptionHandler<ManejadorBaseDatos>();
```

`AddHttpContextAccessor()` ya está desde la fase 6. Si ya registraste
`TimeProvider`, no lo repitas.

### Paso 8. La migración

En la Consola del Administrador de paquetes, una vez por motor, como en la
fase 7:

```powershell
Add-Migration Auditoria -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
Add-Migration Auditoria -Project Hoteles.Migrations.SqlServer -StartupProject Hoteles.Api -Args "--BaseDatos:Motor=SqlServer"
Update-Database -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api
```

Crea la tabla `auditoria_cambio` con su índice.

Antes de aplicarla, corrige el `Down` de la migración de PostgreSQL
(`..._Auditoria.cs` en `Hoteles.Migrations.PostgreSql`). EF Core lo genera
en mal orden: borra la collation (`AlterDatabase()` con
`OldAnnotation("Npgsql:CollationDefinition:sin_mayusculas", ...)`) antes de
quitarla de las columnas, y PostgreSQL responde `2BP01: no se puede
eliminar ordenamiento (collation) sin_mayusculas porque otros objetos
dependen de él`. Mueve ese bloque `AlterDatabase()` al final del `Down`,
después de todos los `AlterColumn`. El `Up` está bien.

Por qué importa aunque nunca deshagas en producción: `Update-Database 0`
(o volver a una migración anterior en tu PC) usa el `Down`. Una migración
cuyo `Down` falla te deja sin forma de retroceder. Revisa siempre el `Down`
que genera EF, no solo el `Up`. La migración corre en una transacción, así
que si falla no deja nada a medias.

### Paso 9. Probarlo

Lo probé con .NET 11, EF Core 11, PostgreSQL 18 y SQL Server Express, con el
mismo resultado en los dos:

| Paso | Resultado |
|---|---|
| El usuario 7 crea el hotel "Centro" | `usuario_crea = 7` y `fecha_crea` en UTC, sin que el caso de uso los toque |
| El usuario 9 lo renombra a "Centro Lima" y además pone `UsuarioCrea = 999` | `usuario_crea` sigue en 7 y `usuario_edita = 9`. Historial: `editar Hotel#1 usuario=9 ip=10.0.0.9 {"Nombre":{"antes":"Centro","despues":"Centro Lima"}}` |
| Crear otro hotel "Centro Lima" en la misma cuenta | `UniqueConstraintException` (índice `ix_hotel_id_cuenta_nombre`): 409 |
| Borrar la empresa que tiene el hotel | `ReferenceConstraintException`: 409 |
| El usuario 9 borra el hotel | Historial `eliminar` con todos los valores que tenía |
| En un mismo guardado, renombrar un hotel y crear dos con el mismo nombre | Falla por el duplicado y no queda historial del renombre: todo va en una sola transacción |

Por la API: renombra un hotel desde Scalar y revisa la tabla:

```sql
SELECT accion, entidad, clave, id_usuario, ip, cambios, fecha
FROM auditoria_cambio ORDER BY id DESC LIMIT 5;
```

En SQL Server, `SELECT TOP 5 ...` en vez de `LIMIT 5`.

### Qué no audita el interceptor

| Caso | Por qué | Qué hacer |
|---|---|---|
| `ExecuteUpdateAsync` y `ExecuteDeleteAsync` (fase 11) | No pasan por `SaveChanges` | Llenar `usuario_edita` y `fecha_edita` en el `SetProperty`. Si necesitas historial, cargar y guardar con `SaveChanges` |
| SQL propio con `ExecuteSql` | Igual | Evitarlo para cambios. Si es inevitable, escribir la auditoría en el mismo SQL |
| Cambios hechos a mano en la base | No pasan por la aplicación | El usuario de la aplicación no debe ser dueño de la base (fase 0). Para el DBA, auditoría del propio motor (`pgaudit`, SQL Server Audit) |

El historial no reemplaza al log. El log de Serilog responde "qué pasó en el
sistema y por qué falló". La tabla `auditoria_cambio` responde "quién cambió
este dato y qué valor tenía antes", y se puede mostrar en una pantalla del
sistema.

Listo cuando: crear y editar un hotel llena los cuatro campos solos, el
historial guarda la edición y un nombre repetido responde 409.

<details><summary>Preguntas de entrevista</summary>

1. ¿Por qué un interceptor y no llenar los campos en cada caso de uso?
   Porque se aplica a todo `SaveChanges` sin que nadie lo recuerde. Repetirlo
   en cada método es fácil de olvidar en uno nuevo.
2. ¿Por qué no triggers con contexto de sesión?
   Son propios de un motor y, con el pool de conexiones, el contexto hay que
   limpiarlo en cada uso o la conexión siguiente lo hereda. El interceptor
   funciona igual en PostgreSQL y SQL Server.
3. ¿El historial se guarda aunque falle el cambio?
   No. Va en el mismo `SaveChanges` y en la misma transacción: se guardan los
   dos o ninguno.
4. ¿Qué cambios se escapan de la auditoría?
   `ExecuteUpdate`, `ExecuteDelete`, el SQL propio y los cambios hechos fuera
   de la aplicación.
5. ¿Por qué `IContextoAuditoria` en Application y su implementación en Api?
   Application dice qué necesita (usuario, IP, petición) sin saber de HTTP.
   Api lo saca de la petición y los jobs tienen su propia implementación. Es
   inversión de dependencias.
6. ¿Por qué no atrapas `DbUpdateException` en cada caso de uso?
   Porque un `IExceptionHandler` lo hace una sola vez para todo el sistema. El
   caso de uso solo se ocupa de su regla.

</details>

---

## Fase 11. Consultas rápidas con millones de filas

Cuando la tabla `reserva` pase del millón de filas, una consulta que hoy tarda
2 ms puede tardar medio segundo. Esta fase te enseña a encontrar esas
consultas y a corregirlas sin dejar EF Core.

Requisito: la entidad `Reserva` del módulo Reservas, con `DbSet<Reserva>
Reservas` en `IAppDbContext`. Los ejemplos usan estas columnas: `id`,
`id_cuenta`, `id_hotel`, `id_huesped`, `fecha_ingreso`, `fecha_salida`,
`estado`, `total` y las de auditoría. Si todavía no tienes Reservas, lee la
fase ahora y aplícala cuando llegues.

Todas las cifras de esta fase salen de una prueba con .NET 11 y EF Core 11,
con 2 000 000 de reservas repartidas en 20 hoteles de 2 empresas (unas 100 000
por hotel), en la misma PC con PostgreSQL 18 y SQL Server Express. Cada cifra
es la mediana de 5 ejecuciones. En un servidor los números cambian, pero la
diferencia entre una forma y otra se mantiene.

El orden importa: primero mides, después corriges. Agregar índices o
reescribir consultas sin medir es adivinar.

### Paso 1. Encontrar las consultas lentas

En desarrollo ya ves el SQL en la consola (fase 9). En producción necesitas
que la aplicación te avise sola. Un interceptor de comandos registra en el
log toda consulta que pase de 500 ms, con su SQL.

#### Hoteles.Infrastructure/Datos/Interceptores/ConsultaLentaInterceptor.cs

```csharp
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Hoteles.Infrastructure.Datos.Interceptores;

public sealed partial class ConsultaLentaInterceptor(ILogger<ConsultaLentaInterceptor> logger) : DbCommandInterceptor
{
    private static readonly TimeSpan Limite = TimeSpan.FromMilliseconds(500);

    public override ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command, CommandExecutedEventData eventData, DbDataReader result, CancellationToken cancellationToken = default)
    {
        Revisar(command, eventData);
        return base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }

    public override ValueTask<int> NonQueryExecutedAsync(
        DbCommand command, CommandExecutedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        Revisar(command, eventData);
        return base.NonQueryExecutedAsync(command, eventData, result, cancellationToken);
    }

    private void Revisar(DbCommand command, CommandExecutedEventData eventData)
    {
        if (eventData.Duration > Limite)
            ConsultaLenta(logger, (long)eventData.Duration.TotalMilliseconds, command.CommandText);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Consulta lenta: {Milisegundos} ms\n{Sql}")]
    private static partial void ConsultaLenta(ILogger logger, long milisegundos, string sql);
}
```

En `DependencyInjection.cs`, `AddDbContext` ya recibe el proveedor de
servicios (`sp`) desde la fase 10. Agrega el interceptor junto al de
auditoría:

```csharp
opciones.AddInterceptors(
    sp.GetRequiredService<AuditoriaInterceptor>(),
    new ConsultaLentaInterceptor(sp.GetRequiredService<ILogger<ConsultaLentaInterceptor>>()));
```

Agrega `using Microsoft.Extensions.Logging;`.

Para saber de qué caso de uso salió la consulta, márcala con `TagWith`:

```csharp
db.Reservas.TagWith("ListarReservas").Where(...)
```

El texto llega como comentario al inicio del SQL. Lo ves en el log, en el
interceptor y en las herramientas del motor:

```
warn: Hoteles.Infrastructure.Datos.Interceptores.ConsultaLentaInterceptor
      Consulta lenta: 51 ms
-- ListarReservas
SELECT r.id, r.estado, ... FROM reserva AS r WHERE ...
```

(Salida real de la prueba, con el límite bajado a 20 ms.)

Cuando ya sabes cuál es la consulta, mira cómo la ejecuta el motor:

| Motor | Cómo ver el plan | En producción |
|---|---|---|
| PostgreSQL | `EXPLAIN (ANALYZE, BUFFERS)` delante del SQL, en pgAdmin o psql | La extensión `pg_stat_statements` guarda las consultas más costosas |
| SQL Server | En SSMS, Incluir plan de ejecución real (Ctrl+M) y ejecutar | Query Store, activado por defecto desde SQL Server 2022 |

El SQL exacto lo sacas con `consulta.ToQueryString()` o del log. En el plan
busca dos cosas: `Seq Scan` o `Clustered Index Scan` sobre una tabla grande
(la recorre entera) y una diferencia grande entre las filas estimadas y las
reales.

### Paso 2. Índices pensados para la consulta

EF Core crea solo un índice por cada clave foránea. Sirve para validar la
relación, pero casi nunca para los listados. El índice correcto sale de la
consulta: qué filtra y cómo ordena.

El listado de reservas filtra por cuenta (el filtro global), por hotel, y
ordena por fecha de ingreso. Esa es la forma del índice.

#### Hoteles.Infrastructure/Datos/Configuraciones/ReservaConfiguracion.cs (parte del índice)

```csharp
var listado = builder.HasIndex(x => new { x.IdCuenta, x.IdHotel, x.FechaIngreso, x.Id })
    .HasDatabaseName("ix_reserva_listado");
SqlServerIndexBuilderExtensions.IncludeProperties(listado, x => new { x.FechaSalida, x.Estado, x.Total, x.IdHuesped });
NpgsqlIndexBuilderExtensions.IncludeProperties(listado, x => new { x.FechaSalida, x.Estado, x.Total, x.IdHuesped });
```

Cada motor recibe su versión en su migración:

```sql
-- PostgreSQL
CREATE INDEX ix_reserva_listado ON reserva (id_cuenta, id_hotel, fecha_ingreso, id) INCLUDE (fecha_salida, estado, total, id_huesped);
-- SQL Server
CREATE INDEX [ix_reserva_listado] ON [reserva] ([id_cuenta], [id_hotel], [fecha_ingreso], [id]) INCLUDE ([fecha_salida], [estado], [total], [id_huesped]);
```

Por qué así:

- Primero van las columnas que se comparan con `=` (`id_cuenta`,
  `id_hotel`), después la del rango o del orden (`fecha_ingreso`). Al revés,
  el índice no sirve para buscar un hotel.
- `id_cuenta` va primero porque el filtro global la agrega a todas las
  consultas. Si falta en el índice, el motor tiene que ir a la tabla a
  revisarla fila por fila. En SQL Server eso hizo que, con solo el índice de
  `id_hotel`, prefiriera recorrer los 2 millones de filas (550 ms).
- `id` al final deja el orden único. Dos reservas del mismo día siempre salen
  en el mismo orden, y eso lo necesita la paginación por cursor (paso 4).
- `INCLUDE` guarda columnas extra en el índice sin ordenarlas por ellas. El
  listado se responde solo con el índice, sin ir a la tabla. Se llama índice
  cubriente.
- `IncludeProperties` se llama con el nombre de la clase porque los dos
  proveedores tienen un método con la misma firma. Escrito como
  `listado.IncludeProperties(...)` da el error CS0121 (llamada ambigua). Cada
  llamada guarda su dato y cada motor lee solo el suyo.

| Consulta (hotel con 100 000 reservas) | Solo índices de FK, PostgreSQL | Con el índice, PostgreSQL | Solo índices de FK, SQL Server | Con el índice, SQL Server |
|---|---|---|---|---|
| Página 1 del listado (20 filas) | 49 ms | 0,9 ms | 549 ms | 0,8 ms |
| Contar las reservas del hotel | 13 ms | 8 ms | 452 ms | 18 ms |

Cada índice tiene su costo. Ocupa disco y cada INSERT o UPDATE también lo
actualiza. Crea índices para las consultas que se usan mucho o que el
interceptor marcó como lentas, no "por si acaso". Un índice que nadie usa es
puro costo.

### Paso 3. Traer solo lo que se muestra

Ya lo usas desde la fase 8, pero con millones de filas cuenta mucho más:

| Regla | Por qué |
|---|---|
| `AsNoTracking()` en toda consulta que solo lee | El seguimiento de cambios guarda una copia de cada fila. Leer entidades completas con seguimiento fue casi 3 veces más lento (719 ms contra 250 ms con 100 000 filas) |
| `Select` a un DTO con las columnas que se muestran | Viaja menos y el índice cubriente puede responder solo |
| Filtrar antes de `ToListAsync` | `ToListAsync()` y después `.Where(...)` trae la tabla entera a memoria y filtra ahí |
| No usar `Include` en listados | `Include` trae entidades completas. Con `Select`, EF Core arma el JOIN solo con lo que pides (`r.Huesped.Nombre`) |
| `AsSplitQuery()` si traes varias colecciones | Dos `Include` de colecciones multiplican las filas (explosión cartesiana). `AsSplitQuery` lo parte en una consulta por colección |
| Nunca una consulta dentro de un `foreach` | Es el problema N+1: 1 consulta para la lista y una más por cada fila. Arma una sola consulta con `Select` o con `Where(x => ids.Contains(x.Id))` |

### Paso 4. Filtros que aprovechan el índice

Un filtro aprovecha el índice si la columna queda sola a un lado de la
comparación. Si le aplicas una función, el motor tiene que calcularla fila por
fila. En inglés a esto le dicen consulta sargable.

| Mal (no usa el índice) | Bien | Prueba con índice, PostgreSQL | SQL Server |
|---|---|---|---|
| `r.FechaIngreso.Year == 2025 && r.FechaIngreso.Month == 3` | `r.FechaIngreso >= desde && r.FechaIngreso < desde.AddMonths(1)` | 15 ms contra 0,8 ms | 28 ms contra 0,9 ms |
| `h.Nombre.ToLower() == texto.ToLower()` | Guardar el texto ya normalizado (`Texto.Linea`) y comparar directo | | |
| `h.Nombre.Contains(texto)` (`LIKE '%texto%'`) | `h.Nombre.StartsWith(texto)` si basta buscar por el inicio | | |

Las dos últimas filas son reglas conocidas de los dos motores, no las medí en
esta prueba. Buscar texto en medio de la palabra en millones de filas necesita
otra herramienta: búsqueda de texto completo del motor, o un índice trigram
(`pg_trgm`) en PostgreSQL.

Un detalle de PostgreSQL: `StartsWith` usa el índice solo si la collation de
la columna es `C` o si el índice se creó con `text_pattern_ops`. En SQL Server
lo usa siempre.

### Paso 5. Paginación por cursor

`Skip(n).Take(20)` se traduce a `OFFSET n`. El motor lee y descarta las n
filas anteriores antes de darte las 20. La página 1 es rápida; la 4500 no.

La paginación por cursor (keyset) recuerda dónde terminó la página anterior y
pide "las 20 siguientes después de esta fecha y este id". Con el índice del
paso 2, el motor salta directo a ese punto.

| Hotel con 100 000 reservas, con índice | PostgreSQL | SQL Server |
|---|---|---|
| Página 1 | 0,9 ms | 0,8 ms |
| Página 4500 con `OFFSET` (salta 90 000 filas) | 58 ms | 16 ms |
| Página 4501 con cursor | 0,6 ms | 0,5 ms |

El cursor cuesta lo mismo en la página 1 que en la 4501.

#### Hoteles.Application/Comun/PaginaCursor.cs

```csharp
namespace Hoteles.Application.Comun;

public sealed record PaginaCursor<T>(IReadOnlyList<T> Items, string? Siguiente);
```

#### Hoteles.Application/Reservas/ListarReservas.cs

```csharp
using System.Globalization;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Hoteles.Domain.Reservas;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Reservas;

public sealed record ReservaFila(long Id, DateOnly FechaIngreso, DateOnly FechaSalida, string Huesped, EstadoReserva Estado, decimal Total);

public sealed class ListarReservas(IAppDbContext db)
{
    public async Task<PaginaCursor<ReservaFila>> Ejecutar(int idHotel, string? cursor, int tamano, CancellationToken ct)
    {
        tamano = Math.Clamp(tamano, 1, 100);
        var consulta = db.Reservas.AsNoTracking().Where(r => r.IdHotel == idHotel);

        if (cursor is not null)
        {
            var (fecha, id) = LeerCursor(cursor);
            consulta = consulta.Where(r => r.FechaIngreso <= fecha && (r.FechaIngreso < fecha || r.Id < id));
        }

        var items = await consulta
            .OrderByDescending(r => r.FechaIngreso).ThenByDescending(r => r.Id)
            .Take(tamano + 1)
            .Select(r => new ReservaFila(r.Id, r.FechaIngreso, r.FechaSalida, r.Huesped.Nombre, r.Estado, r.Total))
            .ToListAsync(ct);

        string? siguiente = null;
        if (items.Count > tamano)
        {
            items.RemoveAt(tamano);
            var ultima = items[^1];
            siguiente = string.Create(CultureInfo.InvariantCulture, $"{ultima.FechaIngreso:yyyy-MM-dd}_{ultima.Id}");
        }
        return new PaginaCursor<ReservaFila>(items, siguiente);
    }

    private static (DateOnly Fecha, long Id) LeerCursor(string cursor)
    {
        var partes = cursor.Split('_');
        if (partes.Length == 2
            && DateOnly.TryParseExact(partes[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha)
            && long.TryParse(partes[1], CultureInfo.InvariantCulture, out var id))
            return (fecha, id);
        throw new ReglaException("El cursor no es válido.", "cursor");
    }
}
```

Qué hace cada parte:

| Código | Qué hace |
|---|---|
| `Math.Clamp(tamano, 1, 100)` | Nadie pide 1 000 000 de filas de golpe con `?tamano=1000000` |
| `Take(tamano + 1)` | Pide una fila de más. Si llega, hay página siguiente, y no hace falta contar |
| `ThenByDescending(r => r.Id)` | Desempate: sin él, dos reservas del mismo día podrían repetirse o perderse entre páginas |
| `r.FechaIngreso <= fecha && (r.FechaIngreso < fecha \|\| r.Id < id)` | "Después de la última fila vista". La primera parte, que parece de más, es la que deja al motor saltar en el índice. Con solo el `\|\|` (`fecha < f \|\| (fecha == f && id < i)`), PostgreSQL tardó 28 ms en vez de 0,7 ms |
| `siguiente = "2024-04-20_1233080"` | El cursor es la fecha y el id de la última fila. El frontend lo devuelve tal cual para pedir la página que sigue |
| `ReglaException` | Un cursor alterado a mano responde 400 con `ManejadorReglas` (fase 8), no 500 |

En `HotelesController`, con la ruta `GET /api/hoteles/{idHotel}/reservas?cursor=...&tamano=20`:

```csharp
[HttpGet("{idHotel:int}/reservas")]
public async Task<IActionResult> Reservas(int idHotel, string? cursor, ListarReservas listar, CancellationToken ct, int tamano = 20)
    => Ok(await listar.Ejecutar(idHotel, cursor, tamano, ct));
```

Y en `Program.cs`, junto a `CrearHotel`:

```csharp
builder.Services.AddScoped<ListarReservas>();
builder.Services.AddScoped<OcupacionPorDia>();
builder.Services.AddScoped<MarcarNoPresentados>();
```

`MarcarNoPresentados` (paso 6) pide `TimeProvider`. Si todavía no lo
registraste, agrega `builder.Services.AddSingleton(TimeProvider.System);`.

El filtro global por cuenta sigue funcionando: si piden un hotel de otra
cuenta, la lista llega vacía.

Lo que pierdes con el cursor:

- No puedes saltar a la página 37. Solo se avanza: "Cargar más" o scroll
  infinito. Para reservas, ventas y movimientos de almacén es lo normal.
- No trae el total. Contar 100 000 filas costó 8 ms en PostgreSQL y 18 ms en
  SQL Server con índice, y crece con la tabla. Si la pantalla necesita "1 234
  resultados", cuenta aparte y solo en la primera página, o muestra "más de
  1 000".

`Pagina<T>` con `Skip` y `Take` sigue sirviendo para tablas que no crecen
(catálogos, usuarios, habitaciones) y para pantallas que necesitan ir a una
página exacta.

### Paso 6. Cambios masivos sin cargar las filas

Para cambiar muchas filas con la misma regla, cargarlas, modificarlas y llamar
a `SaveChangesAsync` es lento: EF Core trae cada fila a memoria y manda un
UPDATE por cada una (agrupados en lotes). `ExecuteUpdateAsync` manda un solo
UPDATE con el WHERE.

#### Hoteles.Application/Reservas/MarcarNoPresentados.cs

```csharp
using Hoteles.Application.Comun;
using Hoteles.Domain.Reservas;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Reservas;

public sealed class MarcarNoPresentados(IAppDbContext db, IUsuarioActual usuario, TimeProvider reloj)
{
    public Task<int> Ejecutar(int idHotel, CancellationToken ct)
    {
        var ahora = reloj.GetUtcNow().UtcDateTime;
        var hoy = DateOnly.FromDateTime(ahora);
        return db.Reservas
            .Where(r => r.IdHotel == idHotel && r.Estado == EstadoReserva.Confirmada && r.FechaIngreso < hoy)
            .ExecuteUpdateAsync(s => s
                .SetProperty(r => r.Estado, EstadoReserva.NoSePresento)
                .SetProperty(r => r.UsuarioEdita, usuario.Id)
                .SetProperty(r => r.FechaEdita, ahora), ct);
    }
}
```

| Cambiar unas 100 000 reservas y revertirlas | PostgreSQL | SQL Server |
|---|---|---|
| Cargar, cambiar y `SaveChangesAsync` | 10,1 s | 11,1 s |
| `ExecuteUpdateAsync` | 3,3 s | 4,8 s |

Lo que tienes que saber antes de usarlo:

- No pasa por `SaveChanges`, así que el interceptor de auditoría no se
  entera. Por eso el ejemplo llena `UsuarioEdita` y `FechaEdita` a mano. El
  historial de cambios campo por campo tampoco se guarda.
- No pasa por los métodos de la entidad, así que no valida reglas. Úsalo solo
  cuando la regla cabe entera en el WHERE.
- Se ejecuta en el momento, no espera a `SaveChangesAsync`. Si tiene que ir
  junto con otros cambios, abre una transacción con
  `db.Database.BeginTransactionAsync()`. Para eso `IAppDbContext` tendría que
  exponer `Database`; agrégalo cuando lo necesites.
- El filtro global sí se aplica: en la prueba, el UPDATE tocó solo las filas
  de la cuenta del contexto.
- `ExecuteDeleteAsync` funciona igual para borrar.

Para cargar millones de filas desde un archivo (una migración de datos
antigua, por ejemplo), `AddRange` tampoco sirve. Lo rápido es la carga masiva
de cada motor (`SqlBulkCopy` en SQL Server, `COPY` con
`BeginBinaryImport` de Npgsql), en `Infrastructure/Importacion`. Llegará con
el módulo de importación.

### Paso 7. CTE y consultas complejas

Una CTE (Common Table Expression) es una consulta con nombre que se escribe
antes del `SELECT` principal con `WITH`:

```sql
WITH reservas_mes AS (
    SELECT id, fecha_ingreso, fecha_salida FROM reserva WHERE ...)
SELECT ... FROM reservas_mes ...
```

Antes de escribir una, tres cosas que te ahorran trabajo.

#### 1. Una CTE no es más rápida por ser CTE

Los dos motores la tratan como una subconsulta y la mezclan con el resto
(PostgreSQL desde la versión 12). Sirve para ordenar y leer mejor un SQL
largo, no para acelerarlo.

Lo probé con un reporte de ocupación por día del mes (cuántas habitaciones
ocupadas tuvo el hotel cada día), escrito de tres formas:

| Ocupación por día de marzo, un hotel | PostgreSQL | SQL Server |
|---|---|---|
| CTE recursiva que genera los días y cruza con las reservas | 9 ms | 279 ms |
| CTE con `generate_series` o `GENERATE_SERIES`, sin recursión | 10 ms | 62 ms |
| LINQ trae las 2761 estadías del mes y cuenta en C# | 6 ms | 10 ms |

Las tres dieron el mismo resultado. En SQL Server la CTE recursiva fue la más
lenta: el motor no sabe cuántas filas va a generar la recursión, estima mal y
elige un mal plan. Una versión anterior de la prueba tardaba 260 ms también en
PostgreSQL porque el JOIN no tenía el filtro de fechas por abajo; con el filtro
dentro de la CTE `reservas_mes`, bajó a 9 ms. Lo que acelera es el filtro bien
puesto, no la CTE.

#### 2. LINQ ya genera funciones de ventana

"La última reserva de cada huésped" parece pedir una CTE con `ROW_NUMBER()`.
EF Core 11 la arma solo desde LINQ:

```csharp
db.Reservas.AsNoTracking()
    .Where(r => r.IdHotel == idHotel)
    .GroupBy(r => r.IdHuesped)
    .Select(g => g.OrderByDescending(r => r.FechaIngreso)
        .Select(r => new { r.IdHuesped, r.FechaIngreso, r.Total })
        .First())
```

El SQL que generó, en los dos motores, incluye
`ROW_NUMBER() OVER(PARTITION BY r0.id_huesped ORDER BY r0.fecha_ingreso DESC)`
con el filtro global aplicado. Antes de escribir SQL a mano, mira qué genera
LINQ con `ToQueryString()`.

#### 3. Si el resultado es chico, calcula en C#

El reporte de ocupación ganó con LINQ porque el mes de un hotel son unos
pocos miles de filas. Es portable, usa el filtro global y se prueba sin base.

#### Hoteles.Application/Reservas/OcupacionPorDia.cs

```csharp
using Hoteles.Application.Comun;
using Hoteles.Domain.Reservas;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Reservas;

public sealed record OcupacionDia(DateOnly Dia, int Ocupadas);

public sealed class OcupacionPorDia(IAppDbContext db)
{
    public async Task<IReadOnlyList<OcupacionDia>> Ejecutar(int idHotel, DateOnly desde, DateOnly hasta, CancellationToken ct)
    {
        var estadias = await db.Reservas.AsNoTracking()
            .Where(r => r.IdHotel == idHotel && r.Estado != EstadoReserva.Anulada
                     && r.FechaIngreso <= hasta && r.FechaSalida > desde)
            .Select(r => new { r.FechaIngreso, r.FechaSalida })
            .ToListAsync(ct);

        return Enumerable.Range(0, hasta.DayNumber - desde.DayNumber + 1)
            .Select(desde.AddDays)
            .Select(dia => new OcupacionDia(dia, estadias.Count(e => e.FechaIngreso <= dia && e.FechaSalida > dia)))
            .ToList();
    }
}
```

Valida en el controlador que el rango no pase de unos meses. Si alguien pide
diez años, la lista en memoria crece.

#### Cuándo sí escribir SQL con CTE

- Recursión sobre una jerarquía: categorías de productos con subcategorías,
  menú con submenús.
- Reportes de varios pasos sobre millones de filas que no caben en memoria:
  ranking de huéspedes del año, ventas acumuladas por mes.
- Cuando el plan de LINQ sale mal y medirlo con el paso 1 lo confirma.

En esos casos se sigue usando EF Core, con `Database.SqlQuery<T>`. No hace
falta Dapper. El SQL cambia por motor, así que va en Infrastructure, detrás de
una interfaz de Application, como cualquier otro detalle de la base:

```
Hoteles.Application/Reservas/IReporteOcupacion.cs        la interfaz
Hoteles.Infrastructure/Reportes/PostgreSql/ReporteOcupacion.cs
Hoteles.Infrastructure/Reportes/SqlServer/ReporteOcupacion.cs
```

`DependencyInjection` registra la del motor elegido en el mismo `switch` de la
fase 6.

Así queda la versión de PostgreSQL de la prueba:

```csharp
public sealed class ReporteOcupacion(AppDbContext db, IUsuarioActual usuario) : IReporteOcupacion
{
    public async Task<IReadOnlyList<OcupacionDia>> PorDia(int idHotel, DateOnly desde, DateOnly hasta, CancellationToken ct)
        => await db.Database.SqlQuery<OcupacionDia>($"""
            WITH RECURSIVE dias AS (
                SELECT CAST({desde} AS date) AS dia
                UNION ALL
                SELECT dia + 1 FROM dias WHERE dia < {hasta}),
            reservas_mes AS (
                SELECT id, fecha_ingreso, fecha_salida FROM reserva
                WHERE id_cuenta = {usuario.IdCuenta} AND id_hotel = {idHotel} AND estado <> 9
                  AND fecha_ingreso <= {hasta} AND fecha_salida > {desde})
            SELECT d.dia, COUNT(r.id)::int AS ocupadas
            FROM dias d
            LEFT JOIN reservas_mes r ON r.fecha_ingreso <= d.dia AND r.fecha_salida > d.dia
            GROUP BY d.dia
            ORDER BY d.dia
            """).ToListAsync(ct);
}
```

La de SQL Server cambia la sintaxis: `WITH` sin `RECURSIVE`,
`DATEADD(day, 1, dia)`, `COUNT(r.id)` sin `::int` y `OPTION (MAXRECURSION
400)` al final, porque el límite por defecto es 100 niveles.

Reglas para el SQL propio, todas salen de errores de la prueba:

| Regla | Por qué |
|---|---|
| `$"""..."""` con valores entre llaves | `SqlQuery` recibe un `FormattableString` y convierte cada `{valor}` en parámetro. No hay inyección SQL. Nunca armes el texto con `+` ni uses `SqlQueryRaw` con valores del usuario |
| `id_cuenta = {usuario.IdCuenta}` escrito a mano | El filtro global no se aplica al SQL propio. Si lo olvidas, el reporte muestra datos de otros clientes |
| Alias en snake_case sin comillas (`d.dia`, `AS ocupadas`) | Con `UseSnakeCaseNamingConvention`, EF Core busca la propiedad `Ocupadas` en la columna `ocupadas` |
| No agregar `.Where` ni `.OrderBy` de LINQ encima | EF Core envuelve el SQL en una subconsulta. PostgreSQL lo acepta, pero SQL Server no permite `WITH` dentro de una subconsulta y lanza "'FromSql' or 'SqlQuery' was called with non-composable SQL". Todo el filtro y el orden van dentro del SQL |
| Medir contra la versión LINQ | Como en la tabla de arriba, a veces gana la más simple |

Si el mismo SQL largo se usa en varias pantallas, otra opción es guardarlo
como vista (`CREATE VIEW`, en una migración de cada motor con
`migrationBuilder.Sql(...)`) y mapearla con `ToView("vista_x")` y
`HasNoKey()`. Una vista sí se puede filtrar con LINQ en los dos motores.

### Dos creencias: los procedimientos almacenados y NOLOCK

En zenda, `GetAllAsync` de `AfpRepository` llama al procedimiento
`SP_AFP_LISTA` con `WITH (NOLOCK)` en sus 7 tablas, pensando que así es más
rápido. Lo medí en SQL Server Express con la misma forma de consulta (AFP con
JOIN a banco dos veces y a usuario):

| Forma de leer | 10 filas | 100 000 filas |
|---|---|---|
| SP con lectura manual (como zenda) | 0,32 ms | 250 ms |
| SP con NOLOCK | 0,29 ms | 256 ms |
| SQL de texto con Dapper | 0,23 ms | 255 ms |
| EF Core con `AsNoTracking` y `Select` | 0,67 ms | 288 ms |
| EF Core con consulta compilada | 0,40 ms | 233 ms |
| EF Core con seguimiento de cambios | 0,62 ms | 719 ms |

El SP no es más rápido. SQL Server guarda en caché el plan de un SP y el de
una consulta parametrizada de la misma forma, y EF Core siempre manda
parámetros. Esa creencia viene de versiones antiguas de SQL Server. Con 10
filas EF Core tarda unos 0,3 ms más, y eso no se nota en una petición HTTP
que tarda de 5 a 50 ms. Lo que sí pesa es el seguimiento de cambios.

Un SP sí aporta cuando un proceso hace muchos pasos dentro de la base (un
cierre de mes) y te ahorras idas y vueltas. Para un `SELECT` de lista, solo
deja la lógica repartida entre C# y la base, más difícil de probar y atada a
un motor.

`NOLOCK` hace que la consulta no espere los bloqueos de quien está
escribiendo. Es lo mismo que `READ UNCOMMITTED`. Prueba: una transacción
cambia la AFP 1 a "CAMBIO SIN CONFIRMAR" y no confirma todavía; otra conexión
la lee.

| Lectura | Tiempo | Qué devolvió |
|---|---|---|
| `SELECT` normal | 3028 ms | Esperó hasta el tiempo límite |
| `SELECT WITH (NOLOCK)` | 2 ms | "CAMBIO SIN CONFIRMAR" |
| Después del `ROLLBACK` | 0 ms | "AFP 1": el dato que leyó NOLOCK nunca existió |
| `SELECT` normal con `READ_COMMITTED_SNAPSHOT ON` | 7 ms | "AFP 1": no espera y lee el último dato confirmado |

- Sin escrituras al mismo tiempo, NOLOCK no acelera nada: 0,29 contra
  0,32 ms es ruido.
- Con escrituras, lee datos sin confirmar (lectura sucia), puede saltarse
  filas o leerlas dos veces si se mueven páginas, y puede fallar con el error
  601.
- La alternativa es activar una vez en la base
  `ALTER DATABASE Hoteles SET READ_COMMITTED_SNAPSHOT ON;`. No cambia ninguna
  consulta ni EF Core. Azure SQL ya viene así.
- En PostgreSQL no hace falta: funciona así desde siempre (MVCC). Aunque
  pidas `READ UNCOMMITTED`, se comporta como `READ COMMITTED`.

### Paso 8. Cuando todo esto no alcance

En orden, de lo más simple a lo más costoso:

| Medida | Cuándo |
|---|---|
| Tablas de resumen (`hotel_resumen_dia`), actualizadas en la misma transacción | KPI y tableros que suman millones de filas en cada consulta. Ya está en el diseño del sistema |
| `READ_COMMITTED_SNAPSHOT` en SQL Server | Si las lecturas esperan a las escrituras. Nunca `NOLOCK`. PostgreSQL ya funciona así |
| Consultas compiladas (`EF.CompileAsyncQuery`) | Solo en una consulta muy usada cuando el interceptor muestra que el tiempo se va en EF Core y no en la base. En la prueba ganó unos 0,3 ms por consulta |
| Particionar `reserva` por año | Decenas de millones de filas y consultas que siempre filtran por fecha |
| Réplica de solo lectura para reportes | Cuando los reportes pesados frenan la operación del día |

Un descarte: `AddDbContextPool` reutiliza los `DbContext` entre peticiones,
pero el interceptor de auditoría usa datos de cada petición (el usuario). No
combina con el pool y la ganancia es chica. No se usa.

Listo cuando: el listado de reservas usa cursor y el índice
`ix_reserva_listado`, el interceptor registra las consultas lentas y sabes
leer un plan de ejecución.

<details><summary>Preguntas de entrevista</summary>

1. ¿Por qué `OFFSET` se vuelve lento en páginas altas?
   Porque el motor lee y descarta todas las filas anteriores. La página 4500
   lee 90 000 filas para devolver 20. Con cursor salta directo por el
   índice: 0,6 ms contra 58 ms en la prueba.
2. ¿Qué limitaciones tiene la paginación por cursor?
   No permite saltar a una página exacta ni trae el total. Además, el orden
   tiene que ser único: por eso se desempata con el id.
3. ¿En qué orden van las columnas de un índice compuesto?
   Primero las que se comparan por igualdad, luego la del rango o el orden.
   Si hay un filtro global por cuenta, `id_cuenta` va dentro del índice.
4. ¿Qué es un índice cubriente?
   Uno que tiene todas las columnas que pide la consulta (con `INCLUDE`), así
   el motor responde sin leer la tabla.
5. ¿Qué es una consulta sargable?
   Una cuyo filtro puede usar el índice porque la columna queda sola en la
   comparación. `YEAR(fecha) = 2025` no lo es; `fecha >= '2025-01-01' AND
   fecha < '2026-01-01'` sí.
6. ¿Una CTE es más rápida que una subconsulta?
   No. Los dos motores la tratan como subconsulta. Sirve para leer mejor y
   para la recursión. Una CTE recursiva puede ser lenta porque el motor
   estima mal cuántas filas genera.
7. ¿Cuándo usas `ExecuteUpdateAsync` y qué cuidado tienes?
   Para cambiar muchas filas con una regla que cabe en un WHERE. No pasa por
   `SaveChanges`: no dispara el interceptor de auditoría ni valida en la
   entidad, y se ejecuta en el momento.
8. ¿Cómo encuentras una consulta lenta en producción?
   Con un interceptor que registra las que pasan un límite, `TagWith` para
   saber de qué caso de uso salen, y Query Store o `pg_stat_statements` en
   la base. Después leo el plan con `EXPLAIN ANALYZE` o el plan real de
   SSMS.
9. ¿Cómo ejecutas SQL propio sin perder la seguridad de EF Core?
   Con `Database.SqlQuery<T>` y un string interpolado: cada valor viaja como
   parámetro. El filtro por cuenta hay que escribirlo, porque los filtros
   globales no se aplican al SQL propio.
10. ¿Un procedimiento almacenado es más rápido que EF Core?
    No para un `SELECT`: SQL Server guarda el plan de los dos igual y EF Core
    manda consultas parametrizadas. Medido, quedan en el mismo rango. El SP
    conviene en procesos de muchos pasos dentro de la base.
11. ¿Para qué sirve `WITH (NOLOCK)`?
    Para que la lectura no espere los bloqueos de quien escribe. El costo es
    leer datos sin confirmar, que pueden deshacerse, y saltarse o repetir
    filas. No acelera nada si nadie escribe. Prefiero
    `READ_COMMITTED_SNAPSHOT`: no espera y lee el último dato confirmado.
    NOLOCK solo lo usaría en un monitoreo aproximado, nunca en montos ni
    reportes contables.

</details>

---

## Fase 12. CRUD completo de hoteles

> Qué escribes en esta fase, y nada más:
>
> 1. Los métodos `Editar`, `Desactivar` y `Restablecer` en `Hotel.cs`.
> 2. `Activo` en `HotelDto` (en `CrearHotel.cs`).
> 3. Tres casos de uso nuevos en `Hoteles.Application/Empresas`:
>    `ListarHoteles.cs`, `EditarHotel.cs` y `CambiarEstadoHotel.cs`.
> 4. `HotelesController` completo y tres líneas en `Program.cs`.
>
> No hay migración: no cambia ninguna tabla. Listo cuando: listar con filtros
> y páginas, ver, crear, editar, eliminar y restablecer responden lo de la
> tabla del paso 8, y al editar queda una fila en `auditoria_cambio`.

Este CRUD es la plantilla de los módulos que vienen (habitaciones,
huéspedes, productos): mismas rutas, mismos códigos, mismo reparto entre
controller y casos de uso.

| Método y ruta | Acción | Quién la hace | Responde |
|---|---|---|---|
| `GET /api/hoteles?idEmpresa=&nombre=&activo=&pagina=&tamano=` | Listar con filtros y páginas | `ListarHoteles` | 200 con `{ items, total }` |
| `GET /api/hoteles/{id}` | Ver uno | El controller, directo | 200 o 404 |
| `POST /api/hoteles` | Crear | `CrearHotel` (fase 8) | 201, 404 o 409 |
| `PUT /api/hoteles/{id}` | Editar nombre y dirección | `EditarHotel` | 200, 404 o 409 |
| `DELETE /api/hoteles/{id}` | Eliminar (lógico: `activo = false`) | `CambiarEstadoHotel` | 204 o 404 |
| `POST /api/hoteles/{id}/restablecer` | Volver a activar | `CambiarEstadoHotel` | 204 o 404 |

Los nombres de las acciones son los permisos que pide `reglas.md` para cada
rol: ver, crear, editar, eliminar y restablecer. En la parte de Seguridad,
cada acción recibe su `[Authorize(Policy = "hoteles.editar")]`.

### Antes de empezar: el filtro por cuenta (hacer)

Abre `Hotel.cs` y `Empresa.cs`. La primera línea de la clase debe ser:

```csharp
public class Hotel : EntidadAuditable, IPerteneceACuenta
public class Empresa : EntidadAuditable, IPerteneceACuenta
```

Sin `IPerteneceACuenta`, el bucle de `AppDbContext` (fase 10) no encuentra
ninguna entidad que filtrar, todo compila y la API funciona, pero cualquier
token ve y edita los hoteles de todas las cuentas. Es BOLA (API1 de OWASP), y
no lo nota nadie hasta que otra cuenta tiene datos. La prueba del paso 8 con
un token de la cuenta 2 lo detecta.

### Paso 1. Los métodos del hotel (escribir)

En `Hoteles.Domain/Empresas/Hotel.cs`, después del constructor:

```csharp
    public void Editar(string nombre, string direccion)
    {
        Nombre = Texto.Obligatorio(nombre);
        Direccion = Texto.Obligatorio(direccion);
    }

    public void Desactivar() => Activo = false;

    public void Restablecer() => Activo = true;
```

- Las propiedades tienen `private set`: nadie de afuera escribe
  `hotel.Nombre = ""`. Solo se cambian por estos métodos, que limpian y
  validan igual que el constructor. Es el "dominio rico" del Mapa.
- `Editar` no cambia la empresa. Un hotel que pasa a otro RUC cambia sus
  series y sus comprobantes; eso será un caso de uso aparte, si algún día
  hace falta.
- Eliminar es lógico: el hotel tendrá habitaciones, reservas y ventas que
  deben seguir mostrando su nombre. Borrar la fila rompería ese historial.

### Paso 2. Activo en HotelDto (escribir)

En `CrearHotel.cs`, `HotelDto` gana `Activo`, y el `return` de `Ejecutar` lo
llena:

```csharp
public sealed record HotelDto(int Id, int IdEmpresa, string Nombre, string Direccion, bool Activo);
```

```csharp
        return Resultado.Ok(new HotelDto(hotel.Id, hotel.IdEmpresa, hotel.Nombre, hotel.Direccion, hotel.Activo));
```

Un solo DTO para crear, ver y editar. Si mañana agregas un campo al hotel, lo
agregas en un solo lugar y sale igual en las tres respuestas.

### Paso 3. Listar con filtros y páginas (escribir)

#### Hoteles.Application/Empresas/ListarHoteles.cs

```csharp
using System.ComponentModel.DataAnnotations;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Empresas;

public sealed record ListarHotelesFiltro(
    int? IdEmpresa = null,
    string? Nombre = null,
    bool? Activo = null,
    [Range(1, int.MaxValue)] int Pagina = 1,
    [Range(1, 100)] int Tamano = 20);

public sealed record HotelFila(int Id, int IdEmpresa, string RazonSocial, string Nombre, string Direccion, bool Activo);

public sealed class ListarHoteles(IAppDbContext db)
{
    public async Task<Pagina<HotelFila>> Ejecutar(ListarHotelesFiltro filtro, CancellationToken ct)
    {
        var hoteles = db.Hoteles.AsNoTracking();
        if (filtro.IdEmpresa is int idEmpresa)
            hoteles = hoteles.Where(h => h.IdEmpresa == idEmpresa);
        var nombre = Texto.Linea(filtro.Nombre);
        if (nombre.Length > 0)
            hoteles = hoteles.Where(h => h.Nombre.Contains(nombre));
        if (filtro.Activo is bool activo)
            hoteles = hoteles.Where(h => h.Activo == activo);

        var total = await hoteles.CountAsync(ct);
        var items = await hoteles
            .OrderBy(h => h.Nombre).ThenBy(h => h.Id)
            .Skip((filtro.Pagina - 1) * filtro.Tamano)
            .Take(filtro.Tamano)
            .Join(db.Empresas, h => h.IdEmpresa, e => e.Id,
                (h, e) => new HotelFila(h.Id, h.IdEmpresa, e.RazonSocial, h.Nombre, h.Direccion, h.Activo))
            .ToListAsync(ct);
        return new Pagina<HotelFila>(items, total);
    }
}
```

- Cada `Where` se agrega solo si el filtro vino. Todo sigue siendo una
  consulta (`IQueryable`) hasta `ToListAsync`: EF Core arma un único SQL con
  los filtros que haya.
- `Contains` con la collation `sin_mayusculas` (fase 10) busca sin importar
  mayúsculas: `nombre=CENTRO` encuentra "Hotel Centro".
- Los valores por defecto del `record` (`Pagina = 1`, `Tamano = 20`) se usan
  cuando la URL no los trae. `[Range(1, 100)]` impide pedir un millón de
  filas de golpe: `tamano=500` da 400.
- `ThenBy(h => h.Id)`: dos hoteles con el mismo nombre en distintas cuentas
  no se ven, pero el orden debe ser estable igual. Sin un desempate único, un
  registro puede salir en dos páginas o en ninguna.
- `CountAsync` cuenta antes de paginar: el frontend necesita el total para
  dibujar "página 2 de 5".
- El orden y la paginación van antes del `Join` y de crear `HotelFila`. EF
  Core 11 no traduce un `OrderBy` sobre un `record` armado en la proyección
  (da 500). Primero se ordena por columnas, después se arma el resultado.
- `Join` con `Empresas` trae la razón social. El filtro por cuenta se aplica
  a las dos tablas solo.
- `Skip`/`Take` está bien para cientos de hoteles. Para tablas de millones
  (reservas), la fase 11 usa cursor en vez de páginas numeradas.

### Paso 4. Editar (escribir)

#### Hoteles.Application/Empresas/EditarHotel.cs

```csharp
using System.ComponentModel.DataAnnotations;
using Hoteles.Application.Comun;
using Hoteles.Domain.Comun;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Empresas;

public sealed record EditarHotelPedido(
    [Required, StringLength(150)] string Nombre,
    [Required, StringLength(250)] string Direccion);

public sealed class EditarHotel(IAppDbContext db)
{
    public async Task<Resultado<HotelDto>> Ejecutar(int id, EditarHotelPedido pedido, CancellationToken ct)
    {
        var hotel = await db.Hoteles.FirstOrDefaultAsync(h => h.Id == id, ct);
        if (hotel is null)
            return Resultado.NoEncontrado<HotelDto>("El hotel no existe.");

        var nombre = Texto.Linea(pedido.Nombre);
        if (await db.Hoteles.AnyAsync(h => h.Id != id && h.Nombre == nombre, ct))
            return Resultado.Conflicto<HotelDto>($"Ya existe un hotel llamado {nombre}.", "hotel_duplicado");

        hotel.Editar(nombre, pedido.Direccion);
        await db.SaveChangesAsync(ct);
        return Resultado.Ok(new HotelDto(hotel.Id, hotel.IdEmpresa, hotel.Nombre, hotel.Direccion, hotel.Activo));
    }
}
```

- `FirstOrDefaultAsync` sin `IdCuenta`: el filtro global ya lo agrega. Un
  hotel de otra cuenta no aparece y responde 404, no 403. Responder 403
  confirmaría que ese id existe.
- `h.Id != id`: al renombrar "Hotel Cusco" a "HOTEL CUSCO" no debe chocar
  consigo mismo.
- La revisión de duplicado da un mensaje claro. Si dos personas guardan el
  mismo nombre a la vez, las dos pasan la revisión, y el índice único de la
  base rechaza a la segunda: `ManejadorBaseDatos` (fase 10) responde 409
  igual.
- `SaveChangesAsync` dispara el `AuditoriaInterceptor`: llena
  `usuario_edita` y `fecha_edita`, y guarda en `auditoria_cambio` solo las
  columnas que cambiaron, con su valor antes y después. Si el nombre llega
  igual, EF Core no marca nada como modificado y no queda historial.
- No hay control de concurrencia. Si dos personas editan el mismo hotel, gana
  la última. Para hoteles basta; en reservas y stock se usará la columna
  `version`.

### Paso 5. Eliminar y restablecer (escribir)

#### Hoteles.Application/Empresas/CambiarEstadoHotel.cs

```csharp
using Hoteles.Application.Comun;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Hoteles.Application.Empresas;

public sealed partial class CambiarEstadoHotel(IAppDbContext db, IUsuarioActual usuario, ILogger<CambiarEstadoHotel> logger)
{
    public async Task<bool> Ejecutar(int id, bool activo, CancellationToken ct)
    {
        var hotel = await db.Hoteles.FirstOrDefaultAsync(h => h.Id == id, ct);
        if (hotel is null)
            return false;

        if (activo)
            hotel.Restablecer();
        else
            hotel.Desactivar();
        await db.SaveChangesAsync(ct);
        LogEstado(logger, id, activo, usuario.Id);
        return true;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Hotel {IdHotel} con activo = {Activo} por el usuario {IdUsuario}")]
    private static partial void LogEstado(ILogger logger, int idHotel, bool activo, int idUsuario);
}
```

- Un solo caso de uso para las dos acciones, porque solo cambia el valor de
  `Activo`. El controller decide cuál pide.
- Devuelve `bool` y no `Resultado<T>`: el único fallo posible es "no existe".
  Cuando haya reglas (no desactivar un hotel con huéspedes alojados), pasará
  a `Resultado` con un 409.
- Repetir `DELETE` responde 204 otra vez: el hotel ya está inactivo, y eso
  es lo que se pidió. DELETE es idempotente.
- El log es el ejemplo de la fase 9 (paso 4), ahora completo. Junto con la
  fila de `auditoria_cambio` quedan dos rastros: el log para buscar rápido y
  la tabla para el historial que pide un auditor.

### Paso 6. El controller completo (escribir)

#### Hoteles.Api/Controllers/HotelesController.cs

Reemplaza el archivo completo:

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
    public async Task<IActionResult> Listar([FromQuery] ListarHotelesFiltro filtro, ListarHoteles listar, CancellationToken ct) =>
        Ok(await listar.Ejecutar(filtro, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        var hotel = await db.Hoteles.AsNoTracking()
            .Where(h => h.Id == id)
            .Select(h => new HotelDto(h.Id, h.IdEmpresa, h.Nombre, h.Direccion, h.Activo))
            .FirstOrDefaultAsync(ct);
        return hotel is null ? NotFound() : Ok(hotel);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(CrearHotelPedido pedido, CrearHotel crear, CancellationToken ct)
    {
        var resultado = await crear.Ejecutar(pedido, ct);
        return resultado.Exito
            ? Created($"/api/hoteles/{resultado.Valor!.Id}", resultado.Valor)
            : Error(resultado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Editar(int id, EditarHotelPedido pedido, EditarHotel editar, CancellationToken ct)
    {
        var resultado = await editar.Ejecutar(id, pedido, ct);
        return resultado.Exito ? Ok(resultado.Valor) : Error(resultado);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CambiarEstadoHotel cambiar, CancellationToken ct) =>
        await cambiar.Ejecutar(id, activo: false, ct) ? NoContent() : NotFound();

    [HttpPost("{id:int}/restablecer")]
    public async Task<IActionResult> Restablecer(int id, CambiarEstadoHotel cambiar, CancellationToken ct) =>
        await cambiar.Ejecutar(id, activo: true, ct) ? NoContent() : NotFound();

    private ObjectResult Error<T>(Resultado<T> resultado) =>
        Problem(title: resultado.Error, statusCode: resultado.Estado,
            extensions: new Dictionary<string, object?> { ["codigo"] = resultado.Codigo });
}
```

- `[FromQuery]` en el filtro: con `[ApiController]`, un parámetro de tipo
  complejo se espera en el body, y un GET no tiene body.
- `{id:int}` en la ruta: `/api/hoteles/abc` responde 404 sin entrar a la
  acción.
- `Obtener` lee directo del contexto, como el `Listar` de la fase 8: no hay
  reglas que proteger. `Listar` ahora tiene filtros, por eso pasó a
  Application.
- `Error` junta el `Problem(...)` que se repetía en `Crear` y `Editar`.
- El controller sigue sin lógica: recibe, llama y traduce el resultado a un
  código HTTP.

### Paso 7. Registrar los casos de uso (escribir)

En `Program.cs`, debajo de `AddScoped<CrearHotel>()`:

```csharp
    builder.Services.AddScoped<ListarHoteles>();                 // fase 12
    builder.Services.AddScoped<EditarHotel>();                   // fase 12
    builder.Services.AddScoped<CambiarEstadoHotel>();            // fase 12
```

Una línea por caso de uso. Con veinte módulos serán muchas líneas; cuando
moleste, se registran todos los de Application con un solo método que los
busca por reflexión. Hoy son cuatro y se leen de un vistazo.

### Paso 8. Probarlo (hacer)

Crea un token de otra cuenta para probar que no ve lo ajeno:

```powershell
dotnet user-jwts create --name 9 --claim cta=2 --claim rol=1
```

Y una cuenta 2 con un hotel, en pgAdmin:

```sql
INSERT INTO cuenta (nombre, activo, usuario_crea, fecha_crea) VALUES ('Otra cuenta', true, 1, now());
INSERT INTO empresa (id_cuenta, ruc, razon_social, activo, usuario_crea, fecha_crea)
VALUES (2, '20100070970', 'Otra SAC', true, 1, now());
INSERT INTO hotel (id_cuenta, id_empresa, nombre, direccion, activo, usuario_crea, fecha_crea)
VALUES (2, 3, 'Hotel Ajeno', 'x', true, 1, now());
```

Los ids salen de la demo: cuenta 2, empresa 3 y hotel 4. Si los tuyos son
otros, ajústalos.

Probado con .NET 11, EF Core 11, PostgreSQL 18 y un token de la cuenta 1
(`sub` = 7):

| Petición | Respuesta |
|---|---|
| `GET /api/hoteles` | 200, los 3 hoteles de la cuenta 1 con su razón social, ordenados por nombre, `"total":3` |
| `GET /api/hoteles?nombre=CENTRO` | 200, solo "Hotel Centro" |
| `GET /api/hoteles?tamano=2&pagina=2` | 200, un hotel, `"total":3` |
| `GET /api/hoteles?idEmpresa=2&activo=true` | 200, solo "Hotel Cusco" |
| `GET /api/hoteles?tamano=500` | 400, `Tamano` debe estar entre 1 y 100 |
| `GET /api/hoteles/1` | 200 |
| `GET /api/hoteles/4` (de la cuenta 2) | 404 |
| `PUT`, `DELETE` o `POST .../restablecer` sobre el hotel 4 | 404 |
| `PUT /api/hoteles/1` con `{"nombre":"Hotel Centro Lima","direccion":"Av. Abancay 123, Lima"}` | 200. En `auditoria_cambio`: `editar`, clave 1, `id_usuario` 7, `{"Nombre":{"antes":"Hotel Centro","despues":"Hotel Centro Lima"}}` |
| `PUT /api/hoteles/2` con el nombre `hotel cusco` | 409, `hotel_duplicado` |
| `PUT /api/hoteles/3` con `HOTEL CUSCO` (su propio nombre en mayúsculas) | 200 |
| `DELETE /api/hoteles/2` | 204. Historial: `{"Activo":{"antes":true,"despues":false}}`. En el log: `Hotel 2 con activo = False por el usuario 7` |
| `DELETE /api/hoteles/2` otra vez | 204 |
| `GET /api/hoteles?activo=false` | 200, solo "Hotel Miraflores" |
| `POST /api/hoteles/2/restablecer` | 204 |
| `POST /api/hoteles` con `idEmpresa` 3 (de la cuenta 2) | 404, "La empresa no existe." |
| Con el token de la cuenta 2: `GET /api/hoteles` | 200, solo "Hotel Ajeno" |

En `Hoteles.Api.http`, debajo de lo que ya tienes:

```http
GET {{Hoteles.Api_HostAddress}}/api/hoteles?nombre=centro&tamano=10
Authorization: Bearer {{token}}

###

PUT {{Hoteles.Api_HostAddress}}/api/hoteles/1
Authorization: Bearer {{token}}
Content-Type: application/json

{"nombre":"Hotel Centro Lima","direccion":"Av. Abancay 123, Lima"}

###

DELETE {{Hoteles.Api_HostAddress}}/api/hoteles/2
Authorization: Bearer {{token}}

###

POST {{Hoteles.Api_HostAddress}}/api/hoteles/2/restablecer
Authorization: Bearer {{token}}
```

<details><summary>Preguntas de entrevista</summary>

1. ¿Por qué un borrado lógico y no un `DELETE` de la fila?
   Porque el hotel tiene historial (reservas, ventas, auditoría) que debe
   seguir mostrando su nombre. Con borrado físico, o la FK lo impide o se
   pierde ese historial. El costo: cada consulta debe decidir si muestra los
   inactivos, y un nombre "eliminado" sigue ocupado en el índice único.
2. ¿Por qué 404 y no 403 cuando el hotel es de otra cuenta?
   Un 403 confirma que el id existe y es de alguien más. Con 404, para el
   que pregunta, ese hotel no existe. Es la defensa contra BOLA (API1 de
   OWASP).
3. ¿PUT o PATCH para editar?
   PUT reemplaza los campos editables completos y es idempotente: repetirlo
   deja lo mismo. PATCH cambia solo lo que llega y sirve cuando el
   formulario es parcial. Aquí el formulario manda nombre y dirección
   juntos, así que PUT.
4. ¿Por qué `OrderBy` con un desempate por `Id`?
   Sin un orden único, la base puede devolver las filas empatadas en distinto
   orden en cada consulta, y al paginar una fila sale dos veces o ninguna.
5. ¿Paginación por número de página o por cursor?
   Por página (`Skip`/`Take`) es simple y permite saltar a la página 7, pero
   la base recorre todas las filas que salta. Por cursor ("después del id
   X") va directo con el índice, pero solo avanza. Página para tablas
   chicas como hoteles; cursor para reservas o movimientos (fase 11).
6. Si dos usuarios renombran dos hoteles al mismo nombre a la vez, ¿qué pasa?
   Los dos pasan el `AnyAsync`. El índice único rechaza al segundo en el
   `SaveChanges` y `ManejadorBaseDatos` responde 409. La revisión en código
   es para el mensaje; la garantía la da la base.
7. ¿Qué pasa si te olvidas de que una entidad implemente `IPerteneceACuenta`?
   Compila y funciona, pero sin filtro: cualquier cuenta ve sus filas. Por
   eso la prueba con un token de otra cuenta es obligatoria en cada módulo,
   y conviene una prueba automática que recorra las entidades del modelo y
   falle si alguna con `IdCuenta` no tiene filtro.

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
| Seguridad | Usuarios, roles y permisos por módulo, login con BCrypt, JWT y refresh token en cookies `__Host-`, rate limiting, `IUsuarioActual`, superadministrador con `amb = sistema` y su panel de solo lectura en `/api/sistema`. |
| Catálogos | `docs/GUIA_CATALOGOS.md`. |
| Tiempo real | SignalR por hotel y por rol. |
| Pruebas | `docs/GUIA_PRUEBAS.md`. |
| Despliegue | `docs/GUIA_DESPLIEGUE.md` (Windows Server con IIS y Linux con Docker). |
| Correos | Plantillas HTML que edita el admin y envío por bandeja de salida (diseño abajo). |
| Comprobantes | Series compartidas entre hoteles de un mismo RUC (diseño abajo). |
| Hora peruana | Pendiente (09/12/2026). Como `DateTimePeru.cs` de zenda (`CRECER.Common/Extensions`: `DateTime.UtcNow.NowPeru()`, usado unas 400 veces), pero mejorado: se sigue guardando en UTC (`timestamptz` y `fecha_crea` del interceptor) y se convierte a Perú solo donde importa el día local: fecha de operación de una reserva o venta, cierre del día, reportes por día y fecha de emisión de comprobantes. Con `TimeProvider` (ya registrado en la fase 10) y la zona `America/Lima` (IANA), no `SA Pacific Standard Time` de zenda, que es un id de Windows y en Docker con imágenes sin ICU o tzdata falla. Por decidir: un `IRelojPeru` en Application o un método de extensión, y si las columnas de solo fecha (`fecha_ingreso`) se guardan como `date` local. |

### Plantillas de correo (diseño)

Un módulo donde el admin escribe plantillas HTML (confirmación de reserva,
recordatorio de salida) y el sistema las llena con los datos de cada caso.
Hay dos fuentes de HTML, con riesgos distintos:

| Fuente | Ejemplo | Riesgo | Defensa |
|---|---|---|---|
| La plantilla, que escribe el admin | `<p>Hola {{ Nombre }}, tu reserva...</p>` | Mete un `<script>`, un `onclick` o un enlace a una página falsa | Sanitizar al guardar, con el paquete `HtmlSanitizer` |
| Los datos que se insertan | El nombre del huésped que llegó de la web | Alguien se registra como `<script>...</script>Ana` | El motor de plantillas escapa cada valor al generar el correo |

El motor recomendado es Fluid (paquete `Fluid.Core`, sintaxis Liquid:
`{{ Nombre }}`, `{% if %}`, `{% for %}`):

```csharp
var parser = new FluidParser();
if (!parser.TryParse(plantillaGuardada, out var plantilla, out var error))
    return Resultado.Conflicto<string>($"La plantilla tiene un error: {error}", "plantilla_invalida");

var contexto = new TemplateContext(new DatosCorreoReserva(huesped.Nombre, reserva.Codigo, entrada));
var html = plantilla.Render(contexto, HtmlEncoder.Default);
```

Probado con Fluid.Core 3.0.1 y .NET 11:

| Prueba | Resultado |
|---|---|
| Nombre `<script>alert(1)</script>Ana` | Sale `&lt;script&gt;...Ana`: el correo muestra el texto, no ejecuta nada |
| La plantilla intenta `{{ Nombre.GetType }}` | Sale vacío: solo ve las propiedades del objeto que le pasas |
| La plantilla pide un dato que no existe | Sale vacío, no falla |

Por qué Fluid y no Razor: Razor compila C#. Si el admin puede editar una
plantilla Razor, puede escribir código que se ejecuta en el servidor
(inyección de plantillas del lado del servidor, SSTI). Liquid se diseñó para
plantillas de usuarios: no ejecuta código. Handlebars.Net también escapa por
defecto, pero permite registrar helpers en C# que la plantilla llama, y cada
helper es código que hay que revisar.

Reglas del módulo:

- Un DTO por tipo de correo (`DatosCorreoReserva`), nunca la entidad. Con el
  `Usuario` completo, una plantilla con `{{ HashContrasena }}` lo imprimiría.
- `TryParse` al guardar la plantilla: el admin ve el error antes de que
  falle un envío.
- El asunto también se arma con la plantilla, en una sola línea
  (`Texto.Linea`).
- Los enlaces los arma el sistema desde la configuración
  (`https://tuhotel.pe/reservas/{codigo}`); la plantilla no recibe URLs
  escritas por usuarios.
- El envío no va dentro de la petición: se guarda en `correo_salida` en la
  misma transacción y lo envía Hangfire. Un SMTP caído no hace fallar la
  reserva, y el correo se reintenta.

Dónde va cada pieza:

| Pieza | Capa | Por qué |
|---|---|---|
| `IPlantillas` y `ICorreo` (interfaces) | `Application/Correos` | El caso de uso pide "arma este correo" y "envíalo" sin saber con qué librería |
| `EnviarConfirmacionReserva` | `Application/Correos` | Decide qué plantilla y qué datos |
| `FluidPlantillas` | `Infrastructure/Correos` | Fluid es un detalle técnico; cambiarlo por otro motor no toca Application |
| `SmtpCorreo` (MailKit) | `Infrastructure/Correos` | Igual: otro proveedor es otra clase que implementa `ICorreo` |

### Varios RUC por cliente y series compartidas (diseño)

La separación entre cliente y RUC ya está aplicada: `cuenta`, `empresa` y
`hotel` se crean en las fases 4 y 5, el filtro global va por `id_cuenta`
(fase 10) y el token lleva el claim `cta`. Lo que sigue pendiente de esta
sección es `usuario_acceso` (parte de Seguridad), y `serie`, `serie_hotel`,
`comprobante` y la columna `hotel.codigo_establecimiento` (módulo de
comprobantes). El script muestra cómo encajan todas juntas.

```text
cuenta 1 ---- n empresa (RUC) 1 ---- n hotel
cuenta 1 ---- n rol, usuario
usuario 1 ---- n usuario_acceso (una empresa entera o un hotel)
empresa 1 ---- n serie 1 ---- n serie_hotel n ---- 1 hotel
serie_hotel 1 ---- n comprobante
```

Las reglas que resuelve:

- Un hotel es de una sola empresa: `hotel.id_empresa` es una columna, no
  una tabla de asignación, así que no puede tener dos.
- Una serie (F001) es del RUC y lleva el único contador. Varios hoteles del
  mismo RUC pueden compartirla (`serie_hotel`): la serie queda consecutiva
  (1, 2, 3, 4) y cada hotel, visto solo, tiene saltos. Lo que no se puede es
  un contador por hotel con la misma serie: saldrían dos F001-1 del mismo
  RUC y SUNAT rechaza el duplicado.
- El admin recibe acceso a una empresa entera (`id_hotel` vacío, incluye los
  hoteles futuros) y un recepcionista a un solo hotel.
- Un cliente que todavía no emite facturas ni boletas usa notas de venta
  (`NV`): misma serie, mismo contador, pero no van a SUNAT. Se explica al
  final de esta sección.

```sql
CREATE TABLE cuenta (
    id     integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre varchar(150) NOT NULL,
    activo boolean NOT NULL DEFAULT true
);
CREATE TABLE empresa (
    id           integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_cuenta    integer NOT NULL REFERENCES cuenta (id),
    ruc          char(11) NOT NULL UNIQUE,
    razon_social varchar(200) NOT NULL,
    activo       boolean NOT NULL DEFAULT true,
    UNIQUE (id, id_cuenta),
    CHECK (ruc ~ '^(10|15|17|20)[0-9]{9}$')
);
CREATE TABLE hotel (
    id                     integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_cuenta              integer NOT NULL,
    id_empresa             integer NOT NULL,
    nombre                 varchar(150) NOT NULL,
    codigo_establecimiento char(4) NOT NULL,   -- anexo SUNAT: 0000 es el domicilio fiscal (con comprobantes)
    activo                 boolean NOT NULL DEFAULT true,
    FOREIGN KEY (id_empresa, id_cuenta) REFERENCES empresa (id, id_cuenta),
    UNIQUE (id_cuenta, nombre),
    UNIQUE (id_empresa, codigo_establecimiento),
    UNIQUE (id, id_empresa),
    CHECK (codigo_establecimiento ~ '^[0-9]{4}$')
);
CREATE TABLE usuario_acceso (
    id         integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_usuario integer NOT NULL,
    id_cuenta  integer NOT NULL,
    id_empresa integer NOT NULL,
    id_hotel   integer,                    -- vacío: todos los hoteles de esa empresa
    FOREIGN KEY (id_usuario, id_cuenta) REFERENCES usuario (id, id_cuenta),
    FOREIGN KEY (id_empresa, id_cuenta) REFERENCES empresa (id, id_cuenta),
    FOREIGN KEY (id_hotel, id_empresa)  REFERENCES hotel (id, id_empresa),
    UNIQUE NULLS NOT DISTINCT (id_usuario, id_empresa, id_hotel)
);
CREATE TABLE serie (
    id               integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_empresa       integer NOT NULL REFERENCES empresa (id),
    tipo_comprobante char(2) NOT NULL,     -- 01 factura, 03 boleta, 07 crédito, 08 débito, NV nota de venta (interna)
    serie            char(4) NOT NULL,
    ultimo_numero    integer NOT NULL DEFAULT 0 CHECK (ultimo_numero >= 0),
    activo           boolean NOT NULL DEFAULT true,
    UNIQUE (id_empresa, tipo_comprobante, serie),
    UNIQUE (id, id_empresa),
    CHECK ((tipo_comprobante = '01' AND serie ~ '^F[A-Z0-9]{3}$')
        OR (tipo_comprobante = '03' AND serie ~ '^B[A-Z0-9]{3}$')
        OR (tipo_comprobante IN ('07', '08') AND serie ~ '^[FB][A-Z0-9]{3}$')
        OR (tipo_comprobante = 'NV' AND serie ~ '^[AC-EG-Z][A-Z0-9]{3}$'))
);
CREATE TABLE serie_hotel (
    id_serie   integer NOT NULL,
    id_hotel   integer NOT NULL,
    id_empresa integer NOT NULL,
    activo     boolean NOT NULL DEFAULT true,
    PRIMARY KEY (id_serie, id_hotel),
    FOREIGN KEY (id_serie, id_empresa) REFERENCES serie (id, id_empresa),
    FOREIGN KEY (id_hotel, id_empresa) REFERENCES hotel (id, id_empresa)
);
CREATE TABLE comprobante (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_serie      integer NOT NULL,
    id_hotel      integer NOT NULL,
    numero        integer NOT NULL CHECK (numero > 0),
    fecha_emision timestamptz NOT NULL,
    total         numeric(12,2) NOT NULL,
    estado        varchar(20) NOT NULL DEFAULT 'emitido',
    FOREIGN KEY (id_serie, id_hotel) REFERENCES serie_hotel (id_serie, id_hotel),
    UNIQUE (id_serie, numero)
);
```

`rol` y `usuario` quedan como en la fase 6 (ya con `id_cuenta`), más
`UNIQUE (id, id_cuenta)` en `usuario` para la FK de `usuario_acceso`. El
número se saca en
la misma transacción que guarda el comprobante:

```sql
UPDATE serie SET ultimo_numero = ultimo_numero + 1 WHERE id = @id_serie RETURNING ultimo_numero;
```

No se usa una `SEQUENCE` porque avanza aunque la venta falle y deja huecos;
el `UPDATE` se deshace con el rollback. Si dos hoteles emiten a la vez, el
segundo espera unos milisegundos a que termine el primero (la fila queda
bloqueada hasta el commit) y recibe el número siguiente.

Probado en PostgreSQL 18:

| Prueba | Resultado |
|---|---|
| hotel1, hotel2 y hotel3 con F001 del mismo RUC | hotel2 sacó el 1, hotel1 el 2, hotel3 el 3 |
| Una venta falla después de sacar el número | El rollback lo devuelve: la siguiente usa el mismo número |
| F001 de facturas otra vez en el mismo RUC | Rechazado (`UNIQUE`); en otro RUC se acepta |
| Boleta con serie F002 | Rechazado (`CHECK`) |
| Asignar a un hotel la serie de otro RUC | Rechazado (FK compuesta) |
| Comprobante de un hotel con una serie que no tiene asignada | Rechazado (FK a `serie_hotel`) |
| Número repetido en la misma serie | Rechazado |
| Hotel de un cliente con el RUC de otro cliente, o mismo código de anexo dos veces | Rechazado |
| Acceso a una empresa de otro cliente, o el mismo acceso dos veces | Rechazado |
| Quitar un hotel de su serie cuando ya emitió | Rechazado: se pone `activo = false` |
| Cambiar de RUC a un hotel con accesos o series asignados | Rechazado: si el hotel se vende, se crea uno nuevo con el RUC nuevo |

En SQL Server no existe `NULLS NOT DISTINCT`: un `UNIQUE` normal ya trata
los vacíos como iguales.

#### Notas de venta: documentos internos que no van a SUNAT

Hay clientes que todavía no quieren emitir facturas ni boletas electrónicas
y solo necesitan un documento interno. Para ellos está el tipo `NV` (nota de
venta). No hace falta otra tabla: una nota de venta también necesita serie,
número correlativo sin repetir y saber de qué hotel salió, y eso ya lo
resuelven `serie`, `serie_hotel` y `comprobante`.

Lo único que cambia:

- **El tipo `NV` en el `CHECK` de `serie`.** El tipo es un código interno:
  le dice al sistema "documento interno, no va a SUNAT" y no se imprime. La
  serie sí se imprime (`RC01-25`) y cada cliente elige la suya: `RC01`,
  `TK01`, `NV01`, la que quiera, sin tocar la base ni el código. La regla
  es 4 caracteres en mayúscula, letras o números, que no empiecen con F ni
  con B (se confundiría con una factura o boleta electrónica) ni con un
  número (se confundiría con una boleta física, que usa series numéricas
  como `0001`):

  ```sql
  OR (tipo_comprobante = 'NV' AND serie ~ '^[AC-EG-Z][A-Z0-9]{3}$')
  ```

  `[AC-EG-Z]` es "cualquier letra menos B y F": A, C a E, G a Z.
- **El envío a SUNAT la ignora.** El job que arma el XML y lo envía filtra
  por tipo, así que la nota de venta se guarda, se imprime y ahí termina:

  ```sql
  WHERE s.tipo_comprobante IN ('01', '03', '07', '08')
  ```

  Es una lista de los tipos que sí van, no una lista de los que no van. Si
  mañana se agrega otro tipo interno, tampoco se envía por error.

Ejemplo con un cliente que emite facturas en un hotel y recibos internos
(serie `RC01`) en los dos:

| serie (id) | tipo | serie | hoteles (`serie_hotel`) | ultimo_numero |
|---|---|---|---|---|
| 7 | 01 | F001 | Miraflores | 3 |
| 8 | NV | RC01 | Miraflores y Centro | 2 |

| comprobante | hotel | ¿va a SUNAT? |
|---|---|---|
| F001-3 | Miraflores | Sí |
| RC01-1 | Centro | No |
| RC01-2 | Miraflores | No |

Otro cliente puede tener también su `RC01`, o usar `TK01`: el `UNIQUE
(id_empresa, tipo_comprobante, serie)` es por RUC.

Un cliente que solo usa notas de venta igual registra su empresa con RUC:
la serie cuelga de `empresa` y el día que pase a facturar, solo se le
agregan las series F y B. Sus notas de venta anteriores siguen ahí con su
numeración.

Probado en PostgreSQL 18:

| Prueba | Resultado |
|---|---|
| Tipo `NV` con series `RC01`, `NV01`, `TK25` | Aceptadas |
| Tipo `NV` con serie `F001` o `B001` | Rechazado (`CHECK`) |
| Tipo `NV` con serie `0001`, `rc01` o `RC1` | Rechazado (`CHECK`) |
| Factura (`01`) o boleta (`03`) con serie `RC01` | Rechazado (`CHECK`) |
| `RC01` dos veces en el mismo RUC | Rechazado (`UNIQUE`); en otro RUC se acepta |
| Sacar número de `RC01` | El mismo `UPDATE ... RETURNING` de las facturas |
| Consulta del envío a SUNAT | Solo devuelve la `F001`, no las series internas |

Una nota de venta **no es un comprobante de pago**. Si el hotel cobra una
noche, un consumo o un adelanto, el Reglamento de Comprobantes de Pago pide
boleta o factura, y no entregarla es una infracción (artículo 174 del Código
Tributario). Que el sistema permita notas de venta no cambia eso: es una
decisión del cliente con su contador. El sistema imprime en cada nota de
venta "Documento interno, no válido como comprobante de pago" para que nadie
la tome por una boleta.

<details>
<summary>Preguntas de entrevista</summary>

1. **¿Por qué la nota de venta usa las mismas tablas que la factura y no
   una tabla aparte?** Porque las reglas son las mismas: serie del RUC,
   número correlativo sin repetir sacado en la misma transacción, serie
   compartida entre hoteles. Una tabla aparte duplicaría el contador, las FK
   y los reportes de ventas, que tendrían que unir las dos.
2. **¿Por qué el envío filtra por los tipos que sí van y no por los que no
   van (`<> 'NV'`)?** Lista blanca: un tipo nuevo que nadie pensó queda
   fuera por defecto. Con lista negra, se enviaría a SUNAT hasta que alguien
   se acuerde de excluirlo.
3. **¿Qué valida el `CHECK` que no valida el código C#?** Lo mismo, pero en
   la base no se puede saltar: un script, una migración de datos o un bug en
   otro caso de uso tampoco logran guardar una `F001` como nota de venta.

</details>
