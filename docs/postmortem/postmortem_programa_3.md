# Postmortem — Programa 3: Regresión Lineal y Correlación

**Fecha de cierre:** 29 de noviembre de 2026
**Proceso:** PSP1 (7 fases)
**Lenguaje / Plataforma:** C# (.NET)

## 1. Resumen Ejecutivo

Se completó el desarrollo, verificación y prueba de la aplicación de consola en C# para el cálculo de los parámetros de regresión lineal ($\beta_0$ y $\beta_1$), el coeficiente de correlación ($r$), el coeficiente de determinación ($r^2$) y la predicción de valores dependientes ($y_k$). Se reutilizó exitosamente la estructura de lista enlazada del Programa 1 y se ejecutó la batería completa de pruebas automatizadas con xUnit.

## 2. Registro de Tiempos por Fase

A continuación se consolidan los tiempos planeados frente a los tiempos reales registrados en el ciclo de desarrollo distribuido en las 7 fases del proceso PSP:

| Fase PSP | Plan (min) | Real (min) | Diferencia (min) | % del Tiempo Real |
| --- | ---: | ---: | ---: | ---: |
| 1. Planeación | 35 | 38 | +3 | 12.62 % |
| 2. Diseño | 55 | 62 | +7 | 20.60 % |
| 3. Código | 75 | 68 | -7 | 22.59 % |
| 4. Revisión de código | 20 | 18 | -2 | 5.98 % |
| 5. Compilación | 15 | 11 | -4 | 3.65 % |
| 6. Pruebas | 55 | 67 | +12 | 22.26 % |
| 7. Postmortem | 30 | 37 | +7 | 12.29 % |
| **Subtotal** | **285** | **301** | **+16** | **100.00 %** |
| Contingencia (10 %) | 29 | — | — | — |
| **Total** | **314** | **301** | **-13** | — |

* **Análisis de desviación:** El subtotal real (301 min) superó en 16 minutos al subtotal planeado (285 min), absorbiendo parte de la contingencia prevista (29 min) y cerrando 13 minutos por debajo del total general estimado (314 min). La reutilización de la lista enlazada permitió ahorrar tiempo en Código (-7 min), mientras que Pruebas (+12 min) y Diseño (+7 min) demandaron mayor esfuerzo debido al ajuste de casos parametrizados y a la incidencia inicial de importación de xUnit y runtime de .NET.

## 3. Métricas de Tamaño y Reutilización (PROBE)

* **Código Reutilizado (Base / Reuso):** `Nodo.cs` y `ListaEnlazada.cs` provenientes del Programa 1 suman **49 líneas físicas** en total. Al comparar el origen en `reuso/` contra las copias en `src/Dominio/`, el contenido funcional es idéntico (únicamente se adaptó la declaración de `namespace`).
* **Código Nuevo y Modificado:** Implementación de cálculos estadísticos ($\beta_0, \beta_1, r, r^2$, predicción), validación de entrada, manejo de errores (división por cero, archivos vacíos/inválidos) e interfaz de consola en `src/`.
* **Código de Pruebas:** Suite automatizada en `tests/RegresionLineal.Tests/` cubriendo los escenarios `CP-01` a `CP-37` (39 ejecuciones en total).

*(Nota: Ejecutar `herramientas/medir-loc.ps1` o `herramientas/medir-loc.sh` para anexar el conteo exacto de LOC lógicas/físicas de `src/` al historial acumulado de los 3 programas).*

## 4. Registro de Defectos

| ID | Fase de Inyección | Fase de Remoción | Tipo de Defecto (PSP) | Descripción y Solución Aplicada |
| --- | --- | --- | --- | --- |
| DEF-01 | 3. Código (Pruebas) | 5. Compilación / 6. Pruebas | 20 - Sintaxis / Entorno | La primera compilación del proyecto de pruebas falló por faltar la directiva de importación de xUnit. **Solución:** Se creó `Usings.cs` con `global using Xunit;`. |

* **Defectos en `src/` tras Revisión de Código:** `0` errores y `0` advertencias al ejecutar `dotnet build src`.
* **Incidencia de entorno:** Debido a que el runtime de .NET 8 no estaba instalado localmente, la ejecución de pruebas requirió configurar la variable `DOTNET_ROLL_FORWARD=Major`.

## 5. Resultados de Verificación y Pruebas

* **Compilación (`src`):** Exitosa (`0` errores, `0` advertencias).
* **Ejecución de Pruebas (`tests/RegresionLineal.Tests`):** **39 / 39** ejecuciones aprobadas (`CP-01` a `CP-37`, incluyendo pruebas parametrizadas con `[Theory]` e `[InlineData]`).
* **Conjuntos de datos validados:** `prueba1.txt` a `prueba4.txt` verificados correctamente.

## 6. Propuesta de Mejora del Proceso (PIP)

| ID | Problema Detectado | Propuesta de Mejora | Impacto Esperado |
| --- | --- | --- | --- |
| PIP-01 | Falta de `global using Xunit;` al configurar el proyecto de pruebas unitarias, generando un fallo de compilación inicial. | Incorporar en la **Checklist de Código / Pruebas** la verificación de archivos base del proyecto de test (`Usings.cs` y TargetFramework) antes de ejecutar la primera compilación. | Reducir defectos de tipo Sintaxis/Configuración en fase de Pruebas. |
| PIP-02 | Diferencia entre el `TargetFramework` del proyecto de pruebas (.NET 8) y el SDK/runtime disponible en la máquina. | Validar la versión de SDK/runtime instalada durante la fase de **Planeación** o documentar el uso de `DOTNET_ROLL_FORWARD=Major` en la guía de ejecución. | Evitar interrupciones de entorno al iniciar las pruebas automatizadas. |

## 7. Checklist de Cierre de Repositorio

* [x] Documentación de Planeación y estándares en `docs/planeacion/`
* [x] 4 documentos de Diseño en `docs/diseno/`
* [x] Código fuente en `src/` y 2 documentos de trazabilidad/checklist en `docs/codigo/`
* [x] Proyecto de pruebas en `tests/RegresionLineal.Tests/` y documentación en `docs/pruebas/`
* [ ] Registrar métricas finales en PSP Tracker
* [ ] Realizar commits ordenados por fase en Git y cerrar con el commit `postmortem:`