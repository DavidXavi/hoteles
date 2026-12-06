# Guía de Git: subir el sistema de hoteles a GitHub

La carpeta `hoteles` es un repositorio de Git propio (no lo es `repo-javier`).
Todos los comandos se escriben en PowerShell desde
`C:\Users\User\source\repo-javier\hoteles`, salvo que se diga otra cosa.

Cada parte explica qué hace el comando y por qué, y cierra con preguntas de
entrevista.

## 1. Configurar Git una sola vez por PC

```powershell
git --version
git config --global user.name "DavidXavi"
git config --global user.email "el-correo-de-tu-cuenta-de-github"
git config --global init.defaultBranch main
git config --global core.autocrlf true
git config --global pull.ff only
```

- `user.name` y `user.email`: quedan grabados en cada commit. El correo debe
  ser uno de tu cuenta de GitHub para que los commits salgan con tu foto. Si no
  quieres mostrar tu correo, usa el que da GitHub en Settings, Emails
  (`numero+usuario@users.noreply.github.com`).
- `init.defaultBranch main`: la rama inicial se llama `main`, como en GitHub.
- `core.autocrlf true`: en Windows, Git guarda los archivos con LF y te los
  entrega con CRLF. Así el repositorio no se llena de cambios falsos por
  finales de línea.
- `pull.ff only`: `git pull` solo avanza si no hay divergencia. Si la hay, se
  detiene y tú decides, en vez de crear un merge sin darte cuenta.

Revisa lo configurado con `git config --global --list`.

## 2. El .gitignore

Ya está en `hoteles/.gitignore`. Le dice a Git qué no subir:

| Regla | Por qué no va a Git |
|---|---|
| `bin/`, `obj/` | Salen de compilar. Se regeneran con `dotnet build` y cambian en cada compilación. |
| `.vs/`, `*.user`, `*.suo` | Configuración personal de Visual Studio (ventanas abiertas, proyecto de inicio). |
| `logs/` | Archivos de Serilog. Pueden tener datos de usuarios (Ley 29733). |
| `node_modules/`, `dist/` | Dependencias y compilado del frontend. Se regeneran con `npm ci` y `npm run build`. |
| `.env`, `.env.*` menos `.env.example` | Claves reales. El `!` vuelve a incluir el ejemplo, que no tiene claves. |
| `deploy/migracion.sql`, `*.dump` | Los copia el pipeline al servidor y los genera el respaldo. |

Las claves de desarrollo no están en el repositorio: viven en los secretos de
usuario (`dotnet user-secrets`, fase 7 de GUIA_BACKEND), en
`%APPDATA%\Microsoft\UserSecrets`, fuera de la carpeta del proyecto.

Alternativa: `dotnet new gitignore` genera el `.gitignore` oficial de .NET
(unas 480 líneas, cubre todos los IDE). El de este repositorio es corto a
propósito: se lee completo y se entiende cada línea.

`.gitignore` solo afecta a archivos que Git todavía no sigue. Si un archivo ya
se subió, agregarlo al `.gitignore` no lo saca (ver parte 7).

## 3. Crear el repositorio local y el primer commit

```powershell
cd C:\Users\User\source\repo-javier\hoteles
git init
git status
```

`git status` debe listar `backend/`, `docs/`, `scripts/`, `reglas.md`,
`.gitignore`. No deben aparecer `bin`, `obj` ni `.vs`. Para ver lo que Git
está ignorando:

```powershell
git status --ignored
```

Revisa también que no vaya ningún archivo con claves:

```powershell
git add .
git status
git diff --cached --stat
```

El aviso `LF will be replaced by CRLF` es normal con `core.autocrlf true`: no
es un error.

`git add .` pasa todo al área de preparación (stage). `git diff --cached`
muestra qué entra en el commit. Si algo no debe ir, sácalo del stage con
`git restore --staged ruta\del\archivo` y agrégalo al `.gitignore`.

```powershell
git commit -m "Estructura inicial del backend y guías"
git log --oneline
```

## 4. Crear el repositorio en GitHub y subirlo

### Opción A: desde la web

1. github.com, botón New repository.
2. Nombre: `hoteles`. Visibilidad: Private (el código del negocio no se
   publica).
