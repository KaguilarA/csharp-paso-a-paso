// ES: Interfaces — _interfaces.md
// EN: Interfaces — _interfaces.en.md

ISummary item = new Lesson("Interfaces");
Console.WriteLine(item.Summary());
// ES: El contrato se implementa explícitamente al declarar la clase.
// EN: The contract is explicitly implemented in the class declaration.
interface ISummary { string Summary(); }
class Lesson(string title) : ISummary { public string Summary() => $"Lesson: {title}"; }
