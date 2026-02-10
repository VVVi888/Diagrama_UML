class Gnomo
{
    protected string Nombre { get; set; }
    protected string Color { get; set; }

    protected int Vida { get; set; }

    public Gnomo(string nombre, string color)
    {
        Nombre = nombre;
        Color = color;
        Vida = 100; // Vida inicial
    }
}