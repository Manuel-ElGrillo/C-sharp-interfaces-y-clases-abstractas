// Las interfaces por convención se nombran con "I" adelante.
// Una interfaz es un contrato puro: no define lógica, solo firma de métodos.
// Cualquier clase que la implemente DEBE tener todos estos métodos.
public interface ICurable
{
    // Sin modificadores de acceso, sin cuerpo: solo la firma.
    void Curar(int cantidadDeCura);
}