namespace MediaDesviacion.Dominio;

/// <summary>Elemento de la lista enlazada: guarda un valor y apunta al siguiente.</summary>
public class Nodo
{
    public double Valor { get; }
    public Nodo? Siguiente { get; set; }

    public Nodo(double valor)
    {
        Valor = valor;
    }
}
