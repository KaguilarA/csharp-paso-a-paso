# 15. Async y await

[Español](_async.md) · [English](_async.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

Task, await y composición asíncrona sin prometer paralelismo.

- await no implica crear un thread; aquí simulamos una espera asíncrona breve.

## Paso a paso

1. Lee el [archivo fuente](_async.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 15
```

## Código comentado

```csharp
// await no implica crear un thread; aquí simulamos una espera asíncrona breve.
static async Task<int> AnswerAsync() { await Task.Delay(1); return 42; }
int result = await AnswerAsync();
Console.WriteLine(result);
if (result != 42) throw new Exception("Unexpected result");
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
