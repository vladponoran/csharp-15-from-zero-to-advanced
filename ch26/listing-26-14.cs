// Listing 26.14: the cost of a bad hash code
using System.Diagnostics;

const int N = 20_000;
var stopwatch = Stopwatch.StartNew();

var good = new Dictionary<GoodKey, int>();
for (int i = 0; i < N; i++)
{
    good[new GoodKey(i)] = i;
}
Console.WriteLine($"good hash code:     {stopwatch.Elapsed.TotalMilliseconds,8:F1} ms");

stopwatch.Restart();
var bad = new Dictionary<BadKey, int>();
for (int i = 0; i < N; i++)
{
    bad[new BadKey(i)] = i;                          // every key lands in the same bucket
}
Console.WriteLine($"constant hash code: {stopwatch.Elapsed.TotalMilliseconds,8:F1} ms");
Console.WriteLine($"both hold {good.Count} and {bad.Count} keys, and both find key 123: {good.ContainsKey(new(123))}, {bad.ContainsKey(new(123))}");

readonly record struct GoodKey(int Id);

readonly struct BadKey(int id) : IEquatable<BadKey>
{
    public int Id { get; } = id;
    public bool Equals(BadKey other) => Id == other.Id;
    public override bool Equals(object? obj) => obj is BadKey other && Equals(other);
    public override int GetHashCode() => 42;         // legal, but every key collides
}
