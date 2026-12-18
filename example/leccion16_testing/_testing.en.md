# 16. Tests and boundary cases

[Español](_testing.md) · [English](_testing.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

Expectation checks active in Release builds.

- Throwing on an unmet expectation fails the process in Release too.

## Step by step

1. Read the [source file](_testing.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 16
```

## Commented code

```csharp
static bool ValidTitle(string title) => !string.IsNullOrWhiteSpace(title);
// Throwing on an unmet expectation fails the process in Release too.
foreach (var (input, expected) in new[] { ("C#", true), ("", false), ("   ", false) }) {
    if (ValidTitle(input) != expected) throw new Exception($"Failed: {input}");
}
Console.WriteLine("Tests passed / Pruebas correctas");
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
