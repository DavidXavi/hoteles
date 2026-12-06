"""Agrega un catálogo simple al backend y al frontend del sistema de hoteles.

Uso, desde la carpeta hoteles:
    py -3 scripts/nuevo_catalogo.py MetodoPago "Métodos de pago"
    py -3 scripts/nuevo_catalogo.py Moneda "Monedas" --global

Escribe una línea en cada archivo, encima de su marca // [nuevo-catalogo-...].
Si algo falla, no escribe nada. Detalle en docs/GUIA_CATALOGOS.md.
"""

import argparse
import re
import sys
from pathlib import Path

RAIZ = Path(__file__).resolve().parent.parent
DOMINIO = RAIZ / "backend/Hoteles.Domain/Catalogos/Catalogos.cs"
REGISTRO = RAIZ / "backend/Hoteles.Application/Catalogos/RegistroCatalogos.cs"
MODELO = RAIZ / "backend/Hoteles.Infrastructure/Datos/CatalogosModelo.cs"
FRONTEND = RAIZ / "frontend/src/catalogos/catalogos.ts"


def leer(archivo: Path) -> str:
    if not archivo.exists():
        sys.exit(f"No existe {archivo}. Créalo con la sección 3 de docs/GUIA_CATALOGOS.md.")
    with open(archivo, encoding="utf-8", newline="") as f:
        return f.read()


def insertar(texto: str, archivo: Path, marca: str, linea: str) -> str:
    """Inserta la línea encima de la marca, con la misma sangría y el mismo fin de línea del archivo."""
    m = re.search(rf"^([ \t]*)// \[{re.escape(marca)}\]", texto, re.M)
    if not m:
        sys.exit(f"Falta la marca // [{marca}] en {archivo}.")
    fin = "\r\n" if "\r\n" in texto else "\n"
    return texto[: m.start()] + m.group(1) + linea + fin + texto[m.start() :]


def main() -> None:
    sys.stdout.reconfigure(encoding="utf-8")
    p = argparse.ArgumentParser(description="Agrega un catálogo simple (CRUD genérico).")
    p.add_argument("clase", help="Nombre de la clase en PascalCase, sin tildes: MetodoPago")
    p.add_argument("titulo", help='Título del menú y la pantalla: "Métodos de pago"')
    p.add_argument("--global", dest="es_global", action="store_true",
                   help="Igual para todas las empresas, solo lectura, filas por migración")
    a = p.parse_args()

    if not re.fullmatch(r"[A-Z][A-Za-z0-9]*", a.clase):
        sys.exit("La clase va en PascalCase, sin tildes, espacios ni guiones: MetodoPago, TipoLimpieza.")
    titulo = a.titulo.strip()
    if not titulo:
        sys.exit("Falta el título.")

    palabras = [w.lower() for w in re.findall(r"[A-Z][a-z0-9]*", a.clase)]
    ruta, tabla = "-".join(palabras), "_".join(palabras)
    tipo = "global" if a.es_global else "empresa"
    marca = f"nuevo-catalogo-{tipo}"

    textos = {archivo: leer(archivo) for archivo in (DOMINIO, REGISTRO, MODELO, FRONTEND)}
    if re.search(rf"\bclass {a.clase}\b", textos[DOMINIO]):
        sys.exit(f"{a.clase} ya existe en {DOMINIO}.")
    if f"ruta: '{ruta}'" in textos[FRONTEND]:
        sys.exit(f"La ruta {ruta} ya existe en {FRONTEND}.")

    if a.es_global:
        base, servicio, modelo = "CatalogoGlobal", "CatalogoServicio", f"Global<{a.clase}>(mb /*, S(1, \"COD\", \"Descripción\") */);"
    else:
        base, servicio, modelo = "CatalogoDeEmpresa", "CatalogoDeEmpresaServicio", f"DeEmpresa<{a.clase}>(mb);"
    titulo_ts = titulo.replace("\\", "\\\\").replace("'", "\\'")

    cambios = {
        DOMINIO: (marca, f"public sealed class {a.clase} : {base};"),
        REGISTRO: (marca, f'["{ruta}"] = new {servicio}<{a.clase}>(),'),
        MODELO: (marca, modelo),
        FRONTEND: ("nuevo-catalogo", f"{{ ruta: '{ruta}', titulo: '{titulo_ts}', global: {str(a.es_global).lower()} }},"),
    }
    nuevos = {archivo: insertar(textos[archivo], archivo, m, linea) for archivo, (m, linea) in cambios.items()}
    for archivo, texto in nuevos.items():
        with open(archivo, "w", encoding="utf-8", newline="") as f:
            f.write(texto)

    print(f"Listo: {a.clase} ({tipo}), tabla {tabla}, ruta /api/catalogos/{ruta}.")
    print("Falta:")
    paso = 1
    if a.es_global:
        print(f"  {paso}. Escribir las filas en CatalogosModelo.cs: Global<{a.clase}>(mb, S(1, \"COD\", \"Descripción\"), ...);")
        paso += 1
    print(f"  {paso}. En la Consola del Administrador de paquetes: Add-Migration Catalogo_{a.clase} y Update-Database.")


if __name__ == "__main__":
    main()
