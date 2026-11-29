# Cómo hacer la fase 5 (Pruebas) — Programa 3

1. Inicia el cronómetro de **Pruebas**.
2. Revisa `casos-de-prueba.md` contra tus requisitos y tus decisiones P1 a P7. Diseñar los casos es parte de esta fase.
3. Escribe el proyecto de pruebas en `tests/RegresionLineal.Tests/`. Necesita que existan los archivos `datos/prueba1.txt` a `prueba4.txt` en la raíz del proyecto.
4. Ejecuta: `dotnet test tests/RegresionLineal.Tests`
5. Anota en la tabla de ejecuciones cuántas pasaron y cuántas fallaron.
6. Por cada **causa** de falla, registra un defecto en PSP Tracker (inyección: la fase donde lo cometiste, normalmente Código; eliminación: Pruebas; tipo por causa; tiempo de corrección).
7. Corrige un defecto a la vez y vuelve a ejecutar, hasta que todo pase.
8. Detén el cronómetro y haz el commit: `pruebas: casos CP-01 a CP-37 pasando`.

## Reglas
- Varias pruebas que fallan por la misma causa son **un** defecto.
- Si la corrección de un defecto crea otro, es un defecto nuevo, con **Fix Ref** al anterior.
- **No cambies el resultado esperado** para que una prueba pase. Primero decide quién está mal: el código, la prueba o el diseño. Un error en el código de prueba también es un defecto.
- Si descubres un error de diseño, sigues en Pruebas: defecto inyectado en Diseño y eliminado en Pruebas.
- No mezcles fases: no reinicies los cronómetros de Código ni de Diseño.
- Si todo pasa a la primera, registras 0 defectos de esta fase.

## Dónde esperar fallas
- Los casos de cálculo (CP-01 a CP-12): una fórmula mal copiada o un acumulador `int` dan valores cercanos pero distintos.
- La lectura (CP-21 a CP-29): el separador, los espacios y la cultura.
- La salida (CP-31, CP-36 y CP-37): decimales, signo del cero y caracteres `β` y `²`.
- Si falla algo en el código de la lista enlazada reutilizada, recuerda que es el del Programa 1: el defecto se registra en la fase donde lo cometiste, que puede ser de aquel programa.
