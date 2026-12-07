# Guía de despliegue: instalar un release en el servidor

Dos caminos:

- Parte B, Windows Server: la API corre dentro de IIS.
- Parte C, Linux: la API corre en Docker, con PostgreSQL y Caddy (HTTPS)
  también en contenedores.

Los dos empiezan por la parte A, que se hace en tu PC. La parte D automatiza
todo con un pipeline de CI/CD: cada `git push` a `main` compila, prueba y
despliega solo.

Estado de las pruebas (diciembre de 2026, .NET 11): la parte A y la parte C se
probaron de punta a punta (imagen, base, migración aplicada dos veces, API con
datos, Caddy por HTTPS). La parte B usa los comandos estándar de Microsoft
pero no se probó en un Windows Server real. De la parte D se probaron en local
los pasos de compilar, probar y generar la migración, y se validó la sintaxis
del archivo; no se ejecutó en GitHub.

## Conceptos

| Concepto | Qué es |
|---|---|
| Release | Una versión compilada en modo Release, lista para el servidor. Sin símbolos de depuración pesados y con optimizaciones. |
| Publicar (`dotnet publish`) | Compilar y juntar en una carpeta todo lo que la aplicación necesita para correr: tus DLL, las de NuGet, `appsettings.json`, `web.config`. |
| Dependiente del framework | La carpeta publicada no trae .NET; el servidor debe tenerlo instalado. Pesa unos 20 MB. Es lo que usamos. |
| Autocontenida (`--self-contained`) | La carpeta trae .NET dentro. Pesa unos 100 MB y no necesita nada instalado, pero cada parche de seguridad de .NET obliga a volver a publicar. |
| Migración idempotente | Un script SQL que se puede correr varias veces sin error: cada migración revisa si ya se aplicó antes de aplicarse. |
| Proxy inverso | Un servidor que recibe las peticiones de internet (con HTTPS) y se las pasa a la API. IIS en Windows, Caddy o Apache en Linux. |

---

## Parte A. Preparar el release (en tu PC)

### A1. Servir el frontend desde la API (una sola vez)

La API entrega también los archivos del frontend (React compilado). Así todo
sale del mismo dominio: no hace falta CORS y la cookie del refresh token
funciona sin configuración extra. Un solo sitio en IIS o un solo contenedor.

En `Hoteles.Api/Program.cs`, agrega las líneas marcadas:

```csharp
app.UseHttpsRedirection();
app.UseStaticFiles();                                    // nueva
app.UseAuthorization();
app.MapControllers();
app.Map("/api/{**resto}", () => Results.NotFound());     // nueva
app.MapFallbackToFile("index.html");                     // nueva
```

- `UseStaticFiles`: entrega los archivos de la carpeta `wwwroot` (el frontend
  compilado).
- `MapFallbackToFile("index.html")`: cualquier ruta que no sea un archivo ni
  un endpoint devuelve `index.html`. Así funciona `/reservas/5` al recargar la
  página: React Router lee la URL y muestra la pantalla.
- `app.Map("/api/{**resto}", ...)`: una ruta de API que no existe responde
  404. Sin esta línea, devolvería la página de React con 200 y el error sería
  difícil de ver.

Opcional, solo para probar: mientras no exista el frontend, crea
`Hoteles.Api/wwwroot/index.html` con cualquier texto y verás que la API lo
entrega en `/`. Cuando exista el frontend, bórralo: el `index.html` real lo
pone la compilación de React.

### A2. Publicar

En Visual Studio:

1. Clic derecho en `Hoteles.Api`, Publicar.
2. Destino: Carpeta. Siguiente.
3. Ubicación: `C:\releases\hoteles\2026-12-05` (una carpeta por release, con la
   fecha). Finalizar.
4. Pulsa Publicar.

Por consola, desde `hoteles\backend`:

```powershell
dotnet publish Hoteles.Api -c Release -o C:\releases\hoteles\2026-12-05
```

Revisa la carpeta: están `Hoteles.Api.dll`, `Hoteles.Domain.dll` y las demás
capas, las DLL de NuGet y `web.config`. No están las de
`Microsoft.EntityFrameworkCore.Design` ni `Tools` (por `PrivateAssets`). Puedes
borrar `appsettings.Development.json`: en producción no se lee.

Cuando exista el frontend, compílalo y copia el resultado dentro de `wwwroot`:

```powershell
cd C:\Users\User\source\repo-javier\hoteles\frontend
npm ci
npm run build
Copy-Item .\dist\* C:\releases\hoteles\2026-12-05\wwwroot -Recurse -Force
```

En Docker esto lo hace el `Dockerfile` (parte C).

### A3. Script de migración

En producción no se corre `Update-Database` desde tu PC. Se genera un script
SQL idempotente, se revisa y se ejecuta en el servidor.

Consola del Administrador de paquetes:

```powershell
Script-Migration -Idempotent -Project Hoteles.Migrations.PostgreSql -StartupProject Hoteles.Api -Output C:\releases\hoteles\2026-12-05\migracion.sql
```

Por consola:

```powershell
dotnet ef migrations script --idempotent --project Hoteles.Migrations.PostgreSql --startup-project Hoteles.Api -o C:\releases\hoteles\2026-12-05\migracion.sql
```

Ábrelo y léelo antes de subirlo: es lo que se va a ejecutar en la base de
producción. Cada migración está envuelta en un "si no está en
`__EFMigrationsHistory`, aplicar".

