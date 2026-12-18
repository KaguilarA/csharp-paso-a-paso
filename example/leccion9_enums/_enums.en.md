# 09. Enums and patterns

[Español](_enums.md) · [English](_enums.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

States with enum and pattern matching.

- The _ pattern covers unnamed values that an enum can also contain.

## Step by step

1. Read the [source file](_enums.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 9
```

## Commented code

```csharp
State state = State.Pending;
// The _ pattern covers unnamed values that an enum can also contain.
string description = state switch { State.Pending => "pending", State.Done => "done", _ => "unknown" };
Console.WriteLine(description);
enum State { Pending, Done }
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
