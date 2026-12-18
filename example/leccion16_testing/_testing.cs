// ES: Pruebas y casos límite — _testing.md
// EN: Tests and boundary cases — _testing.en.md

static bool ValidTitle(string title) => !string.IsNullOrWhiteSpace(title);
// ES: Una excepción ante una expectativa incumplida hace fallar el proceso también en Release.
// EN: Throwing on an unmet expectation fails the process in Release too.
foreach (var (input, expected) in new[] { ("C#", true), ("", false), ("   ", false) }) {
    if (ValidTitle(input) != expected) throw new Exception($"Failed: {input}");
}
Console.WriteLine("Tests passed / Pruebas correctas");
