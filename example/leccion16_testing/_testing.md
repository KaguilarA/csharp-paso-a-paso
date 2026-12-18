# 16. Pruebas y casos límite

[Español](_testing.md) · [English](_testing.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

Validación de expectativas activa en Release.

- Una excepción ante una expectativa incumplida hace fallar el proceso también en Release.

## Paso a paso

1. Lee el [archivo fuente](_testing.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 16
```

## Código comentado

```csharp
static bool ValidTitle(string title) => !string.IsNullOrWhiteSpace(title);
// Una excepción ante una expectativa incumplida hace fallar el proceso también en Release.
foreach (var (input, expected) in new[] { ("C#", true), ("", false), ("   ", false) }) {
    if (ValidTitle(input) != expected) throw new Exception($"Failed: {input}");
}
Console.WriteLine("Tests passed / Pruebas correctas");
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
