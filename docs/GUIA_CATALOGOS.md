# Guía de catálogos (CRUD simples)

Un catálogo simple es una tabla con estas columnas y nada más:

| Columna | Tipo | Nota |
|---|---|---|
| `id` | int, identidad | |
| `codigo` | texto 20 | Único por empresa (o único en toda la tabla si es global) |
| `descripcion` | texto 100 | Lo que ve el usuario |
| `activo` | bool | Falso: no sale en los combos, pero sigue en los registros viejos |
| `eliminado` | bool | Borrado lógico, se puede restablecer |
| `usuario_crea`, `fecha_crea`, `usuario_edita`, `fecha_edita` | | Los llena el interceptor de auditoría |
| `id_empresa` | int, FK | Solo en los catálogos de la empresa |

Todos comparten un solo controller, un solo servicio genérico y una sola
pantalla en React. Agregar uno nuevo son 4 líneas, y el script
`scripts/nuevo_catalogo.py` las escribe por ti.

## 1. Cuándo es catálogo y cuándo no

| Caso | Qué es | Ejemplo |
|---|---|---|
| Solo código y descripción, cada empresa lo edita | Catálogo de la empresa | Categoría de producto, método de pago |
| Solo código y descripción, igual para todos, el código lo usa en un `if` o lo pide SUNAT | Catálogo global (semilla por migración, solo lectura) | Tipo de documento de identidad, tipo de movimiento de almacén |
| Tiene más columnas (precio, capacidad, stock) | Maestro con su propio CRUD | Tipo de habitación, producto, servicio, promoción |
| Valores fijos que controlan un flujo | `enum` en C#, guardado como texto | Estado de habitación (Libre, Ocupada, EnLimpieza, Mantenimiento), estado de reserva |

La empresa es la dueña de uno o más hoteles. Los catálogos de la empresa se
comparten entre sus hoteles: la categoría "Bebidas" se crea una vez, no una
por hotel.

## 2. Catálogos del sistema

### Globales

Se cargan con la migración y nadie los cambia desde la aplicación. Crear,
editar o eliminar uno responde 403.

| Clase | Tabla | Semilla | Comando |
|---|---|---|---|
| `TipoDocumentoIdentidad` | `tipo_documento_identidad` | Catálogo 06 de SUNAT: `1` DNI, `4` Carné de extranjería, `6` RUC, `7` Pasaporte, `A` Cédula diplomática, `0` Otros | `py -3 scripts/nuevo_catalogo.py TipoDocumentoIdentidad "Tipos de documento" --global` |
| `Moneda` | `moneda` | `PEN` Soles, `USD` Dólares | `py -3 scripts/nuevo_catalogo.py Moneda "Monedas" --global` |
| `UnidadMedida` | `unidad_medida` | Catálogo 03 de SUNAT: `NIU` Unidad, `ZZ` Servicio, `BX` Caja, `PK` Paquete, `KGM` Kilogramo, `LTR` Litro | `py -3 scripts/nuevo_catalogo.py UnidadMedida "Unidades de medida" --global` |
| `TipoMovimientoAlmacen` | `tipo_movimiento_almacen` | `ING` Ingreso por compra, `SAL` Salida a habitación, `DEV` Devolución de habitación, `AJI` Ajuste de ingreso, `AJS` Ajuste de salida | `py -3 scripts/nuevo_catalogo.py TipoMovimientoAlmacen "Tipos de movimiento" --global` |
| `Pais` | `pais` | Lista ISO 3166 (unas 250 filas) para la nacionalidad del huésped en el registro de huéspedes | `py -3 scripts/nuevo_catalogo.py Pais "Países" --global` |

El tipo de movimiento es global porque el código decide con su código si el
stock sube o baja. Si cada empresa pudiera crear uno, el sistema no sabría qué
hacer con él.

`Pais` tiene demasiadas filas para escribirlas en `HasData` a mano: cárgalas
con `migrationBuilder.InsertData` en una migración aparte, o genera las líneas
`S(...)` desde un CSV.

El tipo de comprobante (catálogo 01 de SUNAT) se agrega cuando llegue la
facturación, no antes.

### De la empresa

Cada empresa los crea y edita desde la aplicación.

