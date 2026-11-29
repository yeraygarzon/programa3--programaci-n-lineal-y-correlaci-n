using RegresionLineal.Dominio;
using RegresionLineal.Infraestructura;

namespace RegresionLineal.Tests;

/// <summary>Ayudas compartidas por las pruebas.</summary>
internal static class Utilidades
{
    public static string RutaDatos(string nombre) =>
        Path.Combine(AppContext.BaseDirectory, "datos", nombre);

    public static ListaEnlazada CrearLista(params double[] valores)
    {
        var lista = new ListaEnlazada();
        foreach (double v in valores)
        {
            lista.Agregar(v);
        }
        return lista;
    }

    public static ResultadoRegresion Calcular(double[] x, double[] y, double xk) =>
        CalculadoraRegresion.Calcular(CrearLista(x), CrearLista(y), xk);

    public static ResultadoRegresion CalcularArchivo(string nombre, double xk)
    {
        ParesDeDatos pares = LectorPares.Leer(RutaDatos(nombre));
        return CalculadoraRegresion.Calcular(pares.X, pares.Y, xk);
    }

    /// <summary>Compara a 4 decimales: el esperado está redondeado, así que la diferencia máxima es media unidad del cuarto decimal.</summary>
    public static bool Cerca(double esperado, double real) =>
        Math.Abs(esperado - real) <= 0.00005 + 1e-12;

    public static void Verificar(string caso, ResultadoRegresion r,
        double beta0, double beta1, double coefR, double coefR2, double yk)
    {
        Assert.True(Cerca(beta0, r.Beta0), $"{caso}: β0 esperado {beta0}, real {r.Beta0}");
        Assert.True(Cerca(beta1, r.Beta1), $"{caso}: β1 esperado {beta1}, real {r.Beta1}");
        Assert.True(Cerca(coefR, r.R), $"{caso}: r esperado {coefR}, real {r.R}");
        Assert.True(Cerca(coefR2, r.R2), $"{caso}: r² esperado {coefR2}, real {r.R2}");
        Assert.True(Cerca(yk, r.Yk), $"{caso}: yk esperado {yk}, real {r.Yk}");
    }

    /// <summary>Crea un archivo temporal con las líneas dadas y lo borra al hacer Dispose.</summary>
    public sealed class ArchivoTemporal : IDisposable
    {
        public string Ruta { get; }

        public ArchivoTemporal(params string[] lineas)
        {
            Ruta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
            File.WriteAllLines(Ruta, lineas);
        }

        public void Dispose()
        {
            if (File.Exists(Ruta))
            {
                File.Delete(Ruta);
            }
        }
    }
}
