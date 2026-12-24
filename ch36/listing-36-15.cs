// Listing 36.15: continuations: what to do with a result, attached before it exists
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var source = "Dune;1965;412\nEmma;1815;474\nPersuasion;1817;249";

Task<string> read = Task.Run(() => { Thread.Sleep(100); return source; });
Task<int[]> parse = read.ContinueWith(t => t.Result.Split('\n').Select(line => int.Parse(line.Split(';')[2])).ToArray());
Task<string> report = parse.ContinueWith(t => $"{t.Result.Length} books, {t.Result.Sum()} pages");
Task print = report.ContinueWith(t => Console.WriteLine($"report: {t.Result}"));
Console.WriteLine($"the chain is built; the first task is completed: {read.IsCompleted}");
print.Wait();

// Several continuations on one task: each receives the same completed task
Task<int[]> pages = Task.Run(() => { Thread.Sleep(50); return new[] { 412, 474, 249 }; });
Task<int> longest = pages.ContinueWith(t => t.Result.Max());
Task<double> average = pages.ContinueWith(t => t.Result.Average());
Console.WriteLine($"longest: {longest.Result}, average: {average.Result:F1}");

// A continuation on a task that has already completed runs too
Task<string> late = longest.ContinueWith(t => $"seen later: {t.Result} ({t.Status})");
Console.WriteLine(late.Result);

// A continuation is a new task, and may run on another thread
Task<int> where = Task.Run(() => Environment.CurrentManagedThreadId);
Task<bool> onPool = where.ContinueWith(_ => Thread.CurrentThread.IsThreadPoolThread);
Console.WriteLine($"continuation on a pool thread: {onPool.Result}, same task object: {ReferenceEquals(where, onPool)}");
