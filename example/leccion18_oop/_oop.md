# 18. OOP, contratos y composición

[Español](_oop.md) · [English](_oop.en.md)

[Guía de ejecución](../../GUIA_EJECUCION.md)

## Qué enseña exactamente este archivo

Encapsulación, interfaz, polimorfismo y composición; sustituir un colaborador en una prueba.

- Una interfaz define un contrato; la clase lo implementa explícitamente.
- Composición evita convertir el servicio en una subclase del notifier.

## Paso a paso

1. Lee el [archivo fuente](_oop.cs). Identifica tipos, entradas y resultados.
2. Predice la salida antes de ejecutar.
3. Desde la raíz, ejecuta:

```sh
python tools/run.py 18
```

El servicio tiene un notifier en lugar de heredar de él: composición. El contrato permite cambiar la implementación sin cambiar al consumidor. Una clase no es necesaria para toda transformación; funciones y datos simples pueden bastar. La herencia expresa una relación de sustitución, no es una herramienta para compartir cualquier fragmento de código.

## Código comentado

```csharp
var task = new TaskItem("Learn OOP");
var service = new TaskService(new ConsoleNotifier());
Console.WriteLine(service.Complete(task));
if (!task.Completed) throw new Exception("Task not completed");
if (new TaskService(new FakeNotifier()).Complete(new TaskItem("C#")) != "fake:C#") throw new Exception("Contract not used");
// Una interfaz define un contrato; la clase lo implementa explícitamente.
interface INotifier { string Send(string message); }
class ConsoleNotifier : INotifier { public string Send(string message) => $"Notice: {message}"; }
class FakeNotifier : INotifier { public string Send(string message) => $"fake:{message}"; }
class TaskItem(string title) {
    public string Title { get; } = title;
    public bool Completed { get; private set; }
    public void Complete() => Completed = true;
}
// Composición evita convertir el servicio en una subclase del notifier.
class TaskService(INotifier notifier) {
    public string Complete(TaskItem task) { task.Complete(); return notifier.Send(task.Title); }
}
```

## Practica y enseña

Explica cada declaración con tus palabras. Cambia una entrada, predice el efecto y comprueba el resultado. Añade un caso límite o una implementación alternativa y explica qué garantía ofrece el lenguaje y cuál sigue siendo responsabilidad del programa.

[README](../../README.md)
