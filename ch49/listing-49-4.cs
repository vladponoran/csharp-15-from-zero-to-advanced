// Listing 49.4: every test gets an object of its own
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public sealed class ShelfTests : IDisposable
{
    private static int created;
    private readonly int number = Interlocked.Increment(ref created);
    private readonly List<string> shelf = ["Dune"];

    public ShelfTests() => Say("constructor");

    [Fact]
    public void A_new_book_is_added()
    {
        shelf.Add("Emma");
        Say($"test: {shelf.Count} books");
        Assert.Equal(2, shelf.Count);
    }

    [Fact]
    public void There_is_one_book_at_the_beginning()
    {
        Say($"test: {shelf.Count} book");
        Assert.Single(shelf);
    }

    [Fact]
    public void This_one_fails()
    {
        Say("test: before the assertion");
        Assert.Empty(shelf);
        Say("test: after the assertion");
    }

    public void Dispose() => Say("Dispose");

    private void Say(string text) => Console.WriteLine($"object {number}, {text}");
}
