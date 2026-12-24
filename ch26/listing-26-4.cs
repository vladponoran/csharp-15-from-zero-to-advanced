// Listing 26.4: what the operations of a list cost
using System.Diagnostics;

const int N = 100_000;
var stopwatch = Stopwatch.StartNew();

var atEnd = new List<int>();
for (int i = 0; i < N; i++)
{
    atEnd.Add(i);                                    // O(1) amortized
}
Report("Add at the end", stopwatch);

var atFront = new List<int>();
for (int i = 0; i < N; i++)
{
    atFront.Insert(0, i);                            // O(n): moves every element
}
Report("Insert at index 0", stopwatch);

long sum = 0;
for (int i = 0; i < N; i++)
{
    sum += atEnd[i];                                 // O(1): one array access
}
Report("indexer, every element", stopwatch);

int found = 0;
for (int i = 0; i < 1_000; i++)
{
    if (atEnd.Contains(N - 1 - i))                   // O(n): a linear search from the start
    {
        found++;
    }
}
Report("Contains, 1,000 times", stopwatch);

while (atFront.Count > 0)
{
    atFront.RemoveAt(atFront.Count - 1);             // O(1): nothing after the last element
}
Report("RemoveAt the end", stopwatch);

for (int i = 0; i < N / 2; i++)
{
    atEnd.RemoveAt(0);                               // O(n): moves the rest down
}
Report("RemoveAt index 0, n/2 times", stopwatch);
Console.WriteLine($"(sum {sum}, found {found})");

static void Report(string label, Stopwatch stopwatch)
{
    Console.WriteLine($"{label,-28} {stopwatch.Elapsed.TotalMilliseconds,8:F1} ms");
    stopwatch.Restart();
}
