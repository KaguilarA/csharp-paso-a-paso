// ES: Enums y patrones — _enums.md
// EN: Enums and patterns — _enums.en.md

State state = State.Pending;
// ES: El patrón _ cubre valores no nombrados que un enum también puede contener.
// EN: The _ pattern covers unnamed values that an enum can also contain.
string description = state switch { State.Pending => "pending", State.Done => "done", _ => "unknown" };
Console.WriteLine(description);
enum State { Pending, Done }
