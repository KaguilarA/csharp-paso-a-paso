# 18. OOP, contracts, and composition

[Español](_oop.md) · [English](_oop.en.md)

[Execution guide](../../RUNNING.en.md)

## Exactly what this file teaches

Encapsulation, interfaces, polymorphism, and composition; replace a collaborator in a test.

- An interface defines a contract; the class explicitly implements it.
- Composition avoids making the service a notifier subclass.

## Step by step

1. Read the [source file](_oop.cs). Identify types, inputs, and results.
2. Predict output before running.
3. From the root, run:

```sh
python tools/run.py 18
```

The service holds a notifier rather than inheriting it: composition. Its contract lets implementations change without changing the consumer. Not every transformation needs a class; functions and simple data may suffice. Inheritance expresses a substitution relationship rather than arbitrary code sharing.

## Commented code

```csharp
var task = new TaskItem("Learn OOP");
var service = new TaskService(new ConsoleNotifier());
Console.WriteLine(service.Complete(task));
if (!task.Completed) throw new Exception("Task not completed");
if (new TaskService(new FakeNotifier()).Complete(new TaskItem("C#")) != "fake:C#") throw new Exception("Contract not used");
// An interface defines a contract; the class explicitly implements it.
interface INotifier { string Send(string message); }
class ConsoleNotifier : INotifier { public string Send(string message) => $"Notice: {message}"; }
class FakeNotifier : INotifier { public string Send(string message) => $"fake:{message}"; }
class TaskItem(string title) {
    public string Title { get; } = title;
    public bool Completed { get; private set; }
    public void Complete() => Completed = true;
}
// Composition avoids making the service a notifier subclass.
class TaskService(INotifier notifier) {
    public string Complete(TaskItem task) { task.Complete(); return notifier.Send(task.Title); }
}
```

## Practice and teach

Explain each declaration in your own words. Change one input, predict its effect, and check the result. Add a boundary case or another implementation and distinguish language guarantees from program responsibilities.

[README](../../README.en.md)
