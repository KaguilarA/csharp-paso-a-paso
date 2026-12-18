// ES: Funciones — _functions.md
// EN: Functions — _functions.en.md

// ES: Una función local puede usarse desde instrucciones de nivel superior.
// EN: A local function can be used from top-level statements.
static int Add(int left, int right = 1) => left + right;
Console.WriteLine(Add(2, 3));
if (Add(2) != 3) throw new Exception("Unexpected sum");
