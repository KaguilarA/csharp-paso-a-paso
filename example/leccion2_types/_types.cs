// ES: Tipos y conversiones — _types.md
// EN: Types and conversions — _types.en.md

// ES: decimal usa escala decimal; el sufijo m distingue el literal de double.
// EN: decimal uses decimal scaling; the m suffix distinguishes it from double.
int age = 30;
decimal price = 9.5m;
double total = (double)age + 0.5;
bool active = true;
Console.WriteLine($"{price} {total} {active}");
