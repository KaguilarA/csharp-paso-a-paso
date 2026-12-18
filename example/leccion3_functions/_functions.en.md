# 03. Functions

[Español](_functions.md) · [English](_functions.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

Parameters, return types, and optional arguments.

- A local function can be used from top-level statements.

## Step by step

1. Read the [source file](_functions.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 3
```

## Commented code

```csharp
// A local function can be used from top-level statements.
static int Add(int left, int right = 1) => left + right;
Console.WriteLine(Add(2, 3));
if (Add(2) != 3) throw new Exception("Unexpected sum");
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
