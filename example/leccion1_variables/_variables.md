# 01. Variables y constantes

[Español](_variables.md) · [English](_variables.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

var infiere un tipo estático; const y reasignación.

- var no significa tipo dinámico: count es int.

## Paso a paso

1. Lee el [archivo fuente](_variables.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 1
```

## Código comentado

```csharp
// var no significa tipo dinámico: count es int.
var count = 1;
count += 1;
const string language = "C#";
Console.WriteLine($"{language} count={count}");
if (count != 2) throw new Exception("Unexpected count");
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