| Clase | Tabla | Ejemplos de filas | Comando |
|---|---|---|---|
| `CategoriaProducto` | `categoria_producto` | Bebidas, Snacks, Amenidades | `py -3 scripts/nuevo_catalogo.py CategoriaProducto "Categorías de producto"` |
| `CategoriaServicio` | `categoria_servicio` | Lavandería, Transporte, Alimentación, Spa | `py -3 scripts/nuevo_catalogo.py CategoriaServicio "Categorías de servicio"` |
| `MetodoPago` | `metodo_pago` | Efectivo, Yape, Plin, Tarjeta, Transferencia | `py -3 scripts/nuevo_catalogo.py MetodoPago "Métodos de pago"` |
| `OrigenReserva` | `origen_reserva` | Web, Recepción, Teléfono, Booking, Airbnb | `py -3 scripts/nuevo_catalogo.py OrigenReserva "Orígenes de reserva"` |
| `MotivoAjuste` | `motivo_ajuste` | Merma, Vencimiento, Rotura, Consumo interno | `py -3 scripts/nuevo_catalogo.py MotivoAjuste "Motivos de ajuste"` |
| `MotivoDevolucion` | `motivo_devolucion` | No consumido, Producto dañado, Error de pedido | `py -3 scripts/nuevo_catalogo.py MotivoDevolucion "Motivos de devolución"` |
| `MotivoCancelacion` | `motivo_cancelacion` | Cambio de planes, No se presentó, Pago rechazado | `py -3 scripts/nuevo_catalogo.py MotivoCancelacion "Motivos de cancelación"` |
| `TipoLimpieza` | `tipo_limpieza` | Repaso, Salida de huésped, Profunda | `py -3 scripts/nuevo_catalogo.py TipoLimpieza "Tipos de limpieza"` |
| `Comodidad` | `comodidad` | Wifi, Aire acondicionado, TV cable, Frigobar | `py -3 scripts/nuevo_catalogo.py Comodidad "Comodidades"` |

## 3. Código base (se crea una sola vez)

Requisitos de la guía del backend: `EntidadAuditable` con su interceptor,
`Empresa`, `IAppDbContext`, `IUsuarioActual`, la política de permisos
`modulo.accion` y el manejador de errores que convierte un código repetido en
409 (EntityFramework.Exceptions). Si todavía no existe `EntidadAuditable`, al
final de esta sección está la versión mínima.

Los comentarios `// [nuevo-catalogo-...]` son las marcas donde el script
inserta las líneas. No los borres ni los cambies de nombre.

#### backend/Hoteles.Domain/Catalogos/Catalogo.cs

```csharp
using Hoteles.Domain.Comun;

namespace Hoteles.Domain.Catalogos;

public abstract class Catalogo : EntidadAuditable
{
    public int Id { get; private set; }
    public string Codigo { get; private set; } = "";
    public string Descripcion { get; private set; } = "";
    public bool Activo { get; private set; } = true;
    public bool Eliminado { get; private set; }

    public void Asignar(string codigo, string descripcion, bool activo)
    {
        Codigo = codigo.Trim();
        Descripcion = descripcion.Trim();
        Activo = activo;
    }

    public void Eliminar() => Eliminado = true;
    public void Restablecer() => Eliminado = false;
}

// Cada empresa edita los suyos desde la aplicación.
public abstract class CatalogoDeEmpresa : Catalogo
{
    public int IdEmpresa { get; set; }
}

// Igual para todas las empresas: se carga por migración y es de solo lectura.
public abstract class CatalogoGlobal : Catalogo;
```

#### backend/Hoteles.Domain/Catalogos/Catalogos.cs

```csharp
namespace Hoteles.Domain.Catalogos;

// Globales
// [nuevo-catalogo-global]

// De la empresa
// [nuevo-catalogo-empresa]
```

#### backend/Hoteles.Application/Catalogos/CatalogoServicio.cs

