using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;

BenchmarkRunner.Run<Sorting>(ManualConfig.Create(DefaultConfig.Instance)
    .AddJob(Job.ShortRun.WithPowerPlan(PowerPlan.UserPowerPlan)), args);

public class Sorting
{
    private readonly int[] numbers = [.. Enumerable.Range(0, 10_000).Select(_ => Random.Shared.Next())];

    [Benchmark]
    public void ArraySort() => Array.Sort(numbers);

    [Benchmark]
    public void LinqOrder() => numbers.Order();

    [Benchmark]
    public int[] SortedCopy()
    {
        int[] copy = [.. Enumerable.Range(0, 10_000).Select(_ => Random.Shared.Next())];
        Array.Sort(copy);
        return copy;
    }
}
