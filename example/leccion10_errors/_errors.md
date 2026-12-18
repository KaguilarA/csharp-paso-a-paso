# 10. Excepciones y validación

[Español](_errors.md) · [English](_errors.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

TryParse, throw, try y catch.

- TryParse evita usar excepciones para un fallo habitual de conversión.

## Paso a paso

1. Lee el [archivo fuente](_errors.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 10
```

## Código comentado

```csharp
static int Positive(string text) {
    if (!int.TryParse(text, out int value) || value <= 0) throw new ArgumentException("Expected positive integer");
    return value;
}
// TryParse evita usar excepciones para un fallo habitual de conversión.
Console.WriteLine(Positive("42"));
try { Positive("-1"); } catch (ArgumentException error) { Console.WriteLine(error.Message); }
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
