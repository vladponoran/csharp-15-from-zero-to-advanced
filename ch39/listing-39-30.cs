// Listing 39.30: a queue, a stack and a bag for several threads
using System.Collections.Concurrent;

var jobs = new ConcurrentQueue<int>(Enumerable.Range(1, 1_000));
var results = new ConcurrentBag<int>();
Task[] workers = [.. Enumerable.Range(0, 4).Select(_ => Task.Run(() =>
{
    while (jobs.TryDequeue(out int job))                       // asks and takes in one step
    {
        results.Add(job * 2);
    }
}))];
await Task.WhenAll(workers);
Console.WriteLine($"results: {results.Count}, different: {results.Distinct().Count()}, sum: {results.Sum()}, jobs left: {jobs.Count}");

// One thread: the order in which the elements come out
var queue = new ConcurrentQueue<int>([1, 2, 3]);
var stack = new ConcurrentStack<int>([1, 2, 3]);
var bag = new ConcurrentBag<int>([1, 2, 3]);
Console.WriteLine($"queue: {Drain(queue)}   stack: {Drain(stack)}   bag: {Drain(bag)}");

// An enumeration shows the contents at its beginning
var line = new ConcurrentQueue<string>(["Ana", "Ion"]);
foreach (string reader in line)
{
    line.Enqueue($"{reader} again");
}
Console.WriteLine($"in line: {string.Join(", ", line)}");

static string Drain<T>(IProducerConsumerCollection<T> collection)
{
    var taken = new List<T>();
    while (collection.TryTake(out T? item))
    {
        taken.Add(item);
    }
    return string.Join(" ", taken);
}
