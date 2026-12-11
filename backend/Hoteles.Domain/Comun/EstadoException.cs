namespace Hoteles.Domain.Comun;

// La petición está bien escrita, pero choca con el estado actual: responde 409
public sealed class EstadoException(string mensaje) : Exception(mensaje);
