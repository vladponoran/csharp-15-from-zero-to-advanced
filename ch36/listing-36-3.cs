// Listing 36.3: giving data to threads and taking results back
const int Count = 6;

// 1. All six lambdas capture the same variable i, which the loop keeps changing
var seen = new int[Count];
var threads = new Thread[Count];
for (int i = 0; i < Count; i++)
{
    int slot = i;
    threads[i] = new Thread(() => { Thread.Sleep(20); seen[slot] = i; });
    threads[i].Start();
}
JoinAll(threads);
Console.WriteLine($"captured i:          {string.Join(" ", seen)}");

// 2. A copy declared inside the loop body: each lambda has a variable of its own
for (int i = 0; i < Count; i++)
{
    int copy = i;
    threads[i] = new Thread(() => { Thread.Sleep(20); seen[copy] = copy; });
    threads[i].Start();
}
JoinAll(threads);
Console.WriteLine($"captured copy:       {string.Join(" ", seen)}");

// 3. The value passed to Start: an object, boxed, that the thread converts back
for (int i = 0; i < Count; i++)
{
    threads[i] = new Thread(state => { int n = (int)state!; seen[n] = n * 10; });
    threads[i].Start(i);
}
JoinAll(threads);
Console.WriteLine($"passed to Start:     {string.Join(" ", seen)}");

// 4. A result: the thread writes to a captured variable, and main reads it after Join
string[] titles = ["Dune", "Emma", "The Dispossessed", "Persuasion"];
string longest = "(not computed)";
var search = new Thread(() => longest = titles.MaxBy(t => t.Length)!);
search.Start();
search.Join();
Console.WriteLine($"result after Join:   {longest}");

static void JoinAll(Thread[] threads)
{
    foreach (Thread thread in threads)
    {
        thread.Join();
    }
}
