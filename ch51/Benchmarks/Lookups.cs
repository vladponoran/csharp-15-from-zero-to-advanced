using System.Collections.Frozen;
using BenchmarkDotNet.Attributes;

public class Lookups
{
    private List<string> list = [];
    private HashSet<string> set = [];
    private FrozenSet<string> frozen = [];
    private string[] wanted = [];

    [Params(3, 30, 3_000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Prepare()
    {
        list = [.. Enumerable.Range(0, Count).Select(i => $"Reader {i * 7}")];
        set = [.. list];
        frozen = list.ToFrozenSet();
        var random = new Random(51);
        wanted = [.. Enumerable.Range(0, 100).Select(_ => $"Reader {random.Next(Count) * 7}")];     // equal texts, but other objects
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = 100)]
    public int InList() => CountIn(list);

    [Benchmark(OperationsPerInvoke = 100)]
    public int InHashSet() => CountIn(set);

    [Benchmark(OperationsPerInvoke = 100)]
    public int InFrozenSet() => CountIn(frozen);

    private int CountIn(ICollection<string> names)
    {
        int found = 0;
        foreach (string name in wanted)
        {
            if (names.Contains(name))
            {
                found++;
            }
        }
        return found;
    }
}
