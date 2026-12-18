# Memory, garbage collection, and cleanup

[Español](MEMORIA.md) · [English](MEMORY.en.md)

## What we want to teach

Distinguish three things: stopping use of a value, reclaiming its memory, and closing external resources. Collecting an object does not necessarily resolve an open file, connection, or subscription it represents.

## Who manages memory

The .NET GC reclaims managed memory no longer reachable from program roots. Generations and details are runtime decisions. A struct may contain managed references: “value type” does not mean all its data always lives on the stack.

## How to clean up correctly

Use using/IDisposable or await using/IAsyncDisposable for owned resources. Dispose does not manually free an object’s managed memory; it releases resources according to its contract. SafeHandle helps encapsulate native handles rather than inventing finalizers.

```csharp
using var reader = new StringReader("C#");
Console.WriteLine(reader.ReadToEnd());
// Dispose se ejecuta al salir del alcance / Dispose runs at scope exit.
```

This fragment illustrates the idea; a function or method needs its language context and imports. See the resource lessons for complete examples.

## What can go wrong

Events, timers, and caches may keep objects alive. Unsubscribe or cancel what you own when its use ends. Do not call GC.Collect on every operation; measure before tuning. Having GC does not eliminate all memory-retention problems.

## Teaching exercise

Draw who retains each reference and who owns each resource. Add an alias, early return, or exception and explain what is released, when, and what may remain alive. Distinguish logical bytes, reserved capacity, and OS-reported memory: they do not always decrease together. Do not use sleeps or forced GC to demonstrate a nonexistent guarantee.

## References

[Fundamentos del GC](https://learn.microsoft.com/dotnet/standard/garbage-collection/fundamentals) · [IDisposable](https://learn.microsoft.com/dotnet/standard/garbage-collection/using-objects)

[README](README.en.md)
