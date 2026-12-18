// ES: Variables y constantes — _variables.md
// EN: Variables and constants — _variables.en.md

// ES: var no significa tipo dinámico: count es int.
// EN: var does not mean dynamic typing: count is int.
var count = 1;
count += 1;
const string language = "C#";
Console.WriteLine($"{language} count={count}");
if (count != 2) throw new Exception("Unexpected count");
