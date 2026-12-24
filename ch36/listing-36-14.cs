// Listing 36.14: what the compiler refuses when code starts threads and tasks (build only)
int five = Task.Run(() => 5);                                          // the task is not its result
int six = Task.Run(() => { Console.WriteLine("six"); }).Result;        // a Task without a result
Task<int> seven = Task.Run(() => { Console.WriteLine("seven"); });
Task<object> title = Task.Run(() => "Dune");                           // Task<string> is not a Task<object>
Task<int> length = title.ContinueWith(t => t.Length);                  // t is the task, not the string
var thread = new Thread(() => 8);                                      // a thread has no result
var typed = new Thread((string name) => Console.WriteLine(name));      // the argument of Start is an object

static void Fill(ref int total, Span<int> numbers)
{
    Task add = Task.Run(() => total++);                                // ref parameters cannot be captured
    Task clear = Task.Run(() => numbers.Clear());                      // neither can ref structs
    Task.WaitAll(add, clear);
}
