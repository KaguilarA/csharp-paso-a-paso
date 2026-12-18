# 05. Colecciones

[Español](_collections.md) · [English](_collections.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

List, Dictionary y búsqueda segura.

- TryGetValue distingue una clave ausente de un valor cero.

## Paso a paso

1. Lee el [archivo fuente](_collections.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 5
```

## Código comentado

```csharp
var topics = new List<string> { "C#" };
topics.Add("SQL");
var counts = new Dictionary<string, int> { ["C#"] = 1 };
// TryGetValue distingue una clave ausente de un valor cero.
bool found = counts.TryGetValue("SQL", out int value);
Console.WriteLine($"{topics.Count} {found} {value}");
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
