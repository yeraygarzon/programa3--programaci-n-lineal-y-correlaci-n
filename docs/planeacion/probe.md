# Estimación con PROBE — Programa 3

PROBE estima tamaño y tiempo usando **tus datos históricos**. Aquí se explica qué puedes usar con lo que tienes y cómo llenar la hoja.

## 1. Tus datos históricos
Llena una fila por programa terminado (tomada de tus Postmortem).

| Programa | Tamaño proxy estimado (E) | Tamaño planeado añadido y modificado (P) | Tamaño real añadido y modificado (A) | Horas reales |
|---|---|---|---|---|
| Programa 1 | | | | |
| Programa 2 | | | | |

## 2. ¿Qué método puedes usar?
- La regresión de PROBE (usar E o P contra el tamaño real, o contra las horas) necesita **al menos 3 programas** históricos, con una correlación de **r ≥ 0.7**.
- Con 2 programas todavía no se puede aplicar la regresión. Usa el método de respaldo de tu guía: tu propio juicio por partes, ajustado con tu productividad histórica (LOC/h) de los Programas 1 y 2.
- Este programa es justamente la herramienta que calcula esa regresión. Cuando lo termines, podrás aplicar PROBE completo en los siguientes programas.

## 3. Tamaño por partes (proxies)

| Parte | Tipo | LOC nuevas estimadas | Reutilizadas |
|---|---|---|---|
| `Nodo` y `ListaEnlazada` | Datos | — | 41 |
| Cálculo de la regresión | Cálculo | 55 | |
| Lector de pares | Entrada y salida | 45 | |
| Consola | Entrada y salida | 40 | |
| Programa (flujo principal) | Control | 30 | |
| Modelos y excepción | Datos | 20 | |
| **Total** | | **190** | **41** |

Las 41 LOC reutilizadas son las medidas con el contador del Programa 2 sobre mi versión de las dos clases. Mide las tuyas.
Los 190 son una **referencia**: ajústalos con tu criterio y tus datos.

## 4. Tiempo estimado

Tiempo total = LOC nuevas estimadas / productividad histórica (LOC/h)

Productividad histórica: ______ LOC/h (de tus Programas 1 y 2)
Tiempo total estimado: ______ min
Distribúyelo por fases con los porcentajes de tus programas anteriores.

## 5. Después de terminar (Postmortem)
Anota el tamaño y el tiempo reales. Con eso tendrás 3 programas en tu historial y ya podrás probar la regresión de PROBE.
