# 12. Generics

[Español](_generics.md) · [English](_generics.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

T, reuse, and preserving types.

- T preserves the type without converting every value to object.

## Step by step

1. Read the [source file](_generics.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 12
```

## Commented code

```csharp
// T preserves the type without converting every value to object.
static T Identity<T>(T value) => value;
Console.WriteLine(Identity(42));
Console.WriteLine(Identity("C#"));
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