3. No marques "Add a README", ".gitignore" ni "license": el repositorio debe
   nacer vacío. Si GitHub crea un commit, tu primer push choca con él.
4. Create repository. Copia la URL que termina en `.git`.

```powershell
git remote add origin https://github.com/DavidXavi/hoteles.git
git remote -v
git push -u origin main
```

- `remote add origin`: guarda la URL con el nombre `origin` (es solo un
  apodo, el que usa todo el mundo).
- `push -u origin main`: sube la rama `main` y la deja enlazada. Desde ahí
  basta `git push` y `git pull`.

La primera vez Windows abre el Administrador de credenciales de Git para que
inicies sesión en GitHub en el navegador. No pegues tu contraseña ni un token
dentro de la URL del remoto: queda guardado en texto plano en `.git\config`.

### Opción B: con GitHub CLI (`gh`)

Ya está instalado en esta PC.

```powershell
gh auth login
gh repo create hoteles --private --source . --remote origin --push
```

Un solo comando crea el repositorio vacío en GitHub, agrega `origin` y hace el
primer push.

## 5. El trabajo de todos los días

```powershell
git pull
# ... programas, compilas, pruebas ...
git status
git diff
git add backend\Hoteles.Api\Program.cs docs\GUIA_BACKEND.md
git commit -m "Agrega Serilog a la API"
git push
```

- Empieza con `git pull` para traer lo que cambió en otra PC o en GitHub.
- `git diff` antes de `add`: revisa lo que vas a subir línea por línea.
- `git add` con rutas concretas en vez de `git add .` cuando hay cambios que
  todavía no quieres subir.
- Un commit es un cambio con sentido propio. El mensaje dice qué hace, en
  presente: "Agrega", "Corrige", "Quita". Nada de "cambios" o "avance".

Comandos para mirar:

| Comando | Qué muestra |
|---|---|
| `git log --oneline --graph -20` | Los últimos 20 commits con las ramas dibujadas |
| `git show HEAD` | Qué cambió en el último commit |
| `git diff main..rama` | Diferencia entre dos ramas |
| `git blame ruta` | Quién y en qué commit cambió cada línea |

## 6. Ramas y pull requests

`main` es lo que se despliega: el pipeline de GUIA_DESPLIEGUE (parte D)
publica cada push a `main`. Lo que no está terminado va en una rama.

```powershell
git switch -c feature/reservas
# ... commits ...
git push -u origin feature/reservas
gh pr create --fill
```

En GitHub revisas el pull request, esperas que el pipeline pase (compila,
formato, pruebas) y lo fusionas. Después:

```powershell
git switch main
git pull
git branch -d feature/reservas
git push origin --delete feature/reservas
```

Nombres de rama: `feature/...` para algo nuevo, `fix/...` para una
corrección. Cortos y en minúsculas.

Para que nadie suba directo a `main`: en GitHub, Settings, Branches (o Rules),
agrega una regla para `main` que pida pull request y que el pipeline pase. En
un repositorio privado de cuenta gratuita, algunas reglas no se aplican;
GitHub lo avisa en esa pantalla.

## 7. Deshacer

| Situación | Comando |
|---|---|
| Descartar cambios de un archivo que no está en stage | `git restore ruta` |
| Sacar un archivo del stage, sin perder el cambio | `git restore --staged ruta` |
| Corregir el mensaje del último commit (antes del push) | `git commit --amend -m "Nuevo mensaje"` |
| Agregar un archivo olvidado al último commit (antes del push) | `git add ruta` y `git commit --amend --no-edit` |
| Deshacer el último commit, conservando los cambios (antes del push) | `git reset --soft HEAD~1` |
| Deshacer un commit que ya está en GitHub | `git revert <sha>` y `git push` |
| Guardar cambios a medias para cambiar de rama | `git stash` y luego `git stash pop` |
| Dejar de seguir un archivo que se subió por error (bin, .env) | `git rm -r --cached ruta`, agregarlo al `.gitignore` y commit |

Después del push no uses `--amend` ni `reset`: cambian el historial que ya
tiene GitHub y obligan a `push --force`. `revert` crea un commit nuevo que
anula el anterior, sin reescribir nada.

