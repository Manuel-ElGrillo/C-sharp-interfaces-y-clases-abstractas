Guerrero guerrero = new Guerrero("Thorin", 120, 15);
Mago mago = new Mago("Elara", 80, 50);

// Esto NO compila. Personaje es una clase abstracta: no se puede instanciar sola.
// Personaje personaje = new Personaje("X", 100);

guerrero.MostrarEstado();
mago.MostrarEstado();

Console.WriteLine();

// Polimorfismo con clase abstracta: los tratamos como Personaje para atacar.
// C# ejecuta la versión concreta de Atacar de cada objeto.
List<Personaje> equipo = new List<Personaje> { guerrero, mago };

foreach (Personaje personaje in equipo)
{
    personaje.Atacar();
}

Console.WriteLine();

// Polimorfismo con interfaz: los tratamos como ICurable para curar.
// No importa que sean tipos distintos, los une el contrato ICurable.
guerrero.RecibirDanio(80);
mago.RecibirDanio(50);

Console.WriteLine();

List<ICurable> curables = new List<ICurable> { guerrero, mago };

foreach (ICurable curable in curables)
{
    curable.Curar(30);
}

Console.WriteLine();

guerrero.MostrarEstado();
mago.MostrarEstado();