// ES: Genéricos — _generics.md
// EN: Generics — _generics.en.md

// ES: T conserva el tipo sin convertir todos los valores a object.
// EN: T preserves the type without converting every value to object.
static T Identity<T>(T value) => value;
Console.WriteLine(Identity(42));
Console.WriteLine(Identity("C#"));
