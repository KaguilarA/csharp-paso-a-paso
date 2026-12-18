# 14. Resources and using

[Español](_resources.md) · [English](_resources.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

IDisposable, using, and the difference from GC.

- using calls Dispose when the scope ends, even after an exception.
- GC reclaims managed memory; it does not guarantee timely resource closure.

## Step by step

1. Read the [source file](_resources.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 14
```

## Commented code

```csharp
// using calls Dispose when the scope ends, even after an exception.
using var reader = new StringReader("C#");
Console.WriteLine(reader.ReadToEnd());
// GC reclaims managed memory; it does not guarantee timely resource closure.
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
