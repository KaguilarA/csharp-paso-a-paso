// ES: OOP, contratos y composición — _oop.md
// EN: OOP, contracts, and composition — _oop.en.md

var task = new TaskItem("Learn OOP");
var service = new TaskService(new ConsoleNotifier());
Console.WriteLine(service.Complete(task));
if (!task.Completed) throw new Exception("Task not completed");
if (new TaskService(new FakeNotifier()).Complete(new TaskItem("C#")) != "fake:C#") throw new Exception("Contract not used");
// ES: Una interfaz define un contrato; la clase lo implementa explícitamente.
// EN: An interface defines a contract; the class explicitly implements it.
interface INotifier { string Send(string message); }
class ConsoleNotifier : INotifier { public string Send(string message) => $"Notice: {message}"; }
class FakeNotifier : INotifier { public string Send(string message) => $"fake:{message}"; }
class TaskItem(string title) {
    public string Title { get; } = title;
    public bool Completed { get; private set; }
    public void Complete() => Completed = true;
}
// ES: Composición evita convertir el servicio en una subclase del notifier.
// EN: Composition avoids making the service a notifier subclass.
class TaskService(INotifier notifier) {
    public string Complete(TaskItem task) { task.Complete(); return notifier.Send(task.Title); }
}
