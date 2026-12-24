// Listing 36.13: Task.Factory.StartNew, what it adds and what it does not do
// A dedicated thread for work that lasts as long as the program
Task<bool> usual = Task.Run(() => Thread.CurrentThread.IsThreadPoolThread);
Task<bool> dedicated = Task.Factory.StartNew(() => Thread.CurrentThread.IsThreadPoolThread, TaskCreationOptions.LongRunning);
Console.WriteLine($"on a pool thread: Task.Run {usual.Result}, LongRunning {dedicated.Result}");

// A state argument: a static lambda that captures nothing
Task<int> length = Task.Factory.StartNew(static state => ((string)state!).Length, "Persuasion");
Console.WriteLine($"length: {length.Result}, AsyncState: {length.AsyncState}");

// A delegate that returns a task: StartNew wraps it once more, Task.Run removes the wrapper
Task<Task<int>> wrapped = Task.Factory.StartNew(() => SlowSquare(7));
Task<int> unwrapped = Task.Run(() => SlowSquare(7));
wrapped.Wait();
Console.WriteLine($"outer: {wrapped.Status}, inner: {wrapped.Result.Status}");
Console.WriteLine($"Task.Run: {unwrapped.Result}, Unwrap: {wrapped.Unwrap().Result}");

// A lambda that only throws fits Func<Task> best
var thrower = Task.Run(() => throw new NotSupportedException("no such report"));
Console.WriteLine($"declared type of thrower: {TypeName(thrower)}");
try
{
    thrower.Wait();
}
catch (AggregateException e)
{
    Console.WriteLine($"{e.InnerException!.GetType().Name}: {e.InnerException.Message}");
}

static Task<int> SlowSquare(int n) => Task.Run(() => { Thread.Sleep(100); return n * n; });
static string TypeName<T>(T _) => typeof(T).Name;
