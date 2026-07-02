// abstract: esta clase no se puede instanciar directamente con "new Personaje(...)".
// Existe solo para ser heredada por clases concretas como Guerrero o Mago.
public abstract class Personaje
{
    // protected: esta clase Y sus clases hijas pueden acceder a este campo.
    protected int puntosDeVidaActuales;

    public string Nombre { get; set; }
    public int PuntosDeVidaMaximos { get; set; }

    public Personaje(string nombre, int puntosDeVidaMaximos)
    {
        Nombre = nombre;
        PuntosDeVidaMaximos = puntosDeVidaMaximos;
        puntosDeVidaActuales = puntosDeVidaMaximos;
    }

    public void RecibirDanio(int cantidadDeDanio)
    {
        puntosDeVidaActuales -= cantidadDeDanio;

        if (puntosDeVidaActuales < 0)
        {
            puntosDeVidaActuales = 0;
        }

        Console.WriteLine($"{Nombre} recibió {cantidadDeDanio} de daño. Vida actual: {puntosDeVidaActuales}/{PuntosDeVidaMaximos}");
    }

    public void MostrarEstado()
    {
        Console.WriteLine($"{Nombre} -> {puntosDeVidaActuales}/{PuntosDeVidaMaximos} HP");
    }

    // abstract: este método no tiene implementación acá.
    // Cada clase hija ESTÁ OBLIGADA a implementarlo con override.
    // A diferencia de virtual, no hay versión por defecto: las hijas no tienen opción.
    public abstract void Atacar();
}