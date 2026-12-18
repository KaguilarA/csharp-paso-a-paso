// ES: Colecciones — _collections.md
// EN: Collections — _collections.en.md

var topics = new List<string> { "C#" };
topics.Add("SQL");
var counts = new Dictionary<string, int> { ["C#"] = 1 };
// ES: TryGetValue distingue una clave ausente de un valor cero.
// EN: TryGetValue distinguishes a missing key from a zero value.
bool found = counts.TryGetValue("SQL", out int value);
Console.WriteLine($"{topics.Count} {found} {value}");
