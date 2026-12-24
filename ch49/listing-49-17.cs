// Listing 49.17: tests for exceptions that go wrong
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class PageTests
{
    [Fact]
    public void Another_type() => Assert.Throws<ArgumentException>(() => Pages.Range(-1, 5));

    [Fact]
    public void Nothing_happens() => Assert.Throws<ArgumentOutOfRangeException>(() => Pages.RangeLater(-1, 5));

    [Fact]
    public void Until_somebody_walks_through_it() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Pages.RangeLater(-1, 5).ToList());

    [Fact]
    public void The_right_exception_from_the_wrong_line() => Assert.Throws<ArgumentOutOfRangeException>(() =>
    {
        int first = "p. 12".LastIndexOf('#');                      // -1: a mistake in the test itself
        int last = int.Parse("p. 12"[first..].Trim());
        Pages.Range(last, 5);
    });
}

public static class Pages
{
    public static IEnumerable<int> Range(int first, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(first);        // at once
        return RangeLater(first, count);
    }

    public static IEnumerable<int> RangeLater(int first, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(first);        // an iterator: only when the first element is wanted
        for (int i = 0; i < count; i++)
        {
            yield return first + i;
        }
    }
}
