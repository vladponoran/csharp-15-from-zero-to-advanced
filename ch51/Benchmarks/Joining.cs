using System.Text;
using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class Joining
{
    private string[] words = [];

    [Params(10, 1_000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Prepare() => words = [.. Enumerable.Range(0, Count).Select(i => $"word{i}")];

    [Benchmark(Baseline = true)]
    public string Plus()
    {
        string text = "";
        foreach (string word in words)
        {
            text += word;
        }
        return text;
    }

    [Benchmark]
    public string Builder()
    {
        var text = new StringBuilder();
        foreach (string word in words)
        {
            text.Append(word);
        }
        return text.ToString();
    }

    [Benchmark]
    public string Concat() => string.Concat(words);
}
