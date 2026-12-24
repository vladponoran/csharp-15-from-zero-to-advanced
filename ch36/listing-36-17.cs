// Listing 36.17: a continuation that starts a task, and a task without code
// 1. ContinueWith does not look inside: the continuation returns a task, so the result is a task of a task
Task<string> isbn = Task.Run(() => "978-0441013593");
Task<Task<string>> nested = isbn.ContinueWith(t => FindTitle(t.Result));
Task<string> title = nested.Unwrap();
Console.WriteLine($"nested.Result is a {nested.Result.GetType().Name}, title.Result is {title.Result}");

// 2. TaskCompletionSource: a callback turned into a task
var doorbell = new Doorbell();
Task<string> visitor = FirstVisitor(doorbell);
Console.WriteLine($"before the ring: {visitor.Status}");
new Thread(() => { Thread.Sleep(100); doorbell.Ring("Ana"); doorbell.Ring("Ion"); }).Start();
Console.WriteLine($"first visitor: {visitor.Result}");

// 3. The producer completes a task once: with a result, with an exception, or as canceled
var source = new TaskCompletionSource<int>();
source.SetException(new TimeoutException("nobody came"));
Console.WriteLine($"SetException: {source.Task.Status}, TrySetResult: {source.TrySetResult(1)}");
try
{
    source.SetResult(1);
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}
_ = source.Task.Exception;                                      // looked at: section 36.4 explains why

static Task<string> FindTitle(string isbn) =>
    Task.Run(() => { Thread.Sleep(50); return isbn == "978-0441013593" ? "Dune" : "?"; });

static Task<string> FirstVisitor(Doorbell bell)
{
    var completion = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
    bell.Rang += (_, name) => completion.TrySetResult(name);    // later rings return false and change nothing
    return completion.Task;
}

class Doorbell
{
    public event EventHandler<string>? Rang;
    public void Ring(string name) => Rang?.Invoke(this, name);
}
