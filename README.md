# Contador de Positivos, Negativos y Ceros en C#

## Descripción

Este programa de consola en C# solicita al usuario ingresar **10 números enteros** y determina cuántos de ellos son:

* Positivos
* Negativos
* Ceros

---

## Objetivo

Practicar conceptos fundamentales:

* Ciclos (`for`)
* Estructuras condicionales (`if - else`)
* Contadores
* Validación de entrada

---

## Tecnologías usadas

* C#
* .NET (Aplicación de consola)

---

## Funcionamiento

1. El programa solicita al usuario 10 números.
2. Cada número es validado usando `int.TryParse`.
3. Se clasifica cada número:

   * Mayor que 0 → positivo
   * Menor que 0 → negativo
   * Igual a 0 → cero
4. Se incrementa el contador correspondiente.
5. Al final, se muestran los resultados.

---

## Ejemplo de ejecución

```id="z1x9qp"
Ingrese el número 1: 5
Ingrese el número 2: -2
Ingrese el número 3: 0
...
Ingrese el número 10: 8
```

### Salida

```id="7md2kl"
Resultados:
Positivos: 6
Negativos: 3
Ceros: 1
```

---

## Conceptos clave

### Ciclo `for`

Permite repetir la solicitud de datos un número fijo de veces (10).

### Condicionales `if - else`

Se utilizan para clasificar cada número:

```id="j5p8ds"
if (numero > 0)
{
    positivos++;
}
else if (numero < 0)
{
    negativos++;
}
else
{
    ceros++;
}
```

### Contadores

Variables que acumulan la cantidad de cada tipo de número.

### Validación de datos

Se usa `int.TryParse()` para evitar errores si el usuario ingresa texto.

---

## Posibles mejoras

* Permitir al usuario elegir la cantidad de números
* Calcular promedio de cada grupo
* Mostrar los números ingresados

---

## Autor 

Felipe Corredor 

---

## Conclusión

Este ejercicio permite entender cómo clasificar datos usando condiciones y cómo llevar conteos utilizando variables acumuladoras.

