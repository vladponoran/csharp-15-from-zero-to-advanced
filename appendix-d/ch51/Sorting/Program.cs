using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;

BenchmarkRunner.Run<Sorting>(ManualConfig.Create(DefaultConfig.Instance)
    .AddJob(Job.ShortRun.WithPowerPlan(PowerPlan.UserPowerPlan))
    .HideColumns(Column.RatioSD), args);

public class Sorting
{
    private int[] numbers = [];
    private readonly int[] copy = new int[10_000];

    [GlobalSetup]
    public void Prepare()
    {
        var random = new Random(51);                                           // the same numbers for everybody, and in each run
        numbers = [.. Enumerable.Range(0, 10_000).Select(_ => random.Next())];
    }

    [Benchmark]
    public int[] OnlyTheCopy()                                                 // a part of the other two: now we know how small it is
    {
        numbers.CopyTo(copy, 0);
        return copy;
    }

    [Benchmark(Baseline = true)]
    public int[] ArraySort()
    {
        numbers.CopyTo(copy, 0);
        Array.Sort(copy);
        return copy;
    }

    [Benchmark]
    public int[] LinqOrder() => numbers.Order().ToArray();
}
