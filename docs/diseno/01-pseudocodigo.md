# Pseudocódigo — Programa 3: Regresión lineal y correlación

Reutiliza `Nodo` y `ListaEnlazada` del Programa 1 **sin cambiar su lógica**. Los pares se guardan en **dos listas** del mismo tamaño: una con los x y otra con los y, en el mismo orden. Los acumuladores son siempre `double`.

## Estructuras de datos

```
ParesDeDatos        (X : ListaEnlazada, Y : ListaEnlazada)
Sumas               (N, SumaX, SumaY, SumaXY, SumaX2, SumaY2, VariaX, VariaY)
ResultadoRegresion  (N, Xk, Beta0, Beta1, R, R2, Yk)
```

## Dominio: conversión de números

```
Convertir(texto, descripcion):
    SI no se puede convertir texto a número (cultura invariante, punto decimal)
        O el valor no es finito
        ENTONCES error "<descripcion> no es un número: <texto>"
    RETORNAR valor
```

## Dominio: cálculo

```
Calcular(listaX, listaY, xk):
    SI listaX.Cantidad != listaY.Cantidad ENTONCES error "las listas no tienen el mismo tamaño"
    SI listaX.Cantidad < 3 ENTONCES error "se necesitan al menos 3 pares"

    sumas = Acumular(listaX, listaY)
    SI no sumas.VariaX ENTONCES error "todos los valores de x son iguales"
    SI no sumas.VariaY ENTONCES error "todos los valores de y son iguales"

    n = sumas.N
    mediaX = sumas.SumaX / n
    mediaY = sumas.SumaY / n

    denominador = sumas.SumaX2 - n * mediaX * mediaX
    SI denominador <= 0 ENTONCES error "no se puede calcular la pendiente"
    beta1 = (sumas.SumaXY - n * mediaX * mediaY) / denominador
    beta0 = mediaY - beta1 * mediaX

    radicando = (n * sumas.SumaX2 - sumas.SumaX^2) * (n * sumas.SumaY2 - sumas.SumaY^2)
    SI radicando <= 0 ENTONCES error "no se puede calcular el coeficiente de correlación"
    r = (n * sumas.SumaXY - sumas.SumaX * sumas.SumaY) / raizCuadrada(radicando)
    r2 = r * r
    yk = beta0 + beta1 * xk

    RETORNAR ResultadoRegresion(n, xk, beta0, beta1, r, r2, yk)
```

```
Acumular(listaX, listaY):               // una sola pasada por las dos listas a la vez
    n = 0; sumaX = 0.0; sumaY = 0.0; sumaXY = 0.0; sumaX2 = 0.0; sumaY2 = 0.0
    variaX = falso; variaY = falso
    recorrer listaX y listaY en paralelo
        PARA CADA (x, y)
            SI n == 0 ENTONCES primerX = x; primerY = y
            SINO
                SI x != primerX ENTONCES variaX = verdadero
                SI y != primerY ENTONCES variaY = verdadero
            n = n + 1
            sumaX = sumaX + x;  sumaY = sumaY + y
            sumaXY = sumaXY + x * y
            sumaX2 = sumaX2 + x * x;  sumaY2 = sumaY2 + y * y
    RETORNAR Sumas(n, sumaX, sumaY, sumaXY, sumaX2, sumaY2, variaX, variaY)
```

Se detecta "todos iguales" comparando con el primer valor, no mirando si una resta da cero, porque con decimales la resta puede dar un valor minúsculo distinto de cero por redondeo.

## Infraestructura: lectura del archivo

```
LeerPares(ruta):
    SI no existe el archivo ENTONCES error "archivo no encontrado: <ruta>"
    listaX = ListaEnlazada nueva;  listaY = ListaEnlazada nueva
    numeroLinea = 0
    PARA CADA linea EN archivo
        numeroLinea = numeroLinea + 1
        linea = recortar espacios
        SI linea está vacía ENTONCES continuar
        partes = dividir linea por ","
        SI cantidad de partes != 2 ENTONCES error "línea <numeroLinea> no tiene el formato x,y: <linea>"
        x = Convertir(partes[0] recortada, "línea <numeroLinea>, x")
        y = Convertir(partes[1] recortada, "línea <numeroLinea>, y")
        listaX.Agregar(x);  listaY.Agregar(y)
    SI listaX.Cantidad == 0 ENTONCES error "el archivo no contiene datos"
    RETORNAR ParesDeDatos(listaX, listaY)
```

## Aplicación y presentación

```
Principal(argumentos):
    ruta = argumentos[0], o pedirla por consola si falta
    textoXk = argumentos[1], o pedirlo por consola si falta
    INTENTAR
        pares = LeerPares(ruta)
        xk = Convertir(textoXk, "xk")
        resultado = Calcular(pares.X, pares.Y, xk)
        mostrar n, xk, β0, β1, r, r² y yk con 4 decimales (cultura invariante)
        terminar con código 0
    SI ocurre un error esperado ENTONCES mostrar "Error: <mensaje>"; terminar con código 1
```

## Decisiones de diseño (confírmalas con tus requisitos)

- Se usan **dos listas** (P4). La clase `ListaEnlazada` no se toca.
- El mínimo es de **3 pares** (P3) y la salida muestra **4 decimales** (P5).
- Si todos los x (o todos los y) son iguales, es un error (P6).
- Las líneas en blanco del archivo se ignoran.
- La consola se configura en UTF-8 para mostrar `β` y `²`.

## Límites conocidos
Si los valores son enormes y casi iguales entre sí, la fórmula pierde precisión por el redondeo de `double`. Este programa no lo trata: se asume un rango de valores razonable.
