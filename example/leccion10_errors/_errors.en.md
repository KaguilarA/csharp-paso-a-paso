# 10. Exceptions and validation

[Español](_errors.md) · [English](_errors.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

TryParse, throw, try, and catch.

- TryParse avoids exceptions for a routine parsing failure.

## Step by step

1. Read the [source file](_errors.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 10
```

## Commented code

```csharp
static int Positive(string text) {
    if (!int.TryParse(text, out int value) || value <= 0) throw new ArgumentException("Expected positive integer");
    return value;
}
// TryParse avoids exceptions for a routine parsing failure.
Console.WriteLine(Positive("42"));
try { Positive("-1"); } catch (ArgumentException error) { Console.WriteLine(error.Message); }
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