### A4. Marcar la versión

Con Git, una etiqueta por release: así sabes qué código hay en producción y
puedes volver a él.

```powershell
git tag v2026.12.05
git push origin v2026.12.05
```

---

## Parte B. Windows Server con IIS

Requisito: Windows Server 2022 o 2025. Todos los comandos de esta parte van en
PowerShell del servidor abierto como administrador: conéctate por
Escritorio remoto, tecla Windows, escribe `PowerShell`, clic derecho,
Ejecutar como administrador.

### B1. Instalar IIS con WebSockets

```powershell
Install-WindowsFeature -Name Web-Server, Web-WebSockets -IncludeManagementTools
```

WebSockets es necesario para SignalR (notificaciones en tiempo real). Sin él,
SignalR cae a un modo más lento que consulta cada pocos segundos.

Comprobar: abre `http://localhost` en el navegador del servidor. Debe salir la
página azul de IIS.

### B2. Instalar el Hosting Bundle de .NET 11

El Hosting Bundle trae el runtime de ASP.NET Core y el módulo que conecta IIS
con tu aplicación (ASP.NET Core Module V2). Instálalo después de IIS: si lo
instalas antes, el módulo no se registra y hay que reinstalarlo.

Con winget (Windows Server 2025):

```powershell
winget install --id Microsoft.DotNet.HostingBundle.11 -e
```

Sin winget (Windows Server 2022): en https://dotnet.microsoft.com/download/dotnet/11.0,
columna ASP.NET Core Runtime, descarga "Hosting Bundle" para Windows y
ejecútalo.

Después, reinicia IIS para que cargue el módulo:

```powershell
iisreset
```

Comprobar:

```powershell
dotnet --list-runtimes
```

Debe salir una línea `Microsoft.AspNetCore.App 11.0.x`.

### B3. Base de datos

Si PostgreSQL va en el mismo servidor, instálalo igual que en la fase 0 de
`GUIA_BACKEND.md` (`winget install --id PostgreSQL.PostgreSQL.18 -e`, o el
instalador de postgresql.org) y crea la base y el usuario `hoteles_app` con
los mismos comandos. No abras el puerto 5432 en el firewall: la API se conecta
por `localhost`.

Aplica la migración. Copia `migracion.sql` al servidor y:

```powershell
psql -U hoteles_app -d hoteles -v ON_ERROR_STOP=1 -f C:\releases\hoteles\2026-12-05\migracion.sql
```

`ON_ERROR_STOP=1` detiene el script en el primer error en vez de seguir.

### B4. Crear el sitio

```powershell
Import-Module WebAdministration

New-Item C:\inetpub\hoteles -ItemType Directory
New-WebAppPool -Name hoteles
Set-ItemProperty IIS:\AppPools\hoteles -Name managedRuntimeVersion -Value ""
New-Website -Name hoteles -PhysicalPath C:\inetpub\hoteles -ApplicationPool hoteles -Port 80 -HostHeader hoteles.midominio.com

icacls C:\inetpub\hoteles /grant "IIS AppPool\hoteles:(OI)(CI)RX"

New-Item C:\inetpub\hoteles\logs -ItemType Directory
icacls C:\inetpub\hoteles\logs /grant "IIS AppPool\hoteles:(OI)(CI)M"
```

- Grupo de aplicaciones propio: si otra aplicación del servidor se cae, esta
  sigue.
- `managedRuntimeVersion ""` es "Sin código administrado". La opción de
  versión de .NET CLR del grupo es del .NET Framework viejo; ASP.NET Core
  trae su propio runtime.
- `icacls`: la identidad del grupo de aplicaciones solo puede leer y ejecutar
  la carpeta, no escribir. Si alguien encuentra una falla, no puede modificar
  la aplicación.
- La excepción es `logs`, donde Serilog escribe sus archivos (fase 9 de
  `GUIA_BACKEND.md`): ahí tiene `M` (modificar). Si falta este permiso, la
  API funciona igual pero no escribe ningún log, y no avisa. Después de
  instalar, revisa que aparezca `C:\inetpub\hoteles\logs\hoteles-AAAAMMDD.json`.