```csharp
using System.ComponentModel.DataAnnotations;
using Hoteles.Application.Comun;
using Hoteles.Domain.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace Hoteles.Application.Catalogos;

public sealed record CatalogoDto(int Id, string Codigo, string Descripcion, bool Activo, bool Eliminado);

public sealed record CatalogoRequest(
    [Required, StringLength(20)] string Codigo,
    [Required, StringLength(100)] string Descripcion,
    bool Activo = true);

public interface ICatalogo
{
    bool SoloLectura { get; }
    Task<List<CatalogoDto>> Listar(IAppDbContext db, int idEmpresa, bool eliminados, CancellationToken ct);
    Task<int> Crear(IAppDbContext db, int idEmpresa, CatalogoRequest r, CancellationToken ct);
    Task<bool> Editar(IAppDbContext db, int idEmpresa, int id, CatalogoRequest r, CancellationToken ct);
    Task<bool> MarcarEliminado(IAppDbContext db, int idEmpresa, int id, bool eliminado, CancellationToken ct);
}

// Catálogo global: solo lectura, sin filtro de empresa.
public class CatalogoServicio<T> : ICatalogo where T : Catalogo, new()
{
    public virtual bool SoloLectura => true;
    protected virtual IQueryable<T> DeLaEmpresa(IQueryable<T> q, int idEmpresa) => q;
    protected virtual void AsignarEmpresa(T entidad, int idEmpresa) { }

    public Task<List<CatalogoDto>> Listar(IAppDbContext db, int idEmpresa, bool eliminados, CancellationToken ct) =>
        DeLaEmpresa(db.Set<T>().AsNoTracking(), idEmpresa)
            .Where(x => x.Eliminado == eliminados)
            .OrderBy(x => x.Descripcion)
            .Select(x => new CatalogoDto(x.Id, x.Codigo, x.Descripcion, x.Activo, x.Eliminado))
            .ToListAsync(ct);

    public async Task<int> Crear(IAppDbContext db, int idEmpresa, CatalogoRequest r, CancellationToken ct)
    {
        var entidad = new T();
        entidad.Asignar(r.Codigo, r.Descripcion, r.Activo);
        AsignarEmpresa(entidad, idEmpresa);
        db.Set<T>().Add(entidad);
        await db.SaveChangesAsync(ct);
        return entidad.Id;
    }

    public async Task<bool> Editar(IAppDbContext db, int idEmpresa, int id, CatalogoRequest r, CancellationToken ct)
    {
        var entidad = await Buscar(db, idEmpresa, id, ct);
        if (entidad is null) return false;
        entidad.Asignar(r.Codigo, r.Descripcion, r.Activo);
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> MarcarEliminado(IAppDbContext db, int idEmpresa, int id, bool eliminado, CancellationToken ct)
    {
        var entidad = await Buscar(db, idEmpresa, id, ct);
        if (entidad is null) return false;
        if (eliminado) entidad.Eliminar(); else entidad.Restablecer();
        await db.SaveChangesAsync(ct);
        return true;
    }

    // El filtro de empresa va aquí: un id de otra empresa responde 404, no 403.
    private Task<T?> Buscar(IAppDbContext db, int idEmpresa, int id, CancellationToken ct) =>
        DeLaEmpresa(db.Set<T>(), idEmpresa).FirstOrDefaultAsync(x => x.Id == id, ct);
}

public sealed class CatalogoDeEmpresaServicio<T> : CatalogoServicio<T> where T : CatalogoDeEmpresa, new()
{
    public override bool SoloLectura => false;
    protected override IQueryable<T> DeLaEmpresa(IQueryable<T> q, int idEmpresa) => q.Where(x => x.IdEmpresa == idEmpresa);
    protected override void AsignarEmpresa(T entidad, int idEmpresa) => entidad.IdEmpresa = idEmpresa;
}
```

#### backend/Hoteles.Application/Catalogos/RegistroCatalogos.cs

```csharp
using Hoteles.Domain.Catalogos;

namespace Hoteles.Application.Catalogos;

// Lista blanca: la clave es la ruta /api/catalogos/{clave}. Un tipo que no esté aquí responde 404,
// así el texto de la URL nunca llega a la base.
public static class RegistroCatalogos
{
    public static readonly IReadOnlyDictionary<string, ICatalogo> Tipos = new Dictionary<string, ICatalogo>
    {
        // [nuevo-catalogo-global]
        // [nuevo-catalogo-empresa]
    };
}
```

#### backend/Hoteles.Infrastructure/Datos/CatalogosModelo.cs

