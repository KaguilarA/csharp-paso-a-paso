# 08. Records y modelos

[Español](_data_models.md) · [English](_data_models.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

record, propiedades y copia con with.

- with crea una copia superficial del record con una propiedad diferente.

## Paso a paso

1. Lee el [archivo fuente](_data_models.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 8
```

## Código comentado

```csharp
var pending = new TaskItem("Learn C#", false);
// with crea una copia superficial del record con una propiedad diferente.
var done = pending with { Completed = true };
Console.WriteLine(done);
if (pending.Completed || !done.Completed) throw new Exception("Unexpected state");
record TaskItem(string Title, bool Completed);
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
