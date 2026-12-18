// ES: LINQ y lambdas — _linq.md
// EN: LINQ and lambdas — _linq.en.md

// ES: La consulta es diferida hasta que ToList la recorre.
// EN: The query is deferred until ToList enumerates it.
var result = Enumerable.Range(1, 5).Where(number => number % 2 == 0).Select(number => number * 3).ToList();
Console.WriteLine(string.Join(", ", result));
if (!result.SequenceEqual(new[] { 6, 12 })) throw new Exception("Unexpected result");
