# 14. Recursos y using

[Español](_resources.md) · [English](_resources.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

IDisposable, using y diferencia con GC.

- using llama a Dispose al terminar el alcance, incluso ante una excepción.
- El GC recupera memoria administrada; no garantiza cierre oportuno de recursos.

## Paso a paso

1. Lee el [archivo fuente](_resources.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 14
```

## Código comentado

```csharp
// using llama a Dispose al terminar el alcance, incluso ante una excepción.
using var reader = new StringReader("C#");
Console.WriteLine(reader.ReadToEnd());
// El GC recupera memoria administrada; no garantiza cierre oportuno de recursos.
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
