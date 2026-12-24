#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
// Listing 50.37: one contract, and the same tests for everybody who signs it
using Xunit;

// People wait and are called one after the other.
public interface IWaitingLine
{
    int Count { get; }
    void Add(string name);                                                    // everybody who is added will be called some day
    string? Next();                                                           // in the order of arrival; null if nobody is there
}

public abstract class WaitingLineContract
{
    protected abstract IWaitingLine Create();                                 // the only thing that is different

    [Fact]
    public void An_empty_line_calls_nobody() => Assert.Null(Create().Next());

    [Fact]
    public void Everybody_is_called_in_the_order_of_arrival()
    {
        IWaitingLine line = Create();
        string[] names = ["Ana", "Ion", "Mara"];
        foreach (string name in names)
        {
            line.Add(name);
        }
        Assert.Equal(3, line.Count);
        Assert.Equal(names, (string?[])[line.Next(), line.Next(), line.Next()]);
        Assert.Equal(0, line.Count);
    }
}

public class SimpleLineTests : WaitingLineContract
{
    protected override IWaitingLine Create() => new SimpleLine();
}

public class ShortLineTests : WaitingLineContract
{
    protected override IWaitingLine Create() => new ShortLine(places: 2);
}

public sealed class SimpleLine : IWaitingLine
{
    private readonly Queue<string> names = [];
    public int Count => names.Count;
    public void Add(string name) => names.Enqueue(name);
    public string? Next() => names.TryDequeue(out string? name) ? name : null;
}

// For a small room. Whoever does not fit in is forgotten without a word
public sealed class ShortLine(int places) : IWaitingLine
{
    private readonly Queue<string> names = [];
    public int Count => names.Count;
    public string? Next() => names.TryDequeue(out string? name) ? name : null;

    public void Add(string name)
    {
        if (names.Count < places)
        {
            names.Enqueue(name);
        }
    }
}
