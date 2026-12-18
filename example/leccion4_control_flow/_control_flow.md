# 04. Condiciones y bucles

[Español](_control_flow.md) · [English](_control_flow.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

for, if y switch expression.

- Una expresión switch devuelve un valor y debe cubrir los casos posibles.

## Paso a paso

1. Lee el [archivo fuente](_control_flow.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 4
```

## Código comentado

```csharp
int total = 0;
for (int number = 1; number <= 5; number++) total += number;
// Una expresión switch devuelve un valor y debe cubrir los casos posibles.
string label = total switch { 15 => "expected", _ => "other" };
Console.WriteLine($"{total} {label}");
if (total != 15) throw new Exception("Unexpected total");
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
