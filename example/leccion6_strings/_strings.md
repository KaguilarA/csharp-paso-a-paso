# 06. Texto y Unicode

[Español](_strings.md) · [English](_strings.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

string inmutable, UTF-16, UTF-8 e interpolación.

- Length cuenta unidades UTF-16, no grafemas; UTF8.GetByteCount mide bytes.

## Paso a paso

1. Lee el [archivo fuente](_strings.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 6
```

## Código comentado

```csharp
using System.Text;
string text = "café";
// Length cuenta unidades UTF-16, no grafemas; UTF8.GetByteCount mide bytes.
Console.WriteLine($"{text.Length} {Encoding.UTF8.GetByteCount(text)}");
if (text.Length != 4) throw new Exception("Unexpected length");
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
