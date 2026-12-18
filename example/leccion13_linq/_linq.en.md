# 13. LINQ and lambdas

[Español](_linq.md) · [English](_linq.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

Where, Select, deferred evaluation, and ToList.

- The query is deferred until ToList enumerates it.

## Step by step

1. Read the [source file](_linq.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 13
```

## Commented code

```csharp
// The query is deferred until ToList enumerates it.
var result = Enumerable.Range(1, 5).Where(number => number % 2 == 0).Select(number => number * 3).ToList();
Console.WriteLine(string.Join(", ", result));
if (!result.SequenceEqual(new[] { 6, 12 })) throw new Exception("Unexpected result");
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
