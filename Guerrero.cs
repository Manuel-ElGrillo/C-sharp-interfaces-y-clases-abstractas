// Guerrero hereda de Personaje E implementa ICurable.
// La herencia va primero, las interfaces después, separadas por coma.
// Una clase solo puede heredar de UNA clase, pero puede implementar MÚLTIPLES interfaces.
public class Guerrero : Personaje, ICurable
{
    public int Armadura { get; set; }

    public Guerrero(string nombre, int puntosDeVidaMaximos, int armadura)
        : base(nombre, puntosDeVidaMaximos)
    {
        Armadura = armadura;
    }

    // override es obligatorio porque Atacar es abstract en Personaje.
    public override void Atacar()
    {
        Console.WriteLine($"{Nombre} ataca con su espada (armadura: {Armadura}).");
    }

    // Implementación del contrato ICurable.
    // No lleva override: no estamos sobreescribiendo un método de Personaje,
    // sino cumpliendo el contrato de la interfaz.
    public void Curar(int cantidadDeCura)
    {
        puntosDeVidaActuales += cantidadDeCura;

        if (puntosDeVidaActuales > PuntosDeVidaMaximos)
        {
            puntosDeVidaActuales = PuntosDeVidaMaximos;
        }

        Console.WriteLine($"{Nombre} se curó {cantidadDeCura} puntos. Vida actual: {puntosDeVidaActuales}/{PuntosDeVidaMaximos}");
    }
}