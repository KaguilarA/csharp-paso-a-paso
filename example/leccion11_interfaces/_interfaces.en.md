# 11. Interfaces

[Español](_interfaces.md) · [English](_interfaces.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

Contracts and polymorphism without requiring a base class.

- The contract is explicitly implemented in the class declaration.

## Step by step

1. Read the [source file](_interfaces.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 11
```

## Commented code

```csharp
ISummary item = new Lesson("Interfaces");
Console.WriteLine(item.Summary());
// The contract is explicitly implemented in the class declaration.
interface ISummary { string Summary(); }
class Lesson(string title) : ISummary { public string Summary() => $"Lesson: {title}"; }
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
