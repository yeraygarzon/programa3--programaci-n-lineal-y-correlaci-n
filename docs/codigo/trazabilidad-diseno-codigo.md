# Trazabilidad diseño → código

| Pseudocódigo | Archivo / método |
|---|---|
| `Nodo`, `ListaEnlazada` (reutilizadas) | `src/Dominio/Nodo.cs`, `src/Dominio/ListaEnlazada.cs` |
| `Convertir` | `src/Dominio/ConversorDeNumeros.cs` |
| `Calcular` | `src/Dominio/CalculadoraRegresion.cs` → `Calcular`, `Validar`, `CalcularBeta1`, `CalcularR` |
| `Acumular` | `src/Dominio/CalculadoraRegresion.cs` → `Acumular` y la clase privada `Acumulador` |
| `ParesDeDatos`, `Sumas`, `ResultadoRegresion` | `src/Dominio/Modelos.cs` |
| Errores esperados | `src/Dominio/ErrorDeRegresionException.cs` |
| `LeerPares` | `src/Infraestructura/LectorPares.cs` → `Leer`, `AgregarPar` |
| Interfaz | `src/Presentacion/ConsolaUI.cs` |
| `Principal` | `src/Aplicacion/Programa.cs` → `Main` |

## Cambios respecto al pseudocódigo
- `Acumular` se partió en un método y una clase privada pequeña (`Acumulador`) para cumplir el estándar de 30 líneas por método. La lógica es la misma.
- La salida convierte un resultado que redondea a cero en `0.0000`, para no mostrar `-0.0000`.
- `Programa` configura la consola en UTF-8 dentro de un `try/catch` propio, porque en una consola sin salida real puede fallar.

## Reutilización
`Nodo.cs` y `ListaEnlazada.cs` son los del Programa 1. **Lo único que cambia es la línea del `namespace`**, que pasa de `MediaDesviacion.Dominio` a `RegresionLineal.Dominio`. En el conteo de LOC se reportan como reutilizadas, con 1 línea modificada en cada archivo.

## Orden de escritura (de adentro hacia afuera)
1. Dominio: copiar `Nodo` y `ListaEnlazada` (cambiar el `namespace`) → `ErrorDeRegresionException` → `Modelos` → `ConversorDeNumeros` → `CalculadoraRegresion`
2. Infraestructura: `LectorPares`
3. Presentación: `ConsolaUI`
4. Aplicación: `Programa`

## Regla de la fase
**No compiles ni ejecutes todavía.** Los errores de compilación se registran en la fase siguiente. Si descubres un fallo del diseño mientras escribes, regístralo como defecto inyectado en Diseño y eliminado en Código.
