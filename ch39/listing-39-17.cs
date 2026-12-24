// Listing 39.17: what synchronization costs
#:property Optimize=true
using System.Diagnostics;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

const int Additions = 4_000_000;
int processors = Environment.ProcessorCount;
long total = 0;
var gate = new Lock();
var semaphore = new SemaphoreSlim(1, 1);

(string Name, Action<int> Work)[] ways =
[
    ("no protection", n => { for (int i = 0; i < n; i++) { total++; } }),
    ("Interlocked", n => { for (int i = 0; i < n; i++) { Interlocked.Increment(ref total); } }),
    ("lock", n => { for (int i = 0; i < n; i++) { lock (gate) { total++; } } }),
    ("SemaphoreSlim", n => { for (int i = 0; i < n; i++) { semaphore.Wait(); total++; semaphore.Release(); } }),
    ("own subtotals", n => { long mine = 0; for (int i = 0; i < n; i++) { mine++; } Interlocked.Add(ref total, mine); }),
];
Console.WriteLine($"nanoseconds per addition     1 thread   {processors} threads   correct");
foreach (var (name, work) in ways)
{
    Measure(work, 1);                                          // a first round, so that the code is compiled and optimized
    double one = Measure(work, 1), many = Measure(work, processors);
    Console.WriteLine($"{name,-25} {one,11:F1} {many,12:F1}   {total == Additions}");
}

double Measure(Action<int> work, int threads)
{
    total = 0;
    Thread[] workers = [.. Enumerable.Range(0, threads).Select(_ => new Thread(() => work(Additions / threads)))];
    var watch = Stopwatch.StartNew();
    Array.ForEach(workers, w => w.Start());
    Array.ForEach(workers, w => w.Join());
    return watch.Elapsed.TotalNanoseconds / Additions;
}