```csharp
using Hoteles.Domain.Catalogos;
using Hoteles.Domain.Empresas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hoteles.Infrastructure.Datos;

// El nombre de la tabla sale de la clase en snake_case (EFCore.NamingConventions): CategoriaProducto, categoria_producto.
public static class CatalogosModelo
{
    // Fecha fija: con DateTime.UtcNow cada migración saldría distinta.
    private static readonly DateTime FechaSemilla = new(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Configurar(ModelBuilder mb)
    {
        // [nuevo-catalogo-global]
        // [nuevo-catalogo-empresa]
    }

    private static void Global<T>(ModelBuilder mb, params object[] semilla) where T : CatalogoGlobal
    {
        var e = Base<T>(mb);
        e.HasIndex(x => x.Codigo).IsUnique();
        e.HasData(semilla);
    }

    private static void DeEmpresa<T>(ModelBuilder mb) where T : CatalogoDeEmpresa
    {
        var e = Base<T>(mb);
        e.HasIndex(x => new { x.IdEmpresa, x.Codigo }).IsUnique();
        e.HasOne<Empresa>().WithMany().HasForeignKey(x => x.IdEmpresa).OnDelete(DeleteBehavior.Restrict);
    }

    private static EntityTypeBuilder<T> Base<T>(ModelBuilder mb) where T : Catalogo
    {
        var e = mb.Entity<T>();
        e.Property(x => x.Codigo).HasMaxLength(20);
        e.Property(x => x.Descripcion).HasMaxLength(100);
        return e;
    }

    // Una fila de semilla. Usuario 1 es "sistema".
    private static object S(int id, string codigo, string descripcion) => new
    {
        Id = id,
        Codigo = codigo,
        Descripcion = descripcion,
        Activo = true,
        Eliminado = false,
        UsuarioCrea = 1,
        FechaCrea = FechaSemilla
    };
}
```

En `AppDbContext.OnModelCreating`, una sola vez:

```csharp
CatalogosModelo.Configurar(modelBuilder);
```

#### backend/Hoteles.Api/Controllers/CatalogosController.cs

```csharp
using Hoteles.Application.Catalogos;
using Hoteles.Application.Comun;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Hoteles.Api.Controllers;

[ApiController]
[Route("api/catalogos/{tipo}")]
[Authorize]
public sealed class CatalogosController(IAppDbContext db, IUsuarioActual usuario) : ControllerBase
{
    // Listar solo pide sesión: los combos de todas las pantallas lo usan.
    [HttpGet]
    public async Task<IActionResult> Listar(string tipo, bool eliminados, CancellationToken ct) =>
        RegistroCatalogos.Tipos.TryGetValue(tipo, out var c)
            ? Ok(await c.Listar(db, usuario.IdEmpresa, eliminados, ct))
            : NotFound();

    [HttpPost, Authorize(Policy = "catalogos.crear")]
    public async Task<IActionResult> Crear(string tipo, CatalogoRequest r, CancellationToken ct)
    {
        var (c, error) = Editable(tipo);
        return error ?? Ok(new { id = await c!.Crear(db, usuario.IdEmpresa, r, ct) });
    }

    [HttpPut("{id:int}"), Authorize(Policy = "catalogos.editar")]
    public async Task<IActionResult> Editar(string tipo, int id, CatalogoRequest r, CancellationToken ct)
    {
        var (c, error) = Editable(tipo);
        return error ?? Resultado(await c!.Editar(db, usuario.IdEmpresa, id, r, ct));
    }

    [HttpDelete("{id:int}"), Authorize(Policy = "catalogos.eliminar")]
    public async Task<IActionResult> Eliminar(string tipo, int id, CancellationToken ct)
    {
        var (c, error) = Editable(tipo);
        return error ?? Resultado(await c!.MarcarEliminado(db, usuario.IdEmpresa, id, true, ct));
    }

    [HttpPost("{id:int}/restablecer"), Authorize(Policy = "catalogos.restablecer")]
    public async Task<IActionResult> Restablecer(string tipo, int id, CancellationToken ct)
    {
        var (c, error) = Editable(tipo);
        return error ?? Resultado(await c!.MarcarEliminado(db, usuario.IdEmpresa, id, false, ct));
    }

    private (ICatalogo? catalogo, IActionResult? error) Editable(string tipo) =>
        !RegistroCatalogos.Tipos.TryGetValue(tipo, out var c) ? (null, NotFound())
        : c.SoloLectura ? (null, Problem(statusCode: 403, detail: "Este catálogo es de solo lectura."))
        : (c, null);

    private IActionResult Resultado(bool encontrado) => encontrado ? NoContent() : NotFound();
}
```

#### frontend/src/catalogos/catalogos.ts

```ts
export type Catalogo = { ruta: string; titulo: string; global: boolean };

// El menú y la pantalla salen de esta lista.
export const catalogos: Catalogo[] = [
  // [nuevo-catalogo]
];
```

#### frontend/src/catalogos/CatalogoPage.tsx

