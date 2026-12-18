# 07. Nullable references

[Español](_null_safety.md) · [English](_null_safety.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

string?, ?., and ??; analysis does not replace validation.

- ?. avoids accessing null; ?? supplies a fallback.

## Step by step

1. Read the [source file](_null_safety.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 7
```

## Commented code

```csharp
string? name = null;
// ?. avoids accessing null; ?? supplies a fallback.
int length = name?.Length ?? 0;
Console.WriteLine(length);
if (length != 0) throw new Exception("Unexpected length");
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
