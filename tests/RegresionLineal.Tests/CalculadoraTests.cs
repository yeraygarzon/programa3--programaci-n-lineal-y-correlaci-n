using RegresionLineal.Dominio;

namespace RegresionLineal.Tests;

public class CalculadoraTests
{
    // --- Valores conocidos del Assignment Kit (xk = 386) ---

    [Theory]
    [InlineData("CP-01 prueba 1", "prueba1.txt", -22.5525, 1.7279, 0.9545, 0.9111, 644.4294)]
    [InlineData("CP-02 prueba 2", "prueba2.txt", -4.0389, 0.1681, 0.9333, 0.8711, 60.8580)]
    [InlineData("CP-03 prueba 3", "prueba3.txt", -23.9239, 1.4310, 0.9631, 0.9276, 528.4294)]
    [InlineData("CP-04 prueba 4", "prueba4.txt", -4.6037, 0.1402, 0.9480, 0.8988, 49.4994)]
    public void ConocidosDelKit(string caso, string archivo,
        double beta0, double beta1, double r, double r2, double yk)
    {
        var resultado = Utilidades.CalcularArchivo(archivo, 386);
        Utilidades.Verificar(caso, resultado, beta0, beta1, r, r2, yk);
    }

    // --- Casos pequeños calculados a mano ---

    [Fact] // CP-05
    public void RectaPerfectaCreciente()
    {
        var r = Utilidades.Calcular(new[] { 1.0, 2, 3 }, new[] { 2.0, 4, 6 }, 4);
        Utilidades.Verificar("CP-05", r, 0, 2, 1, 1, 8);
    }

    [Fact] // CP-06
    public void RectaPerfectaDecreciente()
    {
        var r = Utilidades.Calcular(new[] { 1.0, 2, 3 }, new[] { 6.0, 4, 2 }, 4);
        Utilidades.Verificar("CP-06", r, 8, -2, -1, 1, 0);
    }

    [Fact] // CP-07
    public void CuatroPares()
    {
        var r = Utilidades.Calcular(new[] { 1.0, 2, 3, 4 }, new[] { 2.0, 4, 5, 9 }, 4);
        Utilidades.Verificar("CP-07", r, -0.5, 2.2, 0.9648, 0.9308, 8.3);
    }

    // --- Propiedades del resultado ---

    [Fact] // CP-08
    public void ElResultadoReportaNYXk()
    {
        var r = Utilidades.CalcularArchivo("prueba1.txt", 386);
        Assert.Equal(10, r.N);
        Assert.Equal(386.0, r.Xk);
    }

    [Fact] // CP-09
    public void ConXkCero_LaPrediccionEsBeta0()
    {
        var r = Utilidades.CalcularArchivo("prueba1.txt", 0);
        Assert.Equal(r.Beta0, r.Yk);
    }

    [Fact] // CP-10
    public void R2_EsRPorR()
    {
        var r = Utilidades.CalcularArchivo("prueba1.txt", 386);
        Assert.Equal(r.R * r.R, r.R2);
    }

    [Fact] // CP-11
    public void ElOrdenDeLosParesNoCambiaElResultado()
    {
        double[] x = { 130, 650, 99, 150, 128, 302, 95, 945, 368, 961 };
        double[] y = { 186, 699, 132, 272, 291, 331, 199, 1890, 788, 1601 };
        int[] orden = { 3, 7, 0, 9, 2, 5, 1, 8, 4, 6 };

        var original = Utilidades.Calcular(x, y, 386);
        var mezclado = Utilidades.Calcular(
            orden.Select(i => x[i]).ToArray(), orden.Select(i => y[i]).ToArray(), 386);

        Assert.Equal(original.Beta0, mezclado.Beta0, 6);
        Assert.Equal(original.Beta1, mezclado.Beta1, 6);
        Assert.Equal(original.R, mezclado.R, 6);
        Assert.Equal(original.Yk, mezclado.Yk, 6);
    }

    [Fact] // CP-12
    public void MultiplicarYPorDos_DuplicaLosParametrosYConservaR()
    {
        double[] x = { 130, 650, 99, 150, 128, 302, 95, 945, 368, 961 };
        double[] y = { 186, 699, 132, 272, 291, 331, 199, 1890, 788, 1601 };

        var original = Utilidades.Calcular(x, y, 386);
        var doble = Utilidades.Calcular(x, y.Select(v => v * 2).ToArray(), 386);

        Assert.Equal(original.Beta0 * 2, doble.Beta0, 6);
        Assert.Equal(original.Beta1 * 2, doble.Beta1, 6);
        Assert.Equal(original.R, doble.R, 6);
        Assert.Equal(original.Yk * 2, doble.Yk, 6);
    }

    // --- Errores ---

    [Fact] // CP-13
    public void MenosDeTresPares_LanzaError()
    {
        var vacio = Assert.Throws<ErrorDeRegresionException>(
            () => CalculadoraRegresion.Calcular(new ListaEnlazada(), new ListaEnlazada(), 1));
        Assert.Contains("al menos 3 pares", vacio.Message);

        var dos = Assert.Throws<ErrorDeRegresionException>(
            () => Utilidades.Calcular(new[] { 1.0, 2 }, new[] { 4.0, 5 }, 1));
        Assert.Contains("al menos 3 pares", dos.Message);
    }

    [Fact] // CP-14
    public void TodosLosXIguales_LanzaError()
    {
        var ex = Assert.Throws<ErrorDeRegresionException>(
            () => Utilidades.Calcular(new[] { 5.0, 5, 5 }, new[] { 1.0, 2, 3 }, 4));
        Assert.Contains("todos los valores de x son iguales", ex.Message);
    }

    [Fact] // CP-15
    public void TodosLosYIguales_LanzaError()
    {
        var ex = Assert.Throws<ErrorDeRegresionException>(
            () => Utilidades.Calcular(new[] { 1.0, 2, 3 }, new[] { 7.0, 7, 7 }, 4));
        Assert.Contains("todos los valores de y son iguales", ex.Message);
    }

    [Fact] // CP-16
    public void TodosLosXIgualesConDecimales_LanzaError()
    {
        var ex = Assert.Throws<ErrorDeRegresionException>(
            () => Utilidades.Calcular(new[] { 0.1, 0.1, 0.1 }, new[] { 1.0, 2, 3 }, 4));
        Assert.Contains("todos los valores de x son iguales", ex.Message);
    }

    [Fact] // CP-17
    public void ListasDeDistintoTamano_LanzaError()
    {
        var ex = Assert.Throws<ErrorDeRegresionException>(
            () => CalculadoraRegresion.Calcular(
                Utilidades.CrearLista(1, 2, 3), Utilidades.CrearLista(1, 2), 4));
        Assert.Contains("mismo tamaño", ex.Message);
    }
}
