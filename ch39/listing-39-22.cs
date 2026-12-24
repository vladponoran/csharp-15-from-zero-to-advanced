// Listing 39.22: who does what in a parallel loop, and how it is left early
int mainThread = Environment.CurrentManagedThreadId;
var order = new int[20];
var threads = new int[20];
int position = 0;
ParallelLoopResult all = Parallel.For(0, 20, i =>
{
    order[Interlocked.Increment(ref position) - 1] = i;        // every round has a slot of its own
    threads[i] = Environment.CurrentManagedThreadId;
    Thread.Sleep(20);
});
Console.WriteLine($"order:   {string.Join(" ", order)}");
Console.WriteLine($"threads: {threads.Distinct().Count()}, the main thread among them: {threads.Contains(mainThread)}");
Console.WriteLine($"completed: {all.IsCompleted}");

// Break: every round before this one is still carried out. Stop: no new rounds at all.
var done = new bool[1_000];
ParallelLoopResult broken = Parallel.For(0, done.Length, (i, state) =>
{
    if (i == 300)
    {
        state.Break();
        return;
    }
    done[i] = true;
});
Console.WriteLine($"Break: completed {broken.IsCompleted}, lowest {broken.LowestBreakIteration}, 0 to 299 all done: {done.Take(300).All(d => d)}");

string[] shelves = [.. Enumerable.Range(0, 1_000).Select(n => n % 400 == 399 ? $"Dune, copy {n / 400 + 1}" : "another book")];
string? found = null;
ParallelLoopResult stopped = Parallel.ForEach(shelves, (book, state) =>
{
    if (book.StartsWith("Dune"))
    {
        Interlocked.CompareExchange(ref found, book, null);
        state.Stop();
    }
});
Console.WriteLine($"Stop:  completed {stopped.IsCompleted}, lowest {stopped.LowestBreakIteration?.ToString() ?? "none"}, found one: {found is not null}");

Parallel.Invoke(                                               // different jobs at the same time
    () => Thread.Sleep(50),
    () => Thread.Sleep(50));
Console.WriteLine("both jobs are done");
