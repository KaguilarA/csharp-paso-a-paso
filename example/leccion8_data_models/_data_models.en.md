# 08. Records and models

[Español](_data_models.md) · [English](_data_models.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

record, properties, and with copies.

- with creates a shallow record copy with a different property.

## Step by step

1. Read the [source file](_data_models.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 8
```

## Commented code

```csharp
var pending = new TaskItem("Learn C#", false);
// with creates a shallow record copy with a different property.
var done = pending with { Completed = true };
Console.WriteLine(done);
if (pending.Completed || !done.Completed) throw new Exception("Unexpected state");
record TaskItem(string Title, bool Completed);
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
