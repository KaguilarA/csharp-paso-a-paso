// ES: Recursos y using — _resources.md
// EN: Resources and using — _resources.en.md

// ES: using llama a Dispose al terminar el alcance, incluso ante una excepción.
// EN: using calls Dispose when the scope ends, even after an exception.
using var reader = new StringReader("C#");
Console.WriteLine(reader.ReadToEnd());
// ES: El GC recupera memoria administrada; no garantiza cierre oportuno de recursos.
// EN: GC reclaims managed memory; it does not guarantee timely resource closure.