`git restore ruta` y `git reset --hard` borran tu trabajo sin papelera.
Revisa con `git diff` antes.

### Si subiste una clave

`git rm --cached` la saca de los commits siguientes, pero sigue en el
historial y cualquiera con acceso al repositorio la puede leer. Lo primero es
cambiar la clave (en la base, en el proveedor). Limpiar el historial viene
después y no basta solo.

## 8. Clonar en otra PC o en el servidor

```powershell
git clone https://github.com/DavidXavi/hoteles.git
cd hoteles\backend
dotnet restore
dotnet user-secrets set "ConnectionStrings:PostgreSql" "..." --project Hoteles.Api
```

Los secretos de usuario no viajan con el repositorio: hay que volver a
configurarlos en cada PC. En el servidor Linux el clon es el que usa
GUIA_DESPLIEGUE (parte C), con su `deploy/.env` creado a mano.

## Preguntas de entrevista

<details>
<summary>1. ¿Qué diferencia hay entre Git y GitHub?</summary>

Git es el programa de control de versiones; funciona sin internet y guarda el
historial en la carpeta `.git`. GitHub es un servicio que aloja repositorios
de Git y agrega pull requests, revisiones, Actions y permisos.
</details>

<details>
<summary>2. ¿Qué son el directorio de trabajo, el stage y el repositorio?</summary>

El directorio de trabajo son tus archivos. El stage (índice) es lo que
preparaste con `git add` para el próximo commit. El repositorio es el
historial de commits en `.git`. Por eso puedes tener un archivo modificado y
subir solo parte de los cambios.
</details>

<details>
<summary>3. ¿Por qué no se suben bin y obj?</summary>

Son resultado de compilar: se regeneran con `dotnet build`, cambian en cada
compilación y dependen de la máquina. Subirlos llena el historial de ruido y
de conflictos sin valor.
</details>

<details>
<summary>4. Agregué un archivo al .gitignore y sigue apareciendo en los cambios. ¿Por qué?</summary>

Porque ya estaba seguido por Git. `.gitignore` solo afecta a archivos nuevos.
Se saca con `git rm --cached ruta` y un commit; el archivo queda en tu disco.
</details>

<details>
<summary>5. ¿Qué diferencia hay entre git fetch y git pull?</summary>

`fetch` descarga los commits del remoto sin tocar tus archivos. `pull` hace
`fetch` y además integra los cambios en tu rama (merge, rebase o solo avance
rápido según la configuración).
</details>

<details>
<summary>6. ¿Merge o rebase?</summary>

Merge une dos ramas con un commit de unión y conserva el historial tal como
pasó. Rebase reescribe tus commits encima de la otra rama y deja un historial
lineal. Regla: rebase solo sobre commits que nadie más tiene; lo que ya está
en el remoto compartido no se reescribe.
</details>

<details>
<summary>7. ¿Qué diferencia hay entre git revert y git reset?</summary>

`reset` mueve la rama a un commit anterior y borra los siguientes del
historial local; sirve antes del push. `revert` crea un commit nuevo que anula
otro; es la forma segura cuando el commit ya está publicado.
</details>

<details>
<summary>8. ¿Qué es un pull request y para qué sirve si trabajo solo?</summary>

Es la solicitud de fusionar una rama en otra, con revisión y comentarios.
Trabajando solo igual sirve: el pipeline corre antes de que el cambio llegue a
`main`, y queda registro de qué entró, cuándo y por qué.
</details>

<details>
<summary>9. ¿Qué es un conflicto y cómo se resuelve?</summary>

Pasa cuando dos ramas cambiaron las mismas líneas. Git marca el archivo con
`<<<<<<<`, `=======` y `>>>>>>>`. Editas el archivo dejando la versión
correcta, borras las marcas, `git add` y `git commit` (o
`git rebase --continue`).
</details>

<details>
<summary>10. Subí una contraseña a GitHub. ¿Qué haces?</summary>

Primero cambiar la contraseña: ya hay que darla por expuesta. Después sacarla
del código (secretos de usuario o variables de entorno) y, si hace falta,
limpiar el historial. Borrarla en un commit nuevo no basta porque sigue en
los commits anteriores.
</details>
