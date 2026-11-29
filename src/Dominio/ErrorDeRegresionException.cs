namespace RegresionLineal.Dominio;

/// <summary>Error esperado: los datos no permiten calcular la regresión.</summary>
public class ErrorDeRegresionException : Exception
{
    public ErrorDeRegresionException(string mensaje) : base(mensaje)
    {
    }
}
