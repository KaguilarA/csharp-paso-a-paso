# 11. Interfaces

[Español](_interfaces.md) · [English](_interfaces.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

Contratos y polimorfismo sin exigir una clase base.

- El contrato se implementa explícitamente al declarar la clase.

## Paso a paso

1. Lee el [archivo fuente](_interfaces.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 11
```

## Código comentado

```csharp
ISummary item = new Lesson("Interfaces");
Console.WriteLine(item.Summary());
// El contrato se implementa explícitamente al declarar la clase.
interface ISummary { string Summary(); }
class Lesson(string title) : ISummary { public string Summary() => $"Lesson: {title}"; }
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
