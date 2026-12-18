// ES: Async y await — _async.md
// EN: Async and await — _async.en.md

// ES: await no implica crear un thread; aquí simulamos una espera asíncrona breve.
// EN: await does not imply creating a thread; here we simulate a short async wait.
static async Task<int> AnswerAsync() { await Task.Delay(1); return 42; }
int result = await AnswerAsync();
Console.WriteLine(result);
if (result != 42) throw new Exception("Unexpected result");
