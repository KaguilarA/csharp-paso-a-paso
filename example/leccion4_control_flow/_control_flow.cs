// ES: Condiciones y bucles — _control_flow.md
// EN: Conditions and loops — _control_flow.en.md

int total = 0;
for (int number = 1; number <= 5; number++) total += number;
// ES: Una expresión switch devuelve un valor y debe cubrir los casos posibles.
// EN: A switch expression returns a value and must cover possible cases.
string label = total switch { 15 => "expected", _ => "other" };
Console.WriteLine($"{total} {label}");
if (total != 15) throw new Exception("Unexpected total");
