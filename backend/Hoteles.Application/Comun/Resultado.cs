namespace Hoteles.Application.Comun;

public sealed record Resultado<T>(T? Valor, string? Error, string? Codigo, int Estado)
{
    public bool Exito => Error is null;
}

public static class Resultado
{
    public static Resultado<T> Ok<T>(T valor) => new(valor, null, null, 200);
    public static Resultado<T> NoAutorizado<T>(string error) => new(default, error, "no_autorizado", 401);
    public static Resultado<T> Prohibido<T>(string error) => new(default, error, "prohibido", 403);
    public static Resultado<T> NoEncontrado<T>(string error) => new(default, error, "no_encontrado", 404);
    public static Resultado<T> Conflicto<T>(string error, string codigo) => new(default, error, codigo, 409);
}

public sealed record Pagina<T>(IReadOnlyList<T> Items, int Total);
