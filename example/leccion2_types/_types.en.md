# 02. Types and conversions

[Español](_types.md) · [English](_types.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

int, double, decimal, bool, and casts.

- decimal uses decimal scaling; the m suffix distinguishes it from double.

## Step by step

1. Read the [source file](_types.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 2
```

## Commented code

```csharp
// decimal uses decimal scaling; the m suffix distinguishes it from double.
int age = 30;
decimal price = 9.5m;
double total = (double)age + 0.5;
bool active = true;
Console.WriteLine($"{price} {total} {active}");
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
