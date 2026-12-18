// ES: Records y modelos — _data_models.md
// EN: Records and models — _data_models.en.md

var pending = new TaskItem("Learn C#", false);
// ES: with crea una copia superficial del record con una propiedad diferente.
// EN: with creates a shallow record copy with a different property.
var done = pending with { Completed = true };
Console.WriteLine(done);
if (pending.Completed || !done.Completed) throw new Exception("Unexpected state");
record TaskItem(string Title, bool Completed);
