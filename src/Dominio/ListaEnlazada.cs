namespace RegresionLineal.Dominio;

/// <summary>Lista enlazada simple propia (no se usa List&lt;T&gt;). Agregar es O(1) gracias a la cola.</summary>
public class ListaEnlazada
{
    private Nodo? cabeza;
    private Nodo? cola;

    public int Cantidad { get; private set; }

    public void Agregar(double valor)
    {
        var nuevo = new Nodo(valor);
        if (cabeza == null)
        {
            cabeza = nuevo;
            cola = nuevo;
        }
        else
        {
            cola!.Siguiente = nuevo;
            cola = nuevo;
        }
        Cantidad++;
    }

    public IEnumerable<double> Recorrer()
    {
        var actual = cabeza;
        while (actual != null)
        {
            yield return actual.Valor;
            actual = actual.Siguiente;
        }
    }
}
