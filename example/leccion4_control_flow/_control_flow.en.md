# 04. Conditions and loops

[Español](_control_flow.md) · [English](_control_flow.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

for, if, and switch expressions.

- A switch expression returns a value and must cover possible cases.

## Step by step

1. Read the [source file](_control_flow.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 4
```

## Commented code

```csharp
int total = 0;
for (int number = 1; number <= 5; number++) total += number;
// A switch expression returns a value and must cover possible cases.
string label = total switch { 15 => "expected", _ => "other" };
Console.WriteLine($"{total} {label}");
if (total != 15) throw new Exception("Unexpected total");
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
