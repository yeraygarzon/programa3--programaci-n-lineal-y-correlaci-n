namespace RegresionLineal.Dominio;

/// <summary>Calcula β0, β1, r, r² y la predicción yk con las dos listas de datos.</summary>
public static class CalculadoraRegresion
{
    private const int MinimoDePares = 3;

    public static ResultadoRegresion Calcular(ListaEnlazada listaX, ListaEnlazada listaY, double xk)
    {
        Validar(listaX, listaY);
        Sumas sumas = Acumular(listaX, listaY);
        if (!sumas.VariaX)
        {
            throw new ErrorDeRegresionException("todos los valores de x son iguales");
        }
        if (!sumas.VariaY)
        {
            throw new ErrorDeRegresionException("todos los valores de y son iguales");
        }

        double mediaX = sumas.SumaX / sumas.N;
        double mediaY = sumas.SumaY / sumas.N;
        double beta1 = CalcularBeta1(sumas, mediaX, mediaY);
        double beta0 = mediaY - beta1 * mediaX;
        double r = CalcularR(sumas);
        return new ResultadoRegresion(sumas.N, xk, beta0, beta1, r, r * r, beta0 + beta1 * xk);
    }

    private static void Validar(ListaEnlazada listaX, ListaEnlazada listaY)
    {
        if (listaX.Cantidad != listaY.Cantidad)
        {
            throw new ErrorDeRegresionException("las listas no tienen el mismo tamaño");
        }
        if (listaX.Cantidad < MinimoDePares)
        {
            throw new ErrorDeRegresionException($"se necesitan al menos {MinimoDePares} pares");
        }
    }

    /// <summary>Recorre las dos listas a la vez y acumula las sumas en una sola pasada.</summary>
    private static Sumas Acumular(ListaEnlazada listaX, ListaEnlazada listaY)
    {
        var acumulador = new Acumulador();
        using IEnumerator<double> recorridoX = listaX.Recorrer().GetEnumerator();
        using IEnumerator<double> recorridoY = listaY.Recorrer().GetEnumerator();
        while (recorridoX.MoveNext() && recorridoY.MoveNext())
        {
            acumulador.Agregar(recorridoX.Current, recorridoY.Current);
        }
        return acumulador.ComoSumas();
    }

    /// <summary>Lleva las sumas (todas double) y detecta si x e y varían comparando con el primer valor.</summary>
    private sealed class Acumulador
    {
        private int n;
        private double sumaX;
        private double sumaY;
        private double sumaXY;
        private double sumaX2;
        private double sumaY2;
        private double primerX;
        private double primerY;
        private bool variaX;
        private bool variaY;

        public void Agregar(double x, double y)
        {
            if (n == 0)
            {
                primerX = x;
                primerY = y;
            }
            else
            {
                variaX = variaX || x != primerX;
                variaY = variaY || y != primerY;
            }
            n++;
            sumaX += x;
            sumaY += y;
            sumaXY += x * y;
            sumaX2 += x * x;
            sumaY2 += y * y;
        }

        public Sumas ComoSumas()
        {
            return new Sumas(n, sumaX, sumaY, sumaXY, sumaX2, sumaY2, variaX, variaY);
        }
    }

    private static double CalcularBeta1(Sumas s, double mediaX, double mediaY)
    {
        double denominador = s.SumaX2 - s.N * mediaX * mediaX;
        if (denominador <= 0)
        {
            throw new ErrorDeRegresionException("no se puede calcular la pendiente");
        }
        return (s.SumaXY - s.N * mediaX * mediaY) / denominador;
    }

    private static double CalcularR(Sumas s)
    {
        double radicando = (s.N * s.SumaX2 - s.SumaX * s.SumaX) * (s.N * s.SumaY2 - s.SumaY * s.SumaY);
        if (radicando <= 0)
        {
            throw new ErrorDeRegresionException("no se puede calcular el coeficiente de correlación");
        }
        return (s.N * s.SumaXY - s.SumaX * s.SumaY) / Math.Sqrt(radicando);
    }
}