```tsx
import { useEffect, useState, type FormEvent } from 'react';
import { useParams } from 'react-router';
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome';
import { faPlus, faPen, faTrash, faRotateLeft } from '@fortawesome/free-solid-svg-icons';
import { api } from '../api/cliente';
import { usePermiso } from '../seguridad/usePermiso';
import { catalogos } from './catalogos';

type Fila = { id: number; codigo: string; descripcion: string; activo: boolean; eliminado: boolean };
type Formulario = { id?: number; codigo: string; descripcion: string; activo: boolean };

const vacio: Formulario = { codigo: '', descripcion: '', activo: true };

export default function CatalogoPage() {
  const { tipo = '' } = useParams();
  const catalogo = catalogos.find((c) => c.ruta === tipo);
  const puede = usePermiso('catalogos');
  const [filas, setFilas] = useState<Fila[]>([]);
  const [eliminados, setEliminados] = useState(false);
  const [form, setForm] = useState<Formulario | null>(null);
  const [error, setError] = useState('');
  const [recarga, setRecarga] = useState(0);

  useEffect(() => {
    api<Fila[]>(`/api/catalogos/${tipo}?eliminados=${eliminados}`).then(setFilas, (e: Error) => setError(e.message));
  }, [tipo, eliminados, recarga]);

  if (!catalogo) return <p>Catálogo no encontrado.</p>;
  const editable = !catalogo.global;
  const base = `/api/catalogos/${tipo}`;

  async function ejecutar(accion: () => Promise<unknown>) {
    setError('');
    try {
      await accion();
      setForm(null);
      setRecarga((r) => r + 1);
    } catch (e) {
      setError((e as Error).message);
    }
  }

  function guardar(e: FormEvent) {
    e.preventDefault();
    if (!form) return;
    const { id, ...body } = form;
    ejecutar(() => api(id ? `${base}/${id}` : base, { method: id ? 'PUT' : 'POST', body }));
  }

  return (
    <section className="pagina">
      <header className="pagina-cabecera">
        <h1>{catalogo.titulo}</h1>
        <label>
          <input type="checkbox" checked={eliminados} onChange={(e) => setEliminados(e.target.checked)} /> Ver eliminados
        </label>
        {editable && puede.crear && (
          <button className="btn btn-primario" onClick={() => setForm(vacio)}>
            <FontAwesomeIcon icon={faPlus} /> Nuevo
          </button>
        )}
      </header>

      {error && <p className="alerta-error" role="alert">{error}</p>}

      {form && (
        <form className="tarjeta" onSubmit={guardar}>
          <label>
            Código
            <input required maxLength={20} value={form.codigo} onChange={(e) => setForm({ ...form, codigo: e.target.value })} />
          </label>
          <label>
            Descripción
            <input required maxLength={100} value={form.descripcion} onChange={(e) => setForm({ ...form, descripcion: e.target.value })} />
          </label>
          <label>
            <input type="checkbox" checked={form.activo} onChange={(e) => setForm({ ...form, activo: e.target.checked })} /> Activo
          </label>
          <button className="btn btn-primario">Guardar</button>
          <button type="button" className="btn" onClick={() => setForm(null)}>Cancelar</button>
        </form>
      )}

      <table className="tabla">
        <thead>
          <tr><th>Código</th><th>Descripción</th><th>Activo</th>{editable && <th></th>}</tr>
        </thead>
        <tbody>
          {filas.map((f) => (
            <tr key={f.id}>
              <td>{f.codigo}</td>
              <td>{f.descripcion}</td>
              <td>{f.activo ? 'Sí' : 'No'}</td>
              {editable && (
                <td>
                  {!f.eliminado && puede.editar && (
                    <button className="btn-icono" title="Editar" onClick={() => setForm(f)}>
                      <FontAwesomeIcon icon={faPen} />
                    </button>
                  )}
                  {!f.eliminado && puede.eliminar && (
                    <button className="btn-icono" title="Eliminar" onClick={() => ejecutar(() => api(`${base}/${f.id}`, { method: 'DELETE' }))}>
                      <FontAwesomeIcon icon={faTrash} />
                    </button>
                  )}
                  {f.eliminado && puede.restablecer && (
                    <button className="btn-icono" title="Restablecer" onClick={() => ejecutar(() => api(`${base}/${f.id}/restablecer`, { method: 'POST' }))}>
                      <FontAwesomeIcon icon={faRotateLeft} />
                    </button>
                  )}
                </td>
              )}
            </tr>
          ))}
        </tbody>
      </table>
    </section>
  );
}
```

En el router, una sola ruta para todos:

```tsx
<Route path="/catalogos/:tipo" element={<CatalogoPage />} />
```

