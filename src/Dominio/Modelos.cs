namespace RegresionLineal.Dominio;

/// <summary>Los pares (x, y) guardados en dos listas del mismo tamaño y en el mismo orden.</summary>
public sealed record ParesDeDatos(ListaEnlazada X, ListaEnlazada Y);

/// <summary>Sumas acumuladas en una sola pasada, y si los valores de x e y varían.</summary>
public sealed record Sumas(
    int N,
    double SumaX,
    double SumaY,
    double SumaXY,
    double SumaX2,
    double SumaY2,
    bool VariaX,
    bool VariaY);

public sealed record ResultadoRegresion(
    int N,
    double Xk,
    double Beta0,
    double Beta1,
    double R,
    double R2,
    double Yk);
