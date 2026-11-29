using System.Globalization;

namespace RegresionLineal.Dominio;

/// <summary>Convierte texto a número con cultura invariante (punto decimal).</summary>
public static class ConversorDeNumeros
{
    public static double Convertir(string texto, string descripcion)
    {
        bool esNumero = double.TryParse(
            texto, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor);
        if (!esNumero || !double.IsFinite(valor))
        {
            throw new ErrorDeRegresionException($"{descripcion} no es un número: {texto}");
        }
        return valor;
    }
}
