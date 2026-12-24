// Listing 39.14: the operations of Interlocked, and what they return
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int count = 10;
Console.WriteLine($"Increment returns {Interlocked.Increment(ref count)}, the variable is {count}");
Console.WriteLine($"Add       returns {Interlocked.Add(ref count, 5)}, the variable is {count}");
Console.WriteLine($"Exchange  returns {Interlocked.Exchange(ref count, 100)}, the variable is {count}");
Console.WriteLine($"CompareExchange(ref count, 200, 100) returns {Interlocked.CompareExchange(ref count, 200, 100)}, the variable is {count}");
Console.WriteLine($"CompareExchange(ref count, 300, 100) returns {Interlocked.CompareExchange(ref count, 300, 100)}, the variable is {count}");

// Four tasks draw tickets: every number is given out exactly once
int last = 0;
int[][] drawn = await Task.WhenAll(Enumerable.Range(0, 4).Select(_ => Task.Run(() =>
{
    var mine = new int[250_000];
    for (int i = 0; i < mine.Length; i++)
    {
        mine[i] = Interlocked.Increment(ref last);             // use the returned value, do not read last again
    }
    return mine;
})));
int[] all = [.. drawn.SelectMany(numbers => numbers)];
Console.WriteLine($"tickets: {all.Length:N0}, different: {all.Distinct().Count():N0}, last: {last:N0}");

// Only the first one gets in
bool started = false;
bool[] first = await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(() => !Interlocked.Exchange(ref started, true))));
Console.WriteLine($"tasks that were the first: {first.Count(f => f)}");
