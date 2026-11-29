using System.Text;
using RegresionLineal.Dominio;
using RegresionLineal.Infraestructura;
using RegresionLineal.Presentacion;

namespace RegresionLineal.Aplicacion;

/// <summary>Orquesta el flujo: pedir datos, leer, calcular y mostrar. Único lugar que captura errores.</summary>
public static class Programa
{
    public static int Main(string[] args)
    {
        ConfigurarConsola();
        try
        {
            string ruta = ConsolaUI.ObtenerRuta(args);
            string textoXk = ConsolaUI.ObtenerXk(args);
            ParesDeDatos pares = LectorPares.Leer(ruta);
            double xk = ConversorDeNumeros.Convertir(textoXk, "xk");
            ResultadoRegresion resultado = CalculadoraRegresion.Calcular(pares.X, pares.Y, xk);
            ConsolaUI.MostrarResultado(resultado);
            return 0;
        }
        catch (Exception ex) when (ex is ErrorDeRegresionException || ex is IOException || ex is UnauthorizedAccessException)
        {
            ConsolaUI.MostrarError(ex.Message);
            return 1;
        }
    }

    /// <summary>Usa UTF-8 para mostrar β y ². Si no hay consola, sigue con la codificación actual.</summary>
    private static void ConfigurarConsola()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
        }
        catch (IOException)
        {
        }
    }
}
