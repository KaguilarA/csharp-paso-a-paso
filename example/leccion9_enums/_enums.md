# 09. Enums y patrones

[Español](_enums.md) · [English](_enums.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

Estados con enum y pattern matching.

- El patrón _ cubre valores no nombrados que un enum también puede contener.

## Paso a paso

1. Lee el [archivo fuente](_enums.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 9
```

## Código comentado

```csharp
State state = State.Pending;
// El patrón _ cubre valores no nombrados que un enum también puede contener.
string description = state switch { State.Pending => "pending", State.Done => "done", _ => "unknown" };
Console.WriteLine(description);
enum State { Pending, Done }
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
