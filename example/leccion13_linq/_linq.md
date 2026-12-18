# 13. LINQ y lambdas

[Español](_linq.md) · [English](_linq.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

Where, Select, evaluación diferida y ToList.

- La consulta es diferida hasta que ToList la recorre.

## Paso a paso

1. Lee el [archivo fuente](_linq.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 13
```

## Código comentado

```csharp
// La consulta es diferida hasta que ToList la recorre.
var result = Enumerable.Range(1, 5).Where(number => number % 2 == 0).Select(number => number * 3).ToList();
Console.WriteLine(string.Join(", ", result));
if (!result.SequenceEqual(new[] { 6, 12 })) throw new Exception("Unexpected result");
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
