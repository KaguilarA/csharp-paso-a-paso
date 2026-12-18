# 07. Referencias anulables

[Español](_null_safety.md) · [English](_null_safety.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

string?, ?. y ??; el análisis no sustituye validación.

- ?. evita acceder a null; ?? proporciona el valor alternativo.

## Paso a paso

1. Lee el [archivo fuente](_null_safety.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 7
```

## Código comentado

```csharp
string? name = null;
// ?. evita acceder a null; ?? proporciona el valor alternativo.
int length = name?.Length ?? 0;
Console.WriteLine(length);
if (length != 0) throw new Exception("Unexpected length");
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
