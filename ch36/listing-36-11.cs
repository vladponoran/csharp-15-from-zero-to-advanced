// Listing 36.11: Task.Run with and without a result, and the ways of waiting
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// An Action gives a Task, a Func<TResult> gives a Task<TResult>
Task log = Task.Run(() => Console.WriteLine("  a task without a result"));
Task<double> root = Task.Run(() => Math.Sqrt(2));
Task<string> book = Task.Run(FindBook);                       // a method group works as well
log.Wait();
Console.WriteLine($"root: {root.Result:F4}, book: {book.Result}");
Console.WriteLine($"read again, at once: {book.Result}");     // the result stays in the task

// WaitAll: all of them; the results are read in the order of the array, not of completion
int[] delays = [150, 50, 100];
Task<string>[] tasks = delays.Select(ms => Task.Run(() => { Thread.Sleep(ms); return $"{ms} ms"; })).ToArray();
int first = Task.WaitAny(tasks);
Console.WriteLine($"WaitAny: index {first}, {tasks[first].Result}");
Task.WaitAll(tasks);
Console.WriteLine($"WaitAll: {string.Join(", ", tasks.Select(t => t.Result))}");

// A limit on the wait, not on the task
Task slow = Task.Run(() => Thread.Sleep(300));
Console.WriteLine($"Wait(100): {slow.Wait(100)}, the task is {slow.Status}");
Console.WriteLine($"Wait(1 s): {slow.Wait(TimeSpan.FromSeconds(1))}, the task is {slow.Status}");

static string FindBook()
{
    Thread.Sleep(100);
    return "Dune";
}
