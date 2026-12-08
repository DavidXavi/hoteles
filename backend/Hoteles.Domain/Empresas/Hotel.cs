using Hoteles.Domain.Comun;
using System;
using System.Collections.Generic;
using System.Text;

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
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(idEmpresa);
        IdEmpresa = idEmpresa;
        Nombre = Texto.Obligatorio(nombre);
        Direccion = Texto.Obligatorio(direccion);
    }
}
