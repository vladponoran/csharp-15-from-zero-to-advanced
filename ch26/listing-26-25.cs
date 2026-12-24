// Listing 26.25: one question, five collections
using System.Diagnostics;

const int N = 100_000;
const int Lookups = 10_000;
var random = new Random(26);                         // a fixed seed: the same numbers in every run
int[] values = new int[N];
for (int i = 0; i < N; i++)
{
    values[i] = random.Next();
}
int[] probes = new int[Lookups];
for (int i = 0; i < Lookups; i++)
{
    probes[i] = i % 2 == 0 ? values[random.Next(N)] : random.Next();   // half present, half (probably) not
}

var stopwatch = Stopwatch.StartNew();
var list = new List<int>(values);
long listBuild = Ticks(stopwatch);
int listFound = 0;
foreach (int probe in probes) { if (list.Contains(probe)) listFound++; }
long listFind = Ticks(stopwatch);

var sorted = new List<int>(values);
sorted.Sort();
long sortedBuild = Ticks(stopwatch);
int sortedFound = 0;
foreach (int probe in probes) { if (sorted.BinarySearch(probe) >= 0) sortedFound++; }
long sortedFind = Ticks(stopwatch);

var hashSet = new HashSet<int>(values);
long hashBuild = Ticks(stopwatch);
int hashFound = 0;
foreach (int probe in probes) { if (hashSet.Contains(probe)) hashFound++; }
long hashFind = Ticks(stopwatch);

var sortedSet = new SortedSet<int>(values);
long treeBuild = Ticks(stopwatch);
int treeFound = 0;
foreach (int probe in probes) { if (sortedSet.Contains(probe)) treeFound++; }
long treeFind = Ticks(stopwatch);

var linked = new LinkedList<int>(values);
long linkedBuild = Ticks(stopwatch);
int linkedFound = 0;
for (int i = 0; i < Lookups / 10; i++) { if (linked.Contains(probes[i])) linkedFound++; }
long linkedFind = Ticks(stopwatch) * 10;             // a tenth of the lookups, scaled up

Console.WriteLine($"{"collection",-22}{"build (ms)",12}{"10,000 Contains (ms)",24}");
Row("List<int>", listBuild, listFind);
Row("List + BinarySearch", sortedBuild, sortedFind);
Row("HashSet<int>", hashBuild, hashFind);
Row("SortedSet<int>", treeBuild, treeFind);
Row("LinkedList<int>", linkedBuild, linkedFind);
Console.WriteLine($"found: {listFound}, {sortedFound}, {hashFound}, {treeFound}; linked list {linkedFound} of {Lookups / 10}");

static long Ticks(Stopwatch stopwatch)
{
    long ticks = stopwatch.ElapsedTicks;
    stopwatch.Restart();
    return ticks;
}

static void Row(string name, long build, long find) =>
    Console.WriteLine($"{name,-22}{Ms(build),12:F2}{Ms(find),24:F2}");

static double Ms(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;
