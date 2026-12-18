// ES: Referencias anulables — _null_safety.md
// EN: Nullable references — _null_safety.en.md

string? name = null;
// ES: ?. evita acceder a null; ?? proporciona el valor alternativo.
// EN: ?. avoids accessing null; ?? supplies a fallback.
int length = name?.Length ?? 0;
Console.WriteLine(length);
if (length != 0) throw new Exception("Unexpected length");
