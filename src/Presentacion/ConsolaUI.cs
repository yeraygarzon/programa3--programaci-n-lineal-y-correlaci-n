using System.Globalization;
using RegresionLineal.Dominio;

namespace RegresionLineal.Presentacion;

/// <summary>Entrada y salida por consola. No contiene lógica de cálculo.</summary>
public static class ConsolaUI
{
    public static string ObtenerRuta(string[] args)
    {
        if (args.Length > 0)
        {
            return args[0];
        }
        Console.Write("Ruta del archivo de datos: ");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static string ObtenerXk(string[] args)
    {
        if (args.Length > 1)
        {
            return args[1];
        }
        Console.Write("Valor xk a predecir: ");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    public static void MostrarResultado(ResultadoRegresion r)
    {
        Console.WriteLine(FormattableString.Invariant($"n = {r.N}"));
        Console.WriteLine($"xk = {Formato(r.Xk)}");
        Console.WriteLine($"β0 = {Formato(r.Beta0)}");
        Console.WriteLine($"β1 = {Formato(r.Beta1)}");
        Console.WriteLine($"r = {Formato(r.R)}");
        Console.WriteLine($"r² = {Formato(r.R2)}");
        Console.WriteLine($"yk = {Formato(r.Yk)}");
    }

    public static void MostrarError(string mensaje)
    {
        Console.Error.WriteLine($"Error: {mensaje}");
    }

    /// <summary>4 decimales con punto decimal. Evita mostrar "-0.0000".</summary>
    private static string Formato(double valor)
    {
        double redondeado = Math.Round(valor, 4);
        if (redondeado == 0)
        {
            redondeado = 0.0;
        }
        return redondeado.ToString("F4", CultureInfo.InvariantCulture);
    }
}
