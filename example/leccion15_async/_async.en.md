# 15. Async and await

[Español](_async.md) · [English](_async.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

Task, await, and async composition without promising parallelism.

- await does not imply creating a thread; here we simulate a short async wait.

## Step by step

1. Read the [source file](_async.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 15
```

## Commented code

```csharp
// await does not imply creating a thread; here we simulate a short async wait.
static async Task<int> AnswerAsync() { await Task.Delay(1); return 42; }
int result = await AnswerAsync();
Console.WriteLine(result);
if (result != 42) throw new Exception("Unexpected result");
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
