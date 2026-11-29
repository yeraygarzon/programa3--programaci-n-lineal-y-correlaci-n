using System.Globalization;
using RegresionLineal.Dominio;
using RegresionLineal.Infraestructura;

namespace RegresionLineal.Tests;

public class ConversorYLectorTests
{
    // --- Conversión de números ---

    [Fact] // CP-18
    public void Convertir_PuntoDecimal_FuncionaConCulturaEsCO()
    {
        var anterior = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("es-CO");
        try
        {
            Assert.Equal(15.5, ConversorDeNumeros.Convertir("15.5", "x"));
        }
        finally
        {
            CultureInfo.CurrentCulture = anterior;
        }
    }

    [Fact] // CP-19
    public void Convertir_TextoNoNumerico_IndicaLaDescripcion()
    {
        var ex = Assert.Throws<ErrorDeRegresionException>(
            () => ConversorDeNumeros.Convertir("abc", "línea 2, x"));
        Assert.Equal("línea 2, x no es un número: abc", ex.Message);
    }

    [Theory] // CP-20
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("-Infinity")]
    public void Convertir_ValoresNoFinitos_LanzaError(string texto) =>
        Assert.Throws<ErrorDeRegresionException>(() => ConversorDeNumeros.Convertir(texto, "x"));

    // --- Lectura del archivo ---

    [Fact] // CP-21
    public void Leer_ArchivoValido_CargaLosDiezPares()
    {
        ParesDeDatos pares = LectorPares.Leer(Utilidades.RutaDatos("prueba1.txt"));

        Assert.Equal(10, pares.X.Cantidad);
        Assert.Equal(10, pares.Y.Cantidad);
        Assert.Equal(130, pares.X.Recorrer().First());
        Assert.Equal(186, pares.Y.Recorrer().First());
        Assert.Equal(961, pares.X.Recorrer().Last());
        Assert.Equal(1601, pares.Y.Recorrer().Last());
    }

    [Fact] // CP-22
    public void Leer_ArchivoInexistente_LanzaError()
    {
        var ruta = "no-existe-" + Guid.NewGuid().ToString("N") + ".txt";
        var ex = Assert.Throws<ErrorDeRegresionException>(() => LectorPares.Leer(ruta));
        Assert.Contains("no encontrado", ex.Message);
    }

    [Fact] // CP-23
    public void Leer_ArchivoVacioOEnBlanco_LanzaError()
    {
        using var vacio = new Utilidades.ArchivoTemporal();
        using var enBlanco = new Utilidades.ArchivoTemporal("", "   ");

        Assert.Contains("no contiene datos",
            Assert.Throws<ErrorDeRegresionException>(() => LectorPares.Leer(vacio.Ruta)).Message);
        Assert.Contains("no contiene datos",
            Assert.Throws<ErrorDeRegresionException>(() => LectorPares.Leer(enBlanco.Ruta)).Message);
    }

    [Fact] // CP-24
    public void Leer_SeparadorIncorrecto_IndicaElFormato()
    {
        using var archivo = new Utilidades.ArchivoTemporal("1;2");
        var ex = Assert.Throws<ErrorDeRegresionException>(() => LectorPares.Leer(archivo.Ruta));
        Assert.Contains("línea 1 no tiene el formato x,y", ex.Message);
    }

    [Fact] // CP-25
    public void Leer_TresCampos_IndicaElFormato()
    {
        using var archivo = new Utilidades.ArchivoTemporal("1,2,3");
        var ex = Assert.Throws<ErrorDeRegresionException>(() => LectorPares.Leer(archivo.Ruta));
        Assert.Contains("línea 1 no tiene el formato x,y", ex.Message);
    }

    [Fact] // CP-26
    public void Leer_ValorNoNumerico_IndicaLineaYColumna()
    {
        using var archivo = new Utilidades.ArchivoTemporal("1,2", "3,abc");
        var ex = Assert.Throws<ErrorDeRegresionException>(() => LectorPares.Leer(archivo.Ruta));
        Assert.Equal("línea 2, y no es un número: abc", ex.Message);
    }

    [Fact] // CP-27
    public void Leer_LineasEnBlanco_SeIgnoran()
    {
        using var archivo = new Utilidades.ArchivoTemporal("1,2", "", "   ", "3,4");
        Assert.Equal(2, LectorPares.Leer(archivo.Ruta).X.Cantidad);
    }

    [Fact] // CP-28
    public void Leer_EspaciosAlrededor_SeIgnoran()
    {
        using var archivo = new Utilidades.ArchivoTemporal("  3 , 4  ");
        ParesDeDatos pares = LectorPares.Leer(archivo.Ruta);
        Assert.Equal(3, pares.X.Recorrer().First());
        Assert.Equal(4, pares.Y.Recorrer().First());
    }

    [Fact] // CP-29
    public void Leer_PuntoDecimal_FuncionaConCulturaEsCO()
    {
        var anterior = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("es-CO");
        try
        {
            using var archivo = new Utilidades.ArchivoTemporal("1.5,2.5");
            ParesDeDatos pares = LectorPares.Leer(archivo.Ruta);
            Assert.Equal(1.5, pares.X.Recorrer().First());
            Assert.Equal(2.5, pares.Y.Recorrer().First());
        }
        finally
        {
            CultureInfo.CurrentCulture = anterior;
        }
    }
}
