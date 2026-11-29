using System.Diagnostics;
using System.Globalization;
using RegresionLineal.Aplicacion;
using RegresionLineal.Dominio;
using RegresionLineal.Infraestructura;

namespace RegresionLineal.Tests;

// Las pruebas que redirigen la consola van en una colección para que no corran en paralelo.
[Collection("Consola")]
public class ProgramaYRendimientoTests
{
    [Fact] // CP-30
    public void Rendimiento_CienMilPares_MenosDeUnSegundo()
    {
        var lineas = new string[100_000];
        for (int i = 1; i <= lineas.Length; i++)
        {
            lineas[i - 1] = $"{i},{3 * i + 1 + i % 7}";
        }
        using var archivo = new Utilidades.ArchivoTemporal(lineas);

        var reloj = Stopwatch.StartNew();
        ParesDeDatos pares = LectorPares.Leer(archivo.Ruta);
        ResultadoRegresion resultado = CalculadoraRegresion.Calcular(pares.X, pares.Y, 0);
        reloj.Stop();

        Assert.Equal(100_000, resultado.N);
        Assert.True(Math.Abs(resultado.Beta1 - 3) < 0.001, $"β1 = {resultado.Beta1}");
        Assert.True(resultado.R > 0.99, $"r = {resultado.R}");
        Assert.True(reloj.ElapsedMilliseconds < 1000, $"Tardó {reloj.ElapsedMilliseconds} ms");
    }

    [Fact] // CP-31
    public void Programa_ArchivoValido_MuestraLosSieteValoresYDevuelveCero()
    {
        (int codigo, string salida, _) = EjecutarPrograma(Utilidades.RutaDatos("prueba1.txt"), "386");

        Assert.Equal(0, codigo);
        Assert.Contains("n = 10", salida);
        Assert.Contains("xk = 386.0000", salida);
        Assert.Contains("β0 = -22.5525", salida);
        Assert.Contains("β1 = 1.7279", salida);
        Assert.Contains("r = 0.9545", salida);
        Assert.Contains("r² = 0.9111", salida);
        Assert.Contains("yk = 644.4294", salida);
    }

    [Fact] // CP-32
    public void Programa_ArchivoInexistente_MuestraErrorYDevuelveUno()
    {
        (int codigo, _, string error) = EjecutarPrograma(
            "no-existe-" + Guid.NewGuid().ToString("N") + ".txt", "386");

        Assert.Equal(1, codigo);
        Assert.StartsWith("Error:", error);
    }

    [Fact] // CP-33
    public void Programa_XkInvalido_MuestraErrorYDevuelveUno()
    {
        (int codigo, _, string error) = EjecutarPrograma(Utilidades.RutaDatos("prueba1.txt"), "abc");

        Assert.Equal(1, codigo);
        Assert.Contains("xk no es un número: abc", error);
    }

    [Fact] // CP-34
    public void Programa_ArchivoVacio_MuestraErrorYDevuelveUno()
    {
        using var archivo = new Utilidades.ArchivoTemporal();

        (int codigo, _, string error) = EjecutarPrograma(archivo.Ruta, "386");

        Assert.Equal(1, codigo);
        Assert.StartsWith("Error:", error);
    }

    [Fact] // CP-35
    public void Programa_MenosDeTresPares_MuestraErrorYDevuelveUno()
    {
        using var archivo = new Utilidades.ArchivoTemporal("1,2", "3,4");

        (int codigo, _, string error) = EjecutarPrograma(archivo.Ruta, "5");

        Assert.Equal(1, codigo);
        Assert.Contains("al menos 3 pares", error);
    }

    [Fact] // CP-36
    public void Programa_NoMuestraCeroNegativo()
    {
        // Con estos datos β0 resulta un negativo diminuto (cerca de -6.7e-16).
        using var archivo = new Utilidades.ArchivoTemporal("1,0.7", "2,1.4", "3,2.0999999999999996");

        (int codigo, string salida, _) = EjecutarPrograma(archivo.Ruta, "1");

        Assert.Equal(0, codigo);
        Assert.DoesNotContain("-0.0000", salida);
        Assert.Contains("β0 = 0.0000", salida);
    }

    [Fact] // CP-37
    public void Programa_LaSalidaNoDependeDeLaCultura()
    {
        var anterior = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            string conInvariante = EjecutarPrograma(Utilidades.RutaDatos("prueba1.txt"), "386").salida;
            CultureInfo.CurrentCulture = new CultureInfo("es-CO");
            string conEsCo = EjecutarPrograma(Utilidades.RutaDatos("prueba1.txt"), "386").salida;
            Assert.Equal(conInvariante, conEsCo);
        }
        finally
        {
            CultureInfo.CurrentCulture = anterior;
        }
    }

    private static (int codigo, string salida, string error) EjecutarPrograma(string ruta, string xk)
    {
        var salidaOriginal = Console.Out;
        var errorOriginal = Console.Error;
        var salida = new StringWriter();
        var error = new StringWriter();
        Console.SetOut(salida);
        Console.SetError(error);
        try
        {
            int codigo = Programa.Main(new[] { ruta, xk });
            return (codigo, salida.ToString(), error.ToString());
        }
        finally
        {
            Console.SetOut(salidaOriginal);
            Console.SetError(errorOriginal);
        }
    }
}
