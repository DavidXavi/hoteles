namespace Hoteles.Domain.Comun;

// Todo lo que se elimina de forma lógica y se puede restablecer
public interface IActivable
{
    bool Activo { get; }
    void Desactivar();
    void Restablecer();
}
