# 05. Collections

[Español](_collections.md) · [English](_collections.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

List, Dictionary, and safe lookups.

- TryGetValue distinguishes a missing key from a zero value.

## Step by step

1. Read the [source file](_collections.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 5
```

## Commented code

```csharp
var topics = new List<string> { "C#" };
topics.Add("SQL");
var counts = new Dictionary<string, int> { ["C#"] = 1 };
// TryGetValue distinguishes a missing key from a zero value.
bool found = counts.TryGetValue("SQL", out int value);
Console.WriteLine($"{topics.Count} {found} {value}");
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
