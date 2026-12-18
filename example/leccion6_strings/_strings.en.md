# 06. Text and Unicode

[Español](_strings.md) · [English](_strings.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

Immutable strings, UTF-16, UTF-8, and interpolation.

- Length counts UTF-16 units, not graphemes; UTF8.GetByteCount measures bytes.

## Step by step

1. Read the [source file](_strings.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 6
```

## Commented code

```csharp
using System.Text;
string text = "café";
// Length counts UTF-16 units, not graphemes; UTF8.GetByteCount measures bytes.
Console.WriteLine($"{text.Length} {Encoding.UTF8.GetByteCount(text)}");
if (text.Length != 4) throw new Exception("Unexpected length");
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
