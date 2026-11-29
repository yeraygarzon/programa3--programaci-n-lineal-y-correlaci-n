using RegresionLineal.Dominio;

namespace RegresionLineal.Infraestructura;

/// <summary>Lee un archivo con un par "x,y" por línea y lo carga en dos listas enlazadas.</summary>
public static class LectorPares
{
    public static ParesDeDatos Leer(string ruta)
    {
        if (!File.Exists(ruta))
        {
            throw new ErrorDeRegresionException($"archivo no encontrado: {ruta}");
        }

        var listaX = new ListaEnlazada();
        var listaY = new ListaEnlazada();
        int numeroLinea = 0;
        foreach (string linea in File.ReadLines(ruta))
        {
            numeroLinea++;
            string texto = linea.Trim();
            if (texto.Length == 0)
            {
                continue;
            }
            AgregarPar(texto, numeroLinea, listaX, listaY);
        }

        if (listaX.Cantidad == 0)
        {
            throw new ErrorDeRegresionException("el archivo no contiene datos");
        }
        return new ParesDeDatos(listaX, listaY);
    }

    private static void AgregarPar(string texto, int numeroLinea, ListaEnlazada listaX, ListaEnlazada listaY)
    {
        string[] partes = texto.Split(',');
        if (partes.Length != 2)
        {
            throw new ErrorDeRegresionException($"línea {numeroLinea} no tiene el formato x,y: {texto}");
        }

        double x = ConversorDeNumeros.Convertir(partes[0].Trim(), $"línea {numeroLinea}, x");
        double y = ConversorDeNumeros.Convertir(partes[1].Trim(), $"línea {numeroLinea}, y");
        listaX.Agregar(x);
        listaY.Agregar(y);
    }
}
