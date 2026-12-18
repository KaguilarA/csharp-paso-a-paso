# 02. Tipos y conversiones

[Español](_types.md) · [English](_types.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

int, double, decimal, bool y casts.

- decimal usa escala decimal; el sufijo m distingue el literal de double.

## Paso a paso

1. Lee el [archivo fuente](_types.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 2
```

## Código comentado

```csharp
// decimal usa escala decimal; el sufijo m distingue el literal de double.
int age = 30;
decimal price = 9.5m;
double total = (double)age + 0.5;
bool active = true;
Console.WriteLine($"{price} {total} {active}");
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
