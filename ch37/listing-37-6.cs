// Listing 37.6: what the compiler says about async and await (build only)
#pragma warning disable CS8321                                         // local functions that nobody calls
LoadAsync();                                                           // started and forgotten
int five = LoadAsync();                                                // the task is not its result
int length = await LoadAsync().Length;                                 // await applies to LoadAsync().Length
await Log("start");                                                    // nothing to await
int number = await 5;                                                  // not awaitable

int Plain() { return await LoadAsync(); }                              // no async
Func<Task> save = () => { await Task.Delay(1); };                      // no async on the lambda
Func<int> compute = async () => { await Task.Delay(1); return 1; };    // an async lambda never returns an int
async int Wrong() { await Task.Delay(1); return 1; }                   // int is not a task
async Task<int> Twice() { await Task.Delay(1); return LoadAsync(); }   // a task instead of its result
async Task Nothing() { await Task.Delay(1); return 5; }                // Task has no result
async Task Add(ref int total) { await Task.Delay(1); total++; }        // ref parameter
var all = from n in new[] { 1, 2 } select await LoadAsync();           // await inside a query

static async Task<string> LoadAsync() { await Task.Delay(1); return "Dune"; }
static async void Log(string text) { await Task.Delay(1); Console.WriteLine(text); }
class Reader { public Reader() { await Task.Delay(1); } }              // a constructor is never async
