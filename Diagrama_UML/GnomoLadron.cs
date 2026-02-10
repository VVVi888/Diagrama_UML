class GnomoLadron : Gnomo
{
    public string Especialidad { get; set; }

    public GnomoLadron(string nombre, string color, string especialidad)
        : base(nombre, color)
    {
        Especialidad = especialidad;
    }

    public bool RobarObjeto(Objeto objeto)
    {
        return objeto != null && objeto.Valor > 0;
    }
}