using BenchmarkDotNet.Attributes;

public class Traps
{
    private double number = 1234.5;

    [Benchmark]
    public void Nothing() { }

    [Benchmark]
    public void ThrownAway() => _ = Math.Sqrt(number) / 7.3;   // nobody needs the result

    [Benchmark]
    public double KnownBefore() => Math.Sqrt(1234.5) / 7.3;    // can be calculated in advance

    [Benchmark(Baseline = true)]
    public double Right() => Math.Sqrt(number) / 7.3;
}