Y en el menú, un enlace por catálogo: `catalogos.map((c) => <NavLink to={`/catalogos/${c.ruta}`}>{c.titulo}</NavLink>)`.

`api` y `usePermiso` vienen de la guía del frontend:
- `api<T>(ruta, { method?, body? }): Promise<T>` agrega el token, renueva con el refresh token y lanza `Error` con el `detail` del ProblemDetails.
- `usePermiso(modulo)` devuelve `{ ver, crear, editar, eliminar, restablecer }`.

#### Versión mínima de EntidadAuditable (si aún no existe)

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

## 4. Agregar un catálogo

### Con el script (recomendado)

Desde la carpeta `hoteles`:

```
py -3 scripts/nuevo_catalogo.py MetodoPago "Métodos de pago"
py -3 scripts/nuevo_catalogo.py Moneda "Monedas" --global
```

El script agrega una línea en cada uno de estos 4 archivos y no toca nada más.
Si alguno falta, o la clase o la ruta ya existen, se detiene sin escribir
nada.

| Archivo | Línea que agrega |
|---|---|
| `Catalogos.cs` (Domain) | `public sealed class MetodoPago : CatalogoDeEmpresa;` |
| `RegistroCatalogos.cs` (Application) | `["metodo-pago"] = new CatalogoDeEmpresaServicio<MetodoPago>(),` |
| `CatalogosModelo.cs` (Infrastructure) | `DeEmpresa<MetodoPago>(mb);` |
| `catalogos.ts` (frontend) | `{ ruta: 'metodo-pago', titulo: 'Métodos de pago', global: false },` |

Después, a mano:

1. Si es global, escribe las filas en `CatalogosModelo.cs`, en la línea
   `Global<Moneda>(mb, ...)`: `Global<Moneda>(mb, S(1, "PEN", "Soles"), S(2, "USD", "Dólares"));`.
   Los id son fijos y nunca se reutilizan.
2. En la Consola del Administrador de paquetes, con el proyecto de migraciones
   del motor en uso como predeterminado: `Add-Migration Catalogo_MetodoPago` y
   `Update-Database`. Revisa en la migración que salgan la tabla, el índice
   único y, si es de la empresa, la FK a `empresa`.
3. Si cambias de motor, repite el `Add-Migration` en el proyecto de
   migraciones del otro motor.

Varios catálogos se pueden agregar seguidos y crear una sola migración al
final.

### A mano

Las mismas 4 líneas de la tabla de arriba, cada una encima de su marca
`// [nuevo-catalogo-...]`.

## 5. Endpoints

| Método | Ruta | Permiso | Respuesta |
|---|---|---|---|
| GET | `/api/catalogos/{tipo}?eliminados=false` | Solo sesión | 200 con la lista |
| POST | `/api/catalogos/{tipo}` | `catalogos.crear` | 200 `{ id }`; 400 si falta código o descripción; 409 si el código ya existe |
| PUT | `/api/catalogos/{tipo}/{id}` | `catalogos.editar` | 204; 404 si no existe o es de otra empresa |
| DELETE | `/api/catalogos/{tipo}/{id}` | `catalogos.eliminar` | 204 (borrado lógico) |
| POST | `/api/catalogos/{tipo}/{id}/restablecer` | `catalogos.restablecer` | 204 |

En un catálogo global, POST, PUT, DELETE y restablecer responden 403.

Todos los catálogos son un solo módulo de permisos: `catalogos`. Si algún día
un rol debe editar categorías pero no métodos de pago, el permiso pasa a ser
`catalogos.{tipo}.crear`. Hasta entonces, uno solo.

Un código eliminado sigue ocupando su lugar en el índice único. Si alguien
intenta crearlo otra vez, recibe 409: debe restablecerlo, no duplicarlo.

## 6. Cómo probarlo

1. Con un usuario de la empresa 1, crear `BEB` Bebidas en
   `categoria-producto`: 200.
2. Crear otra vez `BEB`: 409.
3. Con un usuario de la empresa 2, listar `categoria-producto`: no ve `BEB`.
   Editar el id de `BEB`: 404.
4. Eliminar `BEB`: ya no sale en la lista. Con `?eliminados=true` sí sale.
   Restablecer: vuelve.
5. `POST /api/catalogos/moneda`: 403.
6. `GET /api/catalogos/no-existe`: 404.
7. Con un rol sin `catalogos.crear`: el botón Nuevo no aparece y el POST
   responde 403.
