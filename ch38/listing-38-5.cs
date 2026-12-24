// Listing 38.5: callbacks that run when cancellation is requested
int mainThread = Environment.CurrentManagedThreadId;
var source = new CancellationTokenSource();
CancellationToken token = source.Token;

token.Register(() => Console.WriteLine($"  first registered, on the thread of Cancel: {Environment.CurrentManagedThreadId == mainThread}"));
CancellationTokenRegistration second = token.Register(() => Console.WriteLine("  second registered"));
token.Register(() => Console.WriteLine("  third registered"));
second.Dispose();                                              // no longer interested

Console.WriteLine("Cancel begins");
source.Cancel();
Console.WriteLine("Cancel has returned");
source.Cancel();                                               // only the first call counts
token.Register(() => Console.WriteLine("  registered too late: runs at once"));

var failing = new CancellationTokenSource();
failing.Token.Register(() => Console.WriteLine("  this one runs all the same"));
failing.Token.Register(() => throw new InvalidOperationException("a bug in a callback"));
try
{
    failing.Cancel();
}
catch (AggregateException e)
{
    Console.WriteLine($"Cancel threw: {e.InnerException!.Message}; requested: {failing.IsCancellationRequested}");
}

using var slow = new CancellationTokenSource();
slow.Token.Register(() => { Thread.Sleep(200); Console.WriteLine("  the slow callback has ended"); });
Task canceling = slow.CancelAsync();                           // the callbacks run on the pool
Console.WriteLine($"CancelAsync has returned; requested: {slow.IsCancellationRequested}, callbacks done: {canceling.IsCompleted}");
await canceling;
