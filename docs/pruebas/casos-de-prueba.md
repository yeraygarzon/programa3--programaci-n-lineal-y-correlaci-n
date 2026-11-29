# Casos de prueba — Programa 3 (Regresión lineal y correlación)

Verifica que cada caso cubra un requisito de tu `requisitos.md`. Si tus decisiones P1 a P7 son distintas (otro formato de archivo, otro mínimo de pares), cambia los casos afectados, no el requisito.

Los resultados de los casos 1 a 4 son los del Assignment Kit; los calculé y los comparé con los valores publicados. Los de los casos 5 a 7 y 11 a 12 se calcularon a mano y con un script aparte, y coinciden. La comparación es a 4 decimales.

| ID | Requisito | Qué verifica | Entrada | Resultado esperado |
|---|---|---|---|---|
| CP-01 | RF-04 RF-05 RF-06 | Prueba 1 del kit (tamaño proxy vs tamaño real) | `datos/prueba1.txt`, xk = 386 | β0 −22.5525; β1 1.7279; r 0.9545; r² 0.9111; yk 644.4294 |
| CP-02 | RF-04 RF-05 RF-06 | Prueba 2 (tamaño proxy vs horas) | `datos/prueba2.txt`, xk = 386 | β0 −4.0389; β1 0.1681; r 0.9333; r² 0.8711; yk 60.8580 |
| CP-03 | RF-04 RF-05 RF-06 | Prueba 3 (tamaño planeado vs tamaño real) | `datos/prueba3.txt`, xk = 386 | β0 −23.9239; β1 1.4310; r 0.9631; r² 0.9276; yk 528.4294 |
| CP-04 | RF-04 RF-05 RF-06 | Prueba 4 (tamaño planeado vs horas) | `datos/prueba4.txt`, xk = 386 | β0 −4.6037; β1 0.1402; r 0.9480; r² 0.8988; yk 49.4994 |
| CP-05 | RF-04 RF-05 | Recta perfecta creciente | (1,2), (2,4), (3,6); xk = 4 | β0 0; β1 2; r 1; r² 1; yk 8 |
| CP-06 | RF-04 RF-05 | Recta perfecta decreciente | (1,6), (2,4), (3,2); xk = 4 | β0 8; β1 −2; r −1; r² 1; yk 0 |
| CP-07 | RF-04 RF-05 | Cuatro pares, calculado a mano | (1,2), (2,4), (3,5), (4,9); xk = 4 | β0 −0.5; β1 2.2; r 0.9648; r² 0.9308; yk 8.3 |
| CP-08 | RF-07 | El resultado reporta n y xk | `prueba1.txt`, xk = 386 | n = 10; xk = 386 |
| CP-09 | RF-06 | Con xk = 0 la predicción es β0 | `prueba1.txt`, xk = 0 | yk igual a β0 |
| CP-10 | RF-05 | r² es r por r | `prueba1.txt` | r² = r · r |
| CP-11 | RF-04 | El orden de los pares no cambia el resultado | `prueba1` con los pares mezclados | Mismos β0, β1, r y yk (6 decimales) |
| CP-12 | RF-04 | Escalar y por 2 | `prueba1` con y × 2 | β0, β1 y yk se duplican; r no cambia |
| CP-13 | RF-08 P3 | Menos de 3 pares | 0 pares; 2 pares | Error `al menos 3 pares` (ambos) |
| CP-14 | RF-08 P6 | Todos los x iguales | x = 5, 5, 5 | Error `todos los valores de x son iguales` |
| CP-15 | RF-08 P6 | Todos los y iguales | y = 7, 7, 7 | Error `todos los valores de y son iguales` |
| CP-16 | RF-08 P6 | Todos los x iguales, con decimales | x = 0.1, 0.1, 0.1 | Error de x iguales (sin falso positivo por redondeo) |
| CP-17 | RF-03 | Listas de distinto tamaño | 3 valores de x y 2 de y | Error `mismo tamaño` |
| CP-18 | RNF-03 | Convertir con punto decimal y cultura es-CO | `15.5` | 15.5 (no 155) |
| CP-19 | RF-08 | Texto no numérico indica la descripción | `abc`, descripción `línea 2, x` | `línea 2, x no es un número: abc` |
| CP-20 | RF-08 | Valores no finitos | `NaN`, `Infinity`, `-Infinity` | Error en los tres |
| CP-21 | RF-01 RF-03 | Leer un archivo válido | `prueba1.txt` | 10 pares en cada lista; primero 130,186; último 961,1601 |
| CP-22 | RF-08 | Archivo inexistente | ruta que no existe | Error `no encontrado` |
| CP-23 | RF-08 | Archivo vacío o en blanco | sin líneas; líneas en blanco | Error `no contiene datos` (ambos) |
| CP-24 | RF-08 P1 | Separador incorrecto | `1;2` | Error `línea 1 no tiene el formato x,y` |
| CP-25 | RF-08 P1 | Tres campos | `1,2,3` | Error `línea 1 no tiene el formato x,y` |
| CP-26 | RF-08 | Valor no numérico indica línea y columna | `1,2` y `3,abc` | `línea 2, y no es un número: abc` |
| CP-27 | RF-01 | Líneas en blanco se ignoran | `1,2`, vacía, espacios, `3,4` | 2 pares |
| CP-28 | RF-01 | Espacios alrededor de los valores | `  3 , 4  ` | x = 3; y = 4 |
| CP-29 | RNF-03 | Archivo con punto decimal y cultura es-CO | `1.5,2.5` | x = 1.5; y = 2.5 |
| CP-30 | RNF-01 | Rendimiento con 100 000 pares | y = 3x + 1 + (x mod 7) | n = 100 000; β1 cerca de 3; r > 0.99; en menos de 1 s |
| CP-31 | RF-01 a RF-07 | Programa completo, datos válidos | `prueba1.txt` y 386 | Código 0; las siete líneas de salida |
| CP-32 | RF-08 | Programa completo, archivo inexistente | ruta que no existe | Código 1; mensaje que empieza con `Error:` |
| CP-33 | RF-08 | Programa completo, xk inválido | `prueba1.txt` y `abc` | Código 1; `xk no es un número: abc` |
| CP-34 | RF-08 | Programa completo, archivo vacío | archivo sin líneas | Código 1; mensaje que empieza con `Error:` |
| CP-35 | RF-08 | Programa completo, menos de 3 pares | (1,2), (3,4) | Código 1; `al menos 3 pares` |
| CP-36 | RF-07 | No se muestra `-0.0000` | (1,0.7), (2,1.4), (3,2.0999999999999996); xk = 1 | Código 0; `β0 = 0.0000` |
| CP-37 | RNF-03 | La salida no depende de la cultura | `prueba1.txt` con cultura invariante y es-CO | Salidas idénticas |

Cada fila de `ConocidosDelKit` (CP-01 a CP-04) es un caso distinto.

## Registro de ejecuciones
Una fila por cada `dotnet test`.

| # | Hora | Pasaron | Fallaron | Defectos registrados |
|---|---|---|---|---|
| 1 | | | | |
