// ES: Excepciones y validación — _errors.md
// EN: Exceptions and validation — _errors.en.md

static int Positive(string text) {
    if (!int.TryParse(text, out int value) || value <= 0) throw new ArgumentException("Expected positive integer");
    return value;
}
// ES: TryParse evita usar excepciones para un fallo habitual de conversión.
// EN: TryParse avoids exceptions for a routine parsing failure.
Console.WriteLine(Positive("42"));
try { Positive("-1"); } catch (ArgumentException error) { Console.WriteLine(error.Message); }
