public class Mago : Personaje, ICurable
{
    public int PuntosDeMana { get; set; }

    public Mago(string nombre, int puntosDeVidaMaximos, int puntosDeMana)
        : base(nombre, puntosDeVidaMaximos)
    {
        PuntosDeMana = puntosDeMana;
    }

    public override void Atacar()
    {
        if (PuntosDeMana >= 10)
        {
            PuntosDeMana -= 10;
            Console.WriteLine($"{Nombre} lanza una bola de fuego (maná restante: {PuntosDeMana}).");
        }
        else
        {
            Console.WriteLine($"{Nombre} no tiene maná suficiente y ataca con su bastón.");
        }
    }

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