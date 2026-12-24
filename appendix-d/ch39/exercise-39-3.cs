// Exercise 39.3: counting words in four ways
#:property Optimize=true
using System.Collections.Concurrent;
using System.Diagnostics;

string[] vocabulary = [.. Enumerable.Range(0, 1_000).Select(n => $"word{n}")];
var random = new Random(39);
string[] pages = [.. Enumerable.Range(0, 4_000).Select(_ => string.Join(' ', random.GetItems(vocabulary, 500)))];
Dictionary<string, int> expected = OneThread(pages);

Measure("one thread", () => OneThread(pages));
Measure("ConcurrentDictionary", () => Shared(pages));
Measure("own dictionaries, merged", () => Merged(pages));
Measure("PLINQ", () => pages.AsParallel().SelectMany(page => page.Split(' ')).GroupBy(word => word).ToDictionary(g => g.Key, g => g.Count()));

void Measure(string label, Func<IReadOnlyDictionary<string, int>> count)
{
    double best = double.MaxValue;
    bool correct = true;
    for (int round = 0; round < 15; round++)                   // the best of several rounds: less noise
    {
        var watch = Stopwatch.StartNew();
        IReadOnlyDictionary<string, int> result = count();
        best = Math.Min(best, watch.Elapsed.TotalMilliseconds);
        correct &= result.Count == expected.Count && expected.All(p => result[p.Key] == p.Value);
    }
    Console.WriteLine($"{label,-25} {best,4:F0} ms, correct: {correct}");
}

static Dictionary<string, int> OneThread(string[] pages)
{
    var counts = new Dictionary<string, int>();
    foreach (string page in pages)
    {
        CountPage(page, counts);
    }
    return counts;
}

static ConcurrentDictionary<string, int> Shared(string[] pages)
{
    var counts = new ConcurrentDictionary<string, int>();
    Parallel.ForEach(pages, page =>
    {
        foreach (string word in page.Split(' '))
        {
            counts.AddOrUpdate(word, 1, static (_, old) => old + 1);
        }
    });
    return counts;
}

static Dictionary<string, int> Merged(string[] pages)
{
    var counts = new Dictionary<string, int>();
    var gate = new Lock();
    Parallel.ForEach(pages,
        () => new Dictionary<string, int>(),                   // one for each worker
        (page, _, mine) =>
        {
            CountPage(page, mine);
            return mine;
        },
        mine =>
        {
            lock (gate)                                        // only a few times in all
            {
                foreach (var (word, count) in mine)
                {
                    counts[word] = counts.GetValueOrDefault(word) + count;
                }
            }
        });
    return counts;
}

static void CountPage(string page, Dictionary<string, int> counts)
{
    foreach (string word in page.Split(' '))
    {
        counts[word] = counts.GetValueOrDefault(word) + 1;
    }
}
