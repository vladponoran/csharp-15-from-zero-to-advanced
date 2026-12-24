namespace Library.Tests;

public class FullJoinTests
{
    // One row of the result as a text. A dash stands for null.
    private static string Pair(string? left, string? right) => $"{left ?? "-"}/{right ?? "-"}";

    [Theory]
    [InlineData("a b", "b c", "a/-, b/b, -/c")]
    [InlineData("b b", "b b", "b/b, b/b, b/b, b/b")]
    [InlineData("", "c b", "-/c, -/b")]
    [InlineData("c b", "", "c/-, b/-")]
    [InlineData("", "", "")]
    public void Examples(string left, string right, string expected)
    {
        string[] outer = left.Split(' ', StringSplitOptions.RemoveEmptyEntries), inner = right.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(expected, string.Join(", ", OlderLinq.FullJoin(outer, inner, o => o, i => i, Pair)));
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void Does_the_same_as_the_original()
    {
        var random = new Random(2027);
        for (int round = 0; round < 10_000; round++)
        {
            string?[] outer = Items(), inner = Items();
            Assert.Equal(Enumerable.FullJoin(outer, inner, Key, Key, Pair, StringComparer.OrdinalIgnoreCase),
                         OlderLinq.FullJoin(outer, inner, Key, Key, Pair, StringComparer.OrdinalIgnoreCase));
        }

        // Few letters, so that there are partners, repetitions, and keys on one side only. A zero gives null.
        string?[] Items() => [.. Enumerable.Range(0, random.Next(6)).Select(i => random.Next(6) is > 0 and int n ? $"{"aAbBc"[n - 1]}{i}" : null)];

        static string? Key(string? item) => item?[..1];                        // the same key for "a0", "a3" and "A1"
    }
#endif
}
