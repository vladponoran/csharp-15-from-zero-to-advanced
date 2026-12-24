// Listing 38.19: how a token reaches an async iterator
#pragma warning disable CS8425                                 // for the version without the attribute
using System.Runtime.CompilerServices;

using var a = new CancellationTokenSource();
using var b = new CancellationTokenSource();

Console.WriteLine($"no token at all:       {await TicksAsync().FirstAsync()}");
Console.WriteLine($"as an argument:        {await TicksAsync(a.Token).FirstAsync()}");
Console.WriteLine($"for the enumeration:   {await TicksAsync().FirstAsync(b.Token)}");         // LINQ uses WithCancellation
Console.WriteLine($"without the attribute: {await DeafTicksAsync().FirstAsync(b.Token)}");

// Both: the iterator receives a combined token
int count = 0;
try
{
    await foreach (string tick in TicksAsync(a.Token).WithCancellation(b.Token))
    {
        if (++count == 2)
        {
            b.Cancel();                                        // a.Cancel() would have the same effect
        }
    }
}
catch (OperationCanceledException)
{
    Console.WriteLine($"both tokens: stopped after {count} ticks");
}

// The loop itself does not look at the token; only the iterator can
count = 0;
await foreach (string tick in DeafTicksAsync().WithCancellation(b.Token))          // already canceled
{
    count++;
}
Console.WriteLine($"canceled, but deaf: {count} ticks");

static async IAsyncEnumerable<string> TicksAsync([EnumeratorCancellation] CancellationToken token = default)
{
    for (int n = 1; n <= 4; n++)
    {
        await Task.Delay(10, token);
        yield return $"tick {n}, can be canceled: {token.CanBeCanceled}";
    }
}

static async IAsyncEnumerable<string> DeafTicksAsync(CancellationToken token = default)
{
    for (int n = 1; n <= 4; n++)
    {
        await Task.Delay(10, token);
        yield return $"tick {n}, can be canceled: {token.CanBeCanceled}";
    }
}
