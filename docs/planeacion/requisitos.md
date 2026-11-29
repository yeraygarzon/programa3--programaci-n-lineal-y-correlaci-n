# Requisitos — Programa 3: Regresión lineal y correlación

## 1. Fórmulas

Con `n` pares (xᵢ, yᵢ):

- β1 = (Σxy − n·x̄·ȳ) / (Σx² − n·x̄²)
- β0 = ȳ − β1·x̄
- r = (n·Σxy − Σx·Σy) / √( [n·Σx² − (Σx)²] · [n·Σy² − (Σy)²] )
- r² = r · r
- yk = β0 + β1·xk

## 2. Preguntas del enunciado (con propuesta de respuesta)

| # | Pregunta | Propuesta | Confirmada |
|---|---|---|---|
| P1 | ¿Formato del archivo de datos? | Un par por línea, `x,y`, con punto decimal | ☐ |
| P2 | ¿Cómo se da el valor xk a predecir? | Segundo argumento; si falta, se pide por consola | ☐ |
| P3 | ¿Cuántos pares como mínimo? | 3 | ☐ |
| P4 | ¿Cómo se guardan los pares en la lista enlazada? | Dos listas del Programa 1: una para x y otra para y, en el mismo orden | ☐ |
| P5 | ¿Cuántos decimales se muestran? | 4 | ☐ |
| P6 | ¿Qué pasa si todos los x son iguales, o todos los y? | Error con mensaje claro (la pendiente o r no están definidas) | ☐ |
| P7 | ¿Qué cuenta como código reutilizado? | `Nodo.cs` y `ListaEnlazada.cs`, copiados con un solo cambio: la línea del `namespace` | ☐ |

## 3. Requisitos funcionales

| ID | Requisito | Criterio de aceptación |
|---|---|---|
| RF-01 | Leer los pares (x, y) de un archivo de texto | Con `datos/prueba1.txt` se leen 10 pares |
| RF-02 | Recibir xk por argumento o por consola | `dotnet run --project src -- datos/prueba1.txt 386` no pide más datos |
| RF-03 | Guardar los datos en la lista enlazada del Programa 1 (una lista para x y otra para y) | No se usa `List<T>` ni arreglos para guardar los datos |
| RF-04 | Calcular β1 y β0 | Prueba 1: β1 = 1.7279; β0 = −22.5525 |
| RF-05 | Calcular r y r² | Prueba 1: r = 0.9545; r² = 0.9111 |
| RF-06 | Calcular la predicción yk = β0 + β1·xk | Prueba 1 con xk = 386: yk = 644.4294 |
| RF-07 | Mostrar n, xk, β0, β1, r, r² y yk con 4 decimales | La salida incluye las siete magnitudes |
| RF-08 | Informar errores: archivo inexistente o vacío, línea inválida (con su número), menos de 3 pares, xk inválido, x todos iguales, y todos iguales | Cada caso muestra `Error:` con su causa y devuelve código 1 |

## 4. Requisitos no funcionales

| ID | Requisito | Criterio de aceptación |
|---|---|---|
| RNF-01 | Rendimiento | 100 000 pares se leen y calculan en menos de 1 s |
| RNF-02 | Exactitud | Los resultados coinciden con la tabla de la sección 5 a 4 decimales |
| RNF-03 | Cultura invariante al leer y mostrar números | Funciona igual con la cultura es-CO |
| RNF-04 | El cálculo no depende de la consola ni de archivos (capa Dominio) | Se prueba con listas en memoria |
| RNF-05 | Acumuladores `double` | Ninguna suma usa `int` |
| RNF-06 | Cumple los estándares de codificación y de conteo de LOC | 0 errores y 0 advertencias; LOC medidas con tu contador |
| RNF-07 | La lista enlazada se reutiliza sin cambios de lógica | Solo cambia la línea del `namespace` |

## 5. Resultados esperados (xk = 386)

Datos del Assignment Kit del SEI. Los calculé y los comparé con los valores publicados del kit.

| Prueba | Archivo | x | y | β0 | β1 | r | r² | yk |
|---|---|---|---|---|---|---|---|---|
| 1 | `prueba1.txt` | tamaño proxy estimado | tamaño real añadido y modificado | −22.5525 | 1.7279 | 0.9545 | 0.9111 | 644.4294 |
| 2 | `prueba2.txt` | tamaño proxy estimado | horas reales | −4.0389 | 0.1681 | 0.9333 | 0.8711 | 60.8580 |
| 3 | `prueba3.txt` | tamaño planeado añadido y modificado | tamaño real añadido y modificado | −23.9239 | 1.4310 | 0.9631 | 0.9276 | 528.4294 |
| 4 | `prueba4.txt` | tamaño planeado añadido y modificado | horas reales | −4.6037 | 0.1402 | 0.9480 | 0.8988 | 49.4994 |

Si tu Assignment Kit trae otros datos o valores, cambia los archivos de `datos/` y esta tabla.
