# 01. Variables and constants

[Español](_variables.md) · [English](_variables.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

var infers a static type; const and reassignment.

- var does not mean dynamic typing: count is int.

## Step by step

1. Read the [source file](_variables.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 1
```

## Commented code

```csharp
// var does not mean dynamic typing: count is int.
var count = 1;
count += 1;
const string language = "C#";
Console.WriteLine($"{language} count={count}");
if (count != 2) throw new Exception("Unexpected count");
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