En el Administrador de IIS (tecla Windows, "Administrador de Internet
Information Services") verás el sitio y el grupo creados.

### B5. Secretos en variables de entorno del grupo de aplicaciones

La cadena de conexión con la contraseña no va en `appsettings.json` ni en
`web.config` (el `web.config` se reemplaza en cada publicación y está dentro de
la carpeta del sitio). Va en una variable de entorno del grupo de
aplicaciones, guardada en la configuración de IIS:

```powershell
Add-WebConfigurationProperty -PSPath 'MACHINE/WEBROOT/APPHOST' `
  -Filter "system.applicationHost/applicationPools/add[@name='hoteles']/environmentVariables" `
  -Name "." `
  -Value @{ name = 'ConnectionStrings__PostgreSql'; value = 'Host=localhost;Database=hoteles;Username=hoteles_app;Password=LA_CLAVE' }
```

`__` (dos guiones bajos) reemplaza al `:` de `ConnectionStrings:PostgreSql`,
porque las variables de entorno no admiten `:` en todos los sistemas.

No pongas `ASPNETCORE_ENVIRONMENT=Development`. Sin esa variable, la
aplicación corre como Production: no muestra detalles de los errores ni
publica Scalar.

### B6. Copiar el release

Primera vez: copia el contenido de `C:\releases\hoteles\2026-12-05` a
`C:\inetpub\hoteles`.

Actualizaciones: IIS bloquea las DLL mientras la aplicación corre. Para
reemplazarlas se usa `app_offline.htm`: mientras ese archivo existe en la
carpeta del sitio, el módulo de ASP.NET Core detiene la aplicación y muestra
ese HTML a los usuarios.

Crea una vez `C:\releases\app_offline.htm` con un mensaje como "Estamos
actualizando el sistema, vuelve en unos minutos". Luego, en cada release:

```powershell
$release = "C:\releases\hoteles\2026-12-05"
$sitio = "C:\inetpub\hoteles"

Copy-Item C:\releases\app_offline.htm $sitio
Start-Sleep -Seconds 3
robocopy $release $sitio /MIR /XF app_offline.htm migracion.sql /XD logs
Remove-Item "$sitio\app_offline.htm"
```

- `robocopy /MIR` deja la carpeta del sitio igual al release: copia lo nuevo
  y borra lo que ya no está. Cuidado: borraría cualquier archivo que solo
  exista en el sitio. Por eso se excluyen `logs` y el propio
  `app_offline.htm`.
- El orden es: migración (B3), después archivos. La versión nueva del código
  espera las tablas nuevas.

Subir una sola DLL (por ejemplo solo `Hoteles.Application.dll`) se hace igual,
con `app_offline.htm`, copiando solo ese archivo. Revisa antes las condiciones
de la sección "Lo que genera la compilación" de `GUIA_BACKEND.md`.

### B7. HTTPS

Con un certificado gratuito de Let's Encrypt usando win-acme:

1. Descarga win-acme de https://www.win-acme.com (versión x64 de "pluggable"),
   descomprime en `C:\win-acme`.
2. El dominio debe apuntar a la IP del servidor y el puerto 80 debe estar
   abierto (Let's Encrypt lo verifica por ahí).
3. Ejecuta `C:\win-acme\wacs.exe` como administrador, elige "Create
   certificate (default settings)" y el sitio `hoteles`.

win-acme crea el enlace HTTPS en el puerto 443 y una tarea programada que
renueva el certificado cada 60 días.

Si la empresa tiene su propio certificado, se importa en el Administrador de
IIS, en el servidor, Certificados de servidor, y se agrega un enlace https al
sitio.

### B8. Comprobar

Desde tu PC: `https://hoteles.midominio.com/api/hoteles` debe responder 200.

| Error | Causa | Solución |
|---|---|---|
| HTTP 500.19 | Falta el Hosting Bundle o se instaló antes que IIS | Reinstalar el Hosting Bundle (opción Reparar) y `iisreset`. |
| HTTP 500.30 "ASP.NET Core app failed to start" | La aplicación se cae al arrancar, casi siempre por configuración (falta la cadena de conexión) | Ver el Visor de eventos, Registros de Windows, Aplicación. Para más detalle, en `web.config` poner `stdoutLogEnabled="true"`, crear la carpeta `logs` con permiso de escritura, reproducir y volver a `false`. |
| HTTP 503 | El grupo de aplicaciones está detenido | Administrador de IIS, Grupos de aplicaciones, `hoteles`, Iniciar. Si se vuelve a detener, ver el Visor de eventos. |
| SignalR no conecta por WebSockets | Falta la característica WebSockets | B1. |

### B9. Respaldo y vuelta atrás

Antes de cada migración, respalda la base:

```powershell
pg_dump -U hoteles_app -d hoteles -F c -f C:\respaldos\hoteles_2026-12-05.dump
```

Para volver a la versión anterior del código, repite B6 con la carpeta del
release anterior. Por eso cada release va en su propia carpeta.

Las migraciones no se deshacen en producción: si una falla, se corrige con
una migración nueva. Si el daño es grave, se restaura el respaldo con
`pg_restore -U hoteles_app -d hoteles --clean C:\respaldos\hoteles_2026-12-05.dump`.

---

## Parte C. Linux con Docker

Probado con Docker 29. Sirve para cualquier distribución con Docker (Ubuntu,
AlmaLinux, Debian).

### C1. Cómo queda armado

```
internet --> caddy (80/443, HTTPS) --> api (8080) --> db (5432)
```

| Contenedor | Imagen | Qué hace |
|---|---|---|
| `caddy` | `caddy:2` | Recibe las peticiones, obtiene y renueva solo el certificado de Let's Encrypt y pasa todo a la API. Es el único con puertos abiertos. |
| `api` | Se construye con el `Dockerfile` | Tu API publicada, corriendo con un usuario sin privilegios. |
| `db` | `postgres:18` | La base. Los datos quedan en un volumen: sobreviven aunque se borre el contenedor. |

La API y la base no exponen puertos al exterior: solo se ven entre sí, por la
red interna que crea Docker Compose.

### C2. Archivos en el repositorio

Créalos en la carpeta `hoteles` del repositorio.

#### Dockerfile

```dockerfile
# Etapa 1: compilar con el SDK (pesa más de 1 GB, no llega al servidor final)
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS compilar
WORKDIR /src

# Primero solo los .csproj: si no cambian, Docker reutiliza el restore de la vez anterior.
# Directory.Build.props también, porque cambia cómo restaura (auditoría de paquetes)
COPY backend/Directory.Build.props backend/
COPY backend/Hoteles.Domain/Hoteles.Domain.csproj backend/Hoteles.Domain/
COPY backend/Hoteles.Application/Hoteles.Application.csproj backend/Hoteles.Application/
COPY backend/Hoteles.Infrastructure/Hoteles.Infrastructure.csproj backend/Hoteles.Infrastructure/
COPY backend/Hoteles.Migrations.PostgreSql/Hoteles.Migrations.PostgreSql.csproj backend/Hoteles.Migrations.PostgreSql/
COPY backend/Hoteles.Migrations.SqlServer/Hoteles.Migrations.SqlServer.csproj backend/Hoteles.Migrations.SqlServer/
COPY backend/Hoteles.Api/Hoteles.Api.csproj backend/Hoteles.Api/
RUN dotnet restore backend/Hoteles.Api/Hoteles.Api.csproj

COPY backend/ backend/
RUN dotnet publish backend/Hoteles.Api -c Release -o /app --no-restore

# Etapa 2: solo el runtime de ASP.NET Core, sin compilador ni código fuente
FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=compilar /app .
# Carpeta de logs del usuario app: el resto de /app es de root y solo se lee
RUN mkdir logs && chown $APP_UID logs
USER $APP_UID
ENTRYPOINT ["dotnet", "Hoteles.Api.dll"]
```

- Dos etapas (multi-stage): se compila con el SDK y la imagen final solo trae
  el runtime y la carpeta publicada. Menos tamaño (unos 420 MB contra más de
  1,5 GB) y nada de código fuente ni compilador en producción.
- Capas: cada instrucción es una capa que Docker guarda. Si solo cambias un
  `.cs`, los `.csproj` son iguales, Docker reutiliza el `restore` y la
  compilación es mucho más rápida.
- `USER $APP_UID`: la imagen de Microsoft trae un usuario `app` sin
  privilegios. Si alguien encuentra una falla en la API, no es root dentro del
  contenedor.
- `RUN mkdir logs && chown $APP_UID logs`: `/app` es de root, y el usuario
  `app` no puede crear carpetas ahí. Sin esto, Serilog no podría escribir su
  archivo y no avisaría. Solo esa carpeta es del usuario `app`.
- La imagen escucha en el puerto 8080 (valor por defecto de las imágenes de
  .NET 8 en adelante).

#### .dockerignore

```
**/bin
**/obj
**/.vs
**/*.user
**/node_modules
.git
docs
deploy
```

Lo que no se envía a Docker al construir. Sin esto, se copiarían `bin` y
`obj` de Windows y podrían mezclarse con la compilación de Linux.

#### deploy/docker-compose.yml

```yaml
services:
  db:
    image: postgres:18
    restart: unless-stopped
    environment:
      POSTGRES_PASSWORD: ${DB_CLAVE_ADMIN}
      DB_CLAVE_APP: ${DB_CLAVE_APP}
    volumes:
      - pgdata:/var/lib/postgresql
      - ./init-db.sh:/docker-entrypoint-initdb.d/init-db.sh:ro
    healthcheck:
      test: ["CMD", "pg_isready", "-U", "postgres"]
      interval: 5s
      retries: 10

  api:
    build:
      context: ..
      dockerfile: Dockerfile
    restart: unless-stopped
    environment:
      ConnectionStrings__PostgreSql: Host=db;Database=hoteles;Username=hoteles_app;Password=${DB_CLAVE_APP}
      ASPNETCORE_FORWARDEDHEADERS_ENABLED: "true"
    volumes:
      - api_logs:/app/logs
    depends_on:
      db:
        condition: service_healthy

  caddy:
    image: caddy:2
    restart: unless-stopped
    environment:
      DOMINIO: ${DOMINIO}
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./Caddyfile:/etc/caddy/Caddyfile:ro
      - caddy_data:/data
    depends_on:
      - api

volumes:
  pgdata:
  caddy_data:
  api_logs:
```

- `${DB_CLAVE_APP}`: Docker Compose lo toma del archivo `.env` de la misma
  carpeta.
- `Host=db`: dentro de un contenedor, `localhost` es el propio contenedor.
  Para llegar a la base se usa el nombre del servicio. Es un error muy común.
- `ASPNETCORE_FORWARDEDHEADERS_ENABLED`: la API está detrás de Caddy. Con esto
  lee la IP real del cliente y sabe que la petición original fue HTTPS. Sin
  esto, el límite de intentos de login vería a todos los usuarios con la IP de
  Caddy.
- `healthcheck` y `condition: service_healthy`: la API no arranca hasta que
  PostgreSQL acepta conexiones.
- `restart: unless-stopped`: si el servidor se reinicia, los contenedores
  vuelven solos.
- `api_logs`: los archivos de Serilog. Sin volumen, se borrarían cada vez
  que se recrea el contenedor, es decir, en cada despliegue. Un volumen nuevo
  copia el dueño de la carpeta de la imagen, por eso el usuario `app` puede
  escribir. Lo que la API escribe en la consola lo ves con
  `docker compose logs -f api`.
- `caddy_data`: ahí guarda Caddy los certificados. Sin volumen, pediría uno
  nuevo en cada reinicio y Let's Encrypt lo bloquearía por límite de
  solicitudes.

#### deploy/Caddyfile

```
{$DOMINIO} {
	encode zstd gzip
	header -Server
	reverse_proxy api:8080
}
```

- `{$DOMINIO}`: el dominio sale de la variable de entorno. Caddy pide el
  certificado de Let's Encrypt solo y lo renueva solo.
- `header -Server`: quita la cabecera `Server: Kestrel`. No hay por qué
  decirle a un atacante qué tecnología usas (OWASP, configuración de
  seguridad).
- `reverse_proxy` también pasa las conexiones WebSocket de SignalR sin
  configuración extra.

#### deploy/init-db.sh

```sh
#!/bin/sh
# Solo corre la primera vez, cuando el volumen de datos está vacío.
set -e
psql -v ON_ERROR_STOP=1 -U postgres -d postgres <<SQL
CREATE ROLE hoteles_app LOGIN PASSWORD '$DB_CLAVE_APP';
CREATE DATABASE hoteles OWNER hoteles_app;
SQL
```

Crea el usuario de la aplicación sin privilegios de superusuario, igual que
en Windows. El superusuario `postgres` queda solo para administrar.

#### deploy/.gitattributes

```
*.sh text eol=lf
```

Git en Windows convierte los finales de línea a CRLF. Un script `.sh` con CRLF
falla en Linux con un error confuso (`bad interpreter` o `$'\r': command not
found`). Esta línea obliga a LF.

#### deploy/.env.example

```
# Copiar a .env y cambiar los valores. El archivo .env nunca se sube a Git.
DOMINIO=hoteles.midominio.com
DB_CLAVE_ADMIN=cambiar_por_una_clave_larga
DB_CLAVE_APP=cambiar_por_otra_clave_larga
```

Agrega `deploy/.env` al `.gitignore`.

### C3. Preparar el servidor

Desde PowerShell en tu PC, conéctate al servidor:

```powershell
ssh usuario@IP_DEL_SERVIDOR
```

Los siguientes comandos van en esa sesión SSH.

Instalar Docker, en Ubuntu o Debian:

```bash
curl -fsSL https://get.docker.com | sudo sh
```

En AlmaLinux o Rocky Linux:

```bash
sudo dnf -y install dnf-plugins-core
sudo dnf config-manager --add-repo https://download.docker.com/linux/rhel/docker-ce.repo
sudo dnf -y install docker-ce docker-ce-cli containerd.io docker-compose-plugin
sudo systemctl enable --now docker
```

Para usar Docker sin `sudo` (cierra la sesión SSH y vuelve a entrar después):

```bash
sudo usermod -aG docker $USER
```

Comprobar:

```bash
docker --version
docker compose version
```

Firewall: solo deben estar abiertos 22 (SSH), 80 y 443. En Ubuntu:

```bash
sudo ufw allow OpenSSH
sudo ufw allow 80,443/tcp
sudo ufw enable
```

En AlmaLinux:

```bash
sudo firewall-cmd --permanent --add-service=http --add-service=https
sudo firewall-cmd --reload
```

El dominio debe tener un registro A apuntando a la IP del servidor antes de
levantar Caddy.

### C4. Primera instalación

En el servidor:

```bash
git clone https://github.com/TU_USUARIO/hoteles.git
cd hoteles/deploy
cp .env.example .env
nano .env
chmod 600 .env
```

En `nano` cambia los tres valores, guarda con Ctrl+O, Enter, y sal con Ctrl+X.
`chmod 600` hace que solo tu usuario pueda leer el archivo con las claves.

Levanta primero la base, aplica la migración y después el resto:

```bash
docker compose up -d db
```

Copia el script de migración desde tu PC (en PowerShell de tu PC, no en el
SSH):

```powershell
scp C:\releases\hoteles\2026-12-05\migracion.sql usuario@IP_DEL_SERVIDOR:~/
```

De vuelta en el SSH:

```bash
docker compose exec -T db psql -v ON_ERROR_STOP=1 -U hoteles_app -d hoteles < ~/migracion.sql
docker compose up -d --build
```

`--build` construye la imagen de la API con el `Dockerfile`. La primera vez
tarda unos minutos porque descarga el SDK.

Comprobar:

```bash
docker compose ps
docker compose logs -f api
```

Los tres servicios deben estar `Up` (la base, además, `healthy`). En los logs
de la API debe salir `Now listening on: http://[::]:8080`. Sal de los logs con
Ctrl+C (la API sigue corriendo). Abre `https://hoteles.midominio.com/api/hoteles`
en tu navegador.

### C5. Actualizar a un release nuevo

```bash
cd ~/hoteles/deploy
docker compose exec -T db pg_dump -U hoteles_app -F c hoteles > ~/respaldo_$(date +%F).dump
git pull
docker compose exec -T db psql -v ON_ERROR_STOP=1 -U hoteles_app -d hoteles < ~/migracion.sql
docker compose up -d --build api
```

Orden: respaldo, código nuevo, migración, y al final la API. Docker construye
la imagen nueva mientras la vieja sigue atendiendo, y solo al final reemplaza
el contenedor: la caída dura unos segundos.

### C6. Volver a la versión anterior

```bash
git checkout v2026.12.05
docker compose up -d --build api
```

Para volver a la última versión: `git checkout main`.

### C7. Respaldo diario automático

```bash
mkdir -p ~/respaldos
crontab -e
```

Agrega esta línea (respaldo a las 3 a. m. y borra los de más de 14 días):

```
0 3 * * * cd ~/hoteles/deploy && docker compose exec -T db pg_dump -U hoteles_app -F c hoteles > ~/respaldos/hoteles_$(date +\%F).dump && find ~/respaldos -name "*.dump" -mtime +14 -delete
```

En `crontab`, el `%` se escribe `\%`. Copia los respaldos también fuera del
servidor: si el disco falla, se pierden con él.

### C8. Si el servidor ya tiene Apache o Nginx en los puertos 80 y 443

Pasa en servidores con Virtualmin, cPanel o con otras webs. No levantes Caddy:
el puerto ya está ocupado. Usa el servidor web que ya existe como proxy.

En `docker-compose.yml`, borra el servicio `caddy` (y el volumen
`caddy_data`) y publica la API solo para el propio servidor:

```yaml
  api:
    ports:
      - "127.0.0.1:8080:8080"
```

`127.0.0.1` hace que el puerto solo se vea desde el mismo servidor, no desde
internet.

En el VirtualHost HTTPS del dominio en Apache (con `mod_proxy`,
`mod_proxy_http`, `mod_proxy_wstunnel`, `mod_headers` y `mod_rewrite`
activos):

```apache
ProxyPreserveHost On
RequestHeader set X-Forwarded-Proto "https"
RewriteEngine On
RewriteCond %{HTTP:Upgrade} =websocket [NC]
RewriteRule /(.*) ws://127.0.0.1:8080/$1 [P,L]
ProxyPass / http://127.0.0.1:8080/
ProxyPassReverse / http://127.0.0.1:8080/
```

Las líneas de `Rewrite` son para los WebSockets de SignalR.

### C9. Errores comunes

| Síntoma | Causa | Solución |
|---|---|---|
| Caddy responde 502 | La API no está corriendo | `docker compose logs api`. Casi siempre es configuración: revisar `.env`. |
| La API se reinicia una y otra vez | Falta configuración o la base no está | `docker compose logs api` muestra la excepción. |
| `Failed to connect to 127.0.0.1:5432` | La cadena usa `localhost` | Usar `Host=db`. |
| Caddy no obtiene el certificado | El dominio no apunta al servidor o el puerto 80 está cerrado | Revisar el registro A y el firewall. `docker compose logs caddy`. |
| `password authentication failed` después de cambiar `DB_CLAVE_APP` | `init-db.sh` solo corre la primera vez | Cambiar la clave dentro de la base: `docker compose exec db psql -U postgres -c "ALTER ROLE hoteles_app PASSWORD 'nueva'"`. |
| `$'\r': command not found` al iniciar la base | `init-db.sh` con finales CRLF | `.gitattributes` (C2) y volver a clonar, o `sed -i 's/\r$//' init-db.sh`. |

### C10. Cuando exista el frontend

Agrega al inicio del `Dockerfile` una etapa que lo compile:

```dockerfile
FROM node:24-alpine AS web
WORKDIR /web
COPY frontend/package*.json ./
RUN npm ci
COPY frontend/ .
RUN npm run build
```

Y en la etapa final, después de `COPY --from=compilar /app .`:

```dockerfile
COPY --from=web /web/dist ./wwwroot
```

Por eso el contexto de Docker es la carpeta `hoteles` y no `backend`: así el
`Dockerfile` ve las dos carpetas.

---

## Parte D. Pipeline de CI/CD con GitHub Actions

### Qué es

Un pipeline de CI/CD es una secuencia de pasos automáticos que corre en un
servidor (aquí, los de GitHub) cada vez que subes código.

| Sigla | Significa | Qué hace |
|---|---|---|
| CI | Integración continua | En cada push o pull request: restaura, compila y corre las pruebas. Si algo falla, avisa y no sigue. Nadie integra código roto. |
| CD | Entrega o despliegue continuo | Si la CI pasó y el push fue a `main`, despliega en el servidor. Entrega continua: queda listo y una persona aprueba. Despliegue continuo: sale solo. |

Ventajas frente a desplegar a mano: siempre se despliega lo que está en Git
(nunca una DLL suelta de la PC de alguien), las pruebas corren siempre y cada
despliegue queda registrado en GitHub, con quién y qué commit.

Este pipeline tiene dos trabajos (jobs):

```
push o PR --> compilar-y-probar --> (solo push a main) --> desplegar
               restaurar                                    respaldo de la base
               compilar                                     git pull en el servidor
               pruebas                                      migración
               script de migración                          reconstruir la API
```

Es para el servidor Linux con Docker (parte C). Para Windows Server, mira el
final de esta parte.

Se asume que `hoteles` es su propio repositorio en GitHub, con la carpeta
`backend` en la raíz.

### D1. El archivo del pipeline

#### .github/workflows/hoteles.yml

```yaml
name: Compilar, probar y desplegar

on:
  push:
    branches: [main]
  pull_request:
    branches: [main]

permissions:
  contents: read

jobs:
  compilar-y-probar:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7

      - uses: actions/setup-dotnet@v6
        with:
          dotnet-version: "11.0.x"

      - name: Restaurar paquetes
        run: dotnet restore backend/Hoteles.slnx

      - name: Revisar formato
        run: dotnet format backend/Hoteles.slnx --verify-no-changes --no-restore

      - name: Compilar
        run: dotnet build backend/Hoteles.slnx -c Release --no-restore

      - name: Pruebas
        run: dotnet test backend/Hoteles.slnx -c Release --no-build

      - name: Script de migración
        run: |
          dotnet tool install --global dotnet-ef --version "11.*"
          dotnet ef migrations script --idempotent --project backend/Hoteles.Migrations.PostgreSql --startup-project backend/Hoteles.Api -o migracion.sql

      - uses: actions/upload-artifact@v7
        with:
          name: migracion
          path: migracion.sql

  desplegar:
    needs: compilar-y-probar
    if: github.event_name == 'push' && github.ref == 'refs/heads/main'
    runs-on: ubuntu-latest
    environment: produccion
    concurrency: produccion
    steps:
      - uses: actions/download-artifact@v8
        with:
          name: migracion

      - name: Preparar SSH
        run: |
          mkdir -p ~/.ssh
          echo "${{ secrets.SSH_CLAVE }}" > ~/.ssh/id_ed25519
          chmod 600 ~/.ssh/id_ed25519
          echo "${{ secrets.SSH_HOST_CONOCIDO }}" >> ~/.ssh/known_hosts

      - name: Desplegar en el servidor
        env:
          SERVIDOR: ${{ secrets.SSH_USUARIO }}@${{ secrets.SSH_HOST }}
        run: |
          scp migracion.sql "$SERVIDOR:~/hoteles/deploy/migracion.sql"
          ssh "$SERVIDOR" 'bash -s' <<'FIN'
          set -e
          cd ~/hoteles
          git pull --ff-only
          cd deploy
          mkdir -p ~/respaldos
          docker compose exec -T db pg_dump -U hoteles_app -F c hoteles > ~/respaldos/hoteles_$(date +%F_%H%M).dump
          docker compose exec -T db psql -v ON_ERROR_STOP=1 -U hoteles_app -d hoteles < migracion.sql
          docker compose up -d --build api
          FIN
```

Qué hace cada parte:

| Parte | Qué hace y por qué |
|---|---|
| `on` | Corre en cada push a `main` y en cada pull request hacia `main`. En un PR solo corre la CI: así ves si rompe algo antes de aceptarlo. |
| `permissions: contents: read` | El pipeline solo puede leer el repositorio. Mínimo privilegio: si una acción de terceros estuviera comprometida, no podría escribir en tu código. |
| `runs-on: ubuntu-latest` | Una máquina virtual nueva y limpia de GitHub en cada ejecución. Nada queda de la anterior. |
| `actions/checkout` y `setup-dotnet` | Descargan tu código e instalan el SDK de .NET 11 en esa máquina. |
| `--no-restore`, `--no-build` | Cada paso reutiliza lo que hizo el anterior en vez de repetirlo. |
| Revisar formato y compilar | `dotnet format --verify-no-changes` falla si algún archivo no respeta el `.editorconfig`. El build falla con cualquier aviso, regla de los analizadores o paquete vulnerable (`Directory.Build.props`, fase 1 de `GUIA_BACKEND.md`). Así nada que no cumpla el estándar de código llega a `main`. |
| `dotnet test` | Mientras no haya proyectos de pruebas, pasa sin hacer nada. Cuando existan (`GUIA_PRUEBAS.md`), una prueba fallida detiene todo y no se despliega. |
| Script de migración | El mismo de la parte A. No necesita la clave de la base: generar el script no se conecta. |
| `upload-artifact` / `download-artifact` | Cada job corre en una máquina distinta. El artefacto es cómo el script pasa del primer job al segundo. |
| `needs` e `if` | El despliegue solo corre si la CI pasó y fue un push a `main` (no en un PR). |
| `environment: produccion` | Usa los secretos del ambiente `produccion` y permite exigir una aprobación manual antes de desplegar. |
| `concurrency: produccion` | Si haces dos push seguidos, los despliegues no se pisan: el segundo espera. |
| `known_hosts` desde un secreto | El pipeline verifica que se conecta a tu servidor y no a uno falso. La alternativa común, `StrictHostKeyChecking=no`, desactiva esa verificación y es un riesgo. |
| `set -e` en el servidor | Si un paso falla (por ejemplo, la migración), se detiene y no levanta la API nueva. |

### D2. Clave SSH solo para el pipeline

El pipeline entra al servidor con una clave propia, distinta de la tuya: si
algún día se filtra, la borras sin afectar tu acceso.

En PowerShell de tu PC:

```powershell
ssh-keygen -t ed25519 -f $HOME\.ssh\hoteles_deploy -C "github-actions-hoteles"
```

Cuando pida la frase de contraseña (passphrase), presiona Enter dos veces sin
escribir nada: el pipeline no puede escribirla. Crea dos archivos:
`hoteles_deploy` (privada, va a GitHub) y `hoteles_deploy.pub` (pública, va al
servidor).

Copia la pública al servidor:

```powershell
type $HOME\.ssh\hoteles_deploy.pub | ssh usuario@IP_DEL_SERVIDOR "mkdir -p ~/.ssh && chmod 700 ~/.ssh && cat >> ~/.ssh/authorized_keys && chmod 600 ~/.ssh/authorized_keys"
```

Obtén la huella del servidor para `known_hosts`:

```powershell
ssh-keyscan -t ed25519 IP_DEL_SERVIDOR
```

Guarda la línea que imprime; es el valor del secreto `SSH_HOST_CONOCIDO`.

El servidor también necesita poder hacer `git pull` del repositorio. Si es
privado, crea en el servidor otra clave (`ssh-keygen -t ed25519`) y agrégala
en GitHub, en el repositorio, Settings, Deploy keys, sin permiso de escritura.

### D3. Secretos y ambiente en GitHub

En el repositorio en GitHub:

1. Settings, Environments, New environment. Nombre: `produccion`.
2. Opcional: si quieres aprobar cada despliegue, marca "Required reviewers"
   y agrégate. El pipeline se detendrá antes de desplegar hasta que apruebes.
   Si no lo marcas, cada push a `main` se despliega solo.
3. En ese ambiente, en Environment secrets, agrega:

| Secreto | Valor |
|---|---|
| `SSH_HOST` | La IP o el dominio del servidor |
| `SSH_USUARIO` | El usuario con el que entras por SSH |
| `SSH_CLAVE` | Todo el contenido de `hoteles_deploy` (la privada), incluidas las líneas `BEGIN` y `END` |
| `SSH_HOST_CONOCIDO` | La línea que imprimió `ssh-keyscan` |

Los secretos no se ven en los logs: GitHub los reemplaza por `***`.

El `.gitignore` del repositorio ya ignora `deploy/migracion.sql` (ver
`GUIA_GIT.md`), así el `git pull` del servidor no choca con el archivo que
copia el pipeline.

### D4. Probarlo

1. Haz un cambio pequeño, `git commit` y `git push` a `main`.
2. En GitHub, pestaña Actions: verás la ejecución con sus dos jobs. Haz clic
   para ver cada paso y su salida.
3. Si un paso falla, se pone en rojo y los siguientes no corren. Abre el paso
   para ver el error.

Opcional: para probar la CI sin desplegar, crea una rama, súbela y abre un
pull request hacia `main`: solo corre `compilar-y-probar`. Puedes cerrar el
pull request sin fusionarlo.

### D5. Para Windows Server

Desde GitHub no se puede entrar a un Windows Server por SSH tan fácil como a
Linux. Dos caminos:

1. Que el pipeline solo haga la CI y publique el release como artefacto
   (`dotnet publish` más `upload-artifact`). Lo descargas desde la pestaña
   Actions y lo instalas con la parte B.
2. Instalar un runner propio de GitHub en el servidor (en el repositorio,
   Settings, Actions, Runners, New self-hosted runner, Windows). El job de
   despliegue corre en el propio servidor con `runs-on: self-hosted` y ejecuta
   los pasos de B6 en PowerShell.

---

<details><summary>Preguntas de entrevista</summary>

1. ¿Qué diferencia hay entre una publicación dependiente del framework y una
   autocontenida?
   La dependiente necesita .NET instalado en el servidor y pesa poco. La
   autocontenida trae el runtime dentro: no necesita nada instalado, pesa más
   y hay que volver a publicar para cada parche de .NET.
2. ¿Qué es el modelo in-process de IIS?
   La aplicación corre dentro del proceso de IIS (`w3wp.exe`), sin pasar por
   Kestrel como proceso aparte. Es más rápido. El out-of-process usa IIS como
   proxy hacia Kestrel.
3. ¿Para qué sirve `app_offline.htm`?
   Mientras existe en la carpeta del sitio, el módulo de ASP.NET Core detiene
   la aplicación y libera las DLL para poder reemplazarlas, mostrando ese
   HTML a los usuarios.
4. ¿Por qué el grupo de aplicaciones va "Sin código administrado"?
   Esa opción carga el CLR del .NET Framework, que ASP.NET Core no usa. Trae
   su propio runtime.
5. ¿Qué es un build multi-stage en Docker y por qué usarlo?
   Varias etapas en un `Dockerfile`: una compila con el SDK y la final solo
   copia el resultado sobre la imagen del runtime. Imagen más chica y sin
   compilador ni código fuente en producción.
6. ¿Por qué el contenedor no debe correr como root?
   Si un atacante logra ejecutar código en la aplicación, tendría control
   total del contenedor y más facilidad para escapar al servidor.
7. ¿Qué es un volumen en Docker?
   Almacenamiento que vive fuera del contenedor. Los datos de PostgreSQL
   sobreviven aunque se borre o se actualice el contenedor.
8. ¿Por qué `localhost` no sirve para conectar la API con la base en Docker
   Compose?
   Cada contenedor tiene su propia red; `localhost` es el propio contenedor.
   Docker Compose crea una red donde cada servicio se llama por su nombre.
9. ¿Cómo aplicas migraciones en producción sin riesgo?
   Respaldo primero, script idempotente revisado, y migraciones que agregan
   antes de quitar (primero la columna nueva, después el código que la usa, y
   en otro release se borra la vieja). Así el código viejo y el nuevo
   funcionan con la misma base durante el cambio.
10. ¿Cómo lograrías cero segundos de caída?
    Con dos instancias detrás del proxy y reemplazándolas una por una
    (rolling), o con dos ambientes completos y cambiando el tráfico de uno al
    otro (blue/green).
11. ¿Qué es un pipeline de CI/CD?
    Una secuencia automática que corre en cada cambio de código. La CI
    (integración continua) compila y prueba; la CD (entrega o despliegue
    continuo) publica en el servidor si la CI pasó. Evita desplegar código
    roto y deja registro de cada despliegue.
12. ¿Qué diferencia hay entre entrega continua y despliegue continuo?
    En la entrega continua el release queda listo y una persona aprueba el
    paso a producción. En el despliegue continuo sale solo, sin aprobación.
13. ¿Cómo manejas los secretos en un pipeline?
    En el almacén de secretos de la plataforma (GitHub Secrets, por ambiente),
    nunca en el repositorio. Se enmascaran en los logs y el pipeline tiene
    solo los permisos que necesita.
14. ¿Qué pasa si las pruebas fallan en el pipeline?
    El job falla y los que dependen de él (`needs`) no corren: no se
    despliega. Con reglas de protección de rama, tampoco se puede aceptar el
    pull request.

</details>
