# Traza de escritorio — Programa 3

**Hazla tú primero a mano** (calculadora o papel) con `datos/prueba1.txt` y xk = 386, siguiendo el pseudocódigo. Después compara con esta tabla. Cada diferencia es un defecto de diseño: regístralo en el momento.

## Paso 1: acumular (prueba 1)

| i | x | y | x·y | x² | y² |
|---|---|---|---|---|---|
| 1 | 130 | 186 | 24 180 | 16 900 | 34 596 |
| 2 | 650 | 699 | 454 350 | 422 500 | 488 601 |
| 3 | 99 | 132 | 13 068 | 9 801 | 17 424 |
| 4 | 150 | 272 | 40 800 | 22 500 | 73 984 |
| 5 | 128 | 291 | 37 248 | 16 384 | 84 681 |
| 6 | 302 | 331 | 99 962 | 91 204 | 109 561 |
| 7 | 95 | 199 | 18 905 | 9 025 | 39 601 |
| 8 | 945 | 1890 | 1 786 050 | 893 025 | 3 572 100 |
| 9 | 368 | 788 | 289 984 | 135 424 | 620 944 |
| 10 | 961 | 1601 | 1 538 561 | 923 521 | 2 563 201 |
| **Σ** | **3828** | **6389** | **4 303 108** | **2 540 284** | **7 604 693** |

n = 10; VariaX = verdadero; VariaY = verdadero.

## Paso 2: pendiente e intercepto

- x̄ = 3828 / 10 = **382.8**; ȳ = 6389 / 10 = **638.9**
- denominador = 2 540 284 − 10 · 382.8² = 2 540 284 − 1 465 358.4 = **1 074 925.6**
- numerador = 4 303 108 − 10 · 382.8 · 638.9 = 4 303 108 − 2 445 709.2 = **1 857 398.8**
- β1 = 1 857 398.8 / 1 074 925.6 = **1.7279**
- β0 = 638.9 − β1 · 382.8 = **−22.5525** (usa β1 sin redondear: con 1.7279 te da −22.5524)

## Paso 3: correlación

- n·Σxy − Σx·Σy = 43 031 080 − 24 457 092 = **18 573 988**
- n·Σx² − (Σx)² = 25 402 840 − 14 653 584 = **10 749 256**
- n·Σy² − (Σy)² = 76 046 930 − 40 819 321 = **35 227 609**
- raíz del producto = √(10 749 256 · 35 227 609) = **19 459 460.10**
- r = 18 573 988 / 19 459 460.10 = **0.9545**
- r² = **0.9111**

## Paso 4: predicción
yk = −22.5525 + 1.7279 · 386 = **644.4294**

Coincide con `requisitos.md`. Comprobación independiente con desviaciones (Sxy / Sxx = 1 857 398.8 / 1 074 925.6) da el mismo β1.

## Casos pequeños para trazar también

| Datos (x,y) | xk | Resultado esperado |
|---|---|---|
| (1,2), (2,4), (3,6) | 4 | β0 = 0; β1 = 2; r = 1; r² = 1; yk = 8 |
| (1,6), (2,4), (3,2) | 4 | β0 = 8; β1 = −2; r = −1; r² = 1; yk = 0 |
| (1,2), (2,4), (3,5), (4,9) | 4 | Σx=10, Σy=20, Σxy=61, Σx²=30, Σy²=126; β1 = 2.2; β0 = −0.5; r = 0.9648; r² = 0.9308; yk = 8.3 |
| (1,2), (2,4) | 4 | Error: se necesitan al menos 3 pares |
| (5,1), (5,2), (5,3) | 4 | Error: todos los valores de x son iguales |
| (1,7), (2,7), (3,7) | 4 | Error: todos los valores de y son iguales |
| línea `1;2` | — | Error: línea 1 no tiene el formato x,y |
| `xk = abc` | — | Error: xk no es un número |

El caso de 4 pares es el más fácil de hacer completo a mano.
