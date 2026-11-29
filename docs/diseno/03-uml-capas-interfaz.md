# UML, capas, interfaz y estándares — Programa 3

## Capas

| Capa | Contiene | Depende de |
|---|---|---|
| Dominio | `Nodo` y `ListaEnlazada` (reutilizadas), `CalculadoraRegresion`, `ConversorDeNumeros`, modelos y `ErrorDeRegresionException` | nada |
| Infraestructura | `LectorPares` (archivos) | Dominio |
| Presentación | `ConsolaUI` | Dominio (solo el resultado) |
| Aplicación | `Programa` | las tres anteriores |

El Dominio trabaja con listas en memoria (RNF-04), así que se prueba sin archivos ni consola.

## Diagrama de clases

```mermaid
classDiagram
    class Nodo {
        +double Valor
        +Nodo Siguiente
    }
    class ListaEnlazada {
        +int Cantidad
        +Agregar(double valor)
        +Recorrer() IEnumerable~double~
    }
    class ParesDeDatos {
        +ListaEnlazada X
        +ListaEnlazada Y
    }
    class ResultadoRegresion {
        +int N
        +double Xk
        +double Beta0
        +double Beta1
        +double R
        +double R2
        +double Yk
    }
    class CalculadoraRegresion {
        +Calcular(ListaEnlazada x, ListaEnlazada y, double xk) ResultadoRegresion
        -Acumular(x, y) Sumas
    }
    class ConversorDeNumeros {
        +Convertir(string texto, string descripcion) double
    }
    class LectorPares {
        +Leer(string ruta) ParesDeDatos
    }
    class ConsolaUI {
        +ObtenerRuta(args) string
        +ObtenerXk(args) string
        +MostrarResultado(ResultadoRegresion)
        +MostrarError(mensaje)
    }
    class Programa {
        +Main(args) int
    }
    ListaEnlazada "1" o-- "0..*" Nodo
    ParesDeDatos o-- ListaEnlazada
    CalculadoraRegresion ..> ListaEnlazada
    CalculadoraRegresion ..> ResultadoRegresion
    LectorPares ..> ParesDeDatos
    LectorPares ..> ConversorDeNumeros
    Programa ..> LectorPares
    Programa ..> ConversorDeNumeros
    Programa ..> CalculadoraRegresion
    Programa ..> ConsolaUI
```

## Diagrama de actividad

```mermaid
flowchart TD
    A([Inicio]) --> B[Obtener ruta y xk]
    B --> C{¿Archivo existe?}
    C -- No --> X[Mostrar error] --> Z([Fin código 1])
    C -- Sí --> D[Leer línea a línea]
    D --> E{¿Formato x,y válido?}
    E -- No --> X
    E -- Sí --> F[Agregar x a lista X y y a lista Y]
    F --> G{¿Más líneas?}
    G -- Sí --> D
    G -- No --> H{¿xk válido?}
    H -- No --> X
    H -- Sí --> I{¿n ≥ 3 y x, y con variación?}
    I -- No --> X
    I -- Sí --> J[Acumular sumas]
    J --> K[Calcular β1, β0, r, r², yk]
    K --> L[Mostrar resultados] --> M([Fin código 0])
```

## Interfaz de consola

Uso: `dotnet run --project src -- datos/prueba1.txt 386`. Si falta algún argumento, el programa lo pide.

Salida para `prueba1.txt` con xk = 386:

```
n = 10
xk = 386.0000
β0 = -22.5525
β1 = 1.7279
r = 0.9545
r² = 0.9111
yk = 644.4294
```

| Escenario | Salida | Código |
|---|---|---|
| Datos válidos | Las siete líneas anteriores | 0 |
| Archivo inexistente | `Error: archivo no encontrado: <ruta>` | 1 |
| Archivo vacío | `Error: el archivo no contiene datos` | 1 |
| Línea con formato inválido | `Error: línea 3 no tiene el formato x,y: <línea>` | 1 |
| Valor no numérico | `Error: línea 2, x no es un número: abc` | 1 |
| Menos de 3 pares | `Error: se necesitan al menos 3 pares` | 1 |
| Todos los x o todos los y iguales | `Error: todos los valores de x son iguales` (o de y) | 1 |
| xk inválido | `Error: xk no es un número: <texto>` | 1 |

Los números se muestran con 4 decimales y punto decimal (cultura invariante). La consola se configura en UTF-8.

## Estándares
- **Codificación:** `docs/estandares/estandar-codificacion.md`, más lo del Programa 2: métodos de 30 líneas o menos, errores esperados con una excepción propia (`ErrorDeRegresionException`) que solo captura `Programa`, y `FormattableString.Invariant` en la salida.
- **Conteo de LOC:** `docs/estandares/estandar-conteo.md`. Se aplica en el Postmortem con el contador del Programa 2, y las LOC reutilizadas (`Nodo` y `ListaEnlazada`) se reportan aparte.
