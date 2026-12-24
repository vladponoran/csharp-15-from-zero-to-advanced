using BenchmarkDotNet.Attributes;

public class Parallelism
{
    private double[] numbers = [];

    [Params(100, 100_000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Prepare() => numbers = [.. Enumerable.Range(1, Count).Select(i => (double)i)];

    [Benchmark(Baseline = true)]
    public double OneThread() => numbers.Sum(Math.Log);

    [Benchmark]
    public double ManyThreads() => numbers.AsParallel().Sum(Math.Log);
}
