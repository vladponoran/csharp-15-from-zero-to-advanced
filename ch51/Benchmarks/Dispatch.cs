using BenchmarkDotNet.Attributes;

public class Dispatch
{
    private const int Length = 1_000;
    private Item[] items = [];
    private readonly Func<Item, int> rule = static item => item.Pages;

    [Params(1, 5)]
    public int Classes { get; set; }

    [GlobalSetup]
    public void Prepare()
    {
        var random = new Random(51);
        items = [.. Enumerable.Range(0, Length).Select(i => (Item)(random.Next(Classes) switch
        {
            0 => new Novel(i),
            1 => new Atlas(i),
            2 => new Magazine(i),
            3 => new Record(i),
            _ => new Game(i),
        }))];
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Length)]
    public int VirtualCall()
    {
        int days = 0;
        foreach (Item item in items)
        {
            days += item.Days();
        }
        return days;
    }

    [Benchmark(OperationsPerInvoke = Length)]
    public int SwitchOnType()
    {
        int days = 0;
        foreach (Item item in items)
        {
            days += item switch { Novel => 21, Atlas => 28, Magazine => 7, Record => 14, _ => 3 };
        }
        return days;
    }

    [Benchmark(OperationsPerInvoke = Length)]
    public int SwitchOnEnum()
    {
        int days = 0;
        foreach (Item item in items)
        {
            days += item.Kind switch { Kind.Novel => 21, Kind.Atlas => 28, Kind.Magazine => 7, Kind.Record => 14, _ => 3 };
        }
        return days;
    }

    [Benchmark(OperationsPerInvoke = Length)]
    public int PropertyRead()
    {
        int pages = 0;
        foreach (Item item in items)
        {
            pages += item.Pages;
        }
        return pages;
    }

    [Benchmark(OperationsPerInvoke = Length)]
    public int DelegateCall()
    {
        int pages = 0;
        foreach (Item item in items)
        {
            pages += rule(item);
        }
        return pages;
    }
}

public enum Kind { Novel, Atlas, Magazine, Record, Game }

public abstract class Item(Kind kind, int pages)
{
    public Kind Kind { get; } = kind;
    public int Pages { get; } = pages;
    public abstract int Days();
}

public sealed class Novel(int pages) : Item(Kind.Novel, pages) { public override int Days() => 21; }
public sealed class Atlas(int pages) : Item(Kind.Atlas, pages) { public override int Days() => 28; }
public sealed class Magazine(int pages) : Item(Kind.Magazine, pages) { public override int Days() => 7; }
public sealed class Record(int pages) : Item(Kind.Record, pages) { public override int Days() => 14; }
public sealed class Game(int pages) : Item(Kind.Game, pages) { public override int Days() => 3; }
