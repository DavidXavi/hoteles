namespace Hoteles.Domain.Comun;

public sealed class ReglaException(string mensaje, string? campo = null) : Exception(mensaje)
{
    public string? Campo { get; } = campo;
}
