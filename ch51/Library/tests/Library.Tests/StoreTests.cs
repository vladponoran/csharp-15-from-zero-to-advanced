namespace Library.Tests;

public class StoreTests
{
    private readonly KeyedStore<string, Book> books = Samples.NewStore();

    [Fact]
    public void A_removed_item_is_gone_from_the_order_and_from_the_keys()
    {
        Assert.Equal(Samples.Emma, books.Remove(Samples.Emma.Isbn).Value);

        Assert.Equal([Samples.Dune, Samples.Kim], books);
        Assert.DoesNotContain(Samples.Emma.Isbn, books.ByKey);
    }

    [Fact]
    public void An_unknown_key_is_a_problem()
    {
        Assert.Equal(new Problem("no item with the key 42"), books.Remove("42").Value);
        Assert.Equal(3, books.Count);
    }

    [Theory]
    [InlineData("it is being repaired", "Dune (1965) stays in the store: it is being repaired")]
    [InlineData(null, "Dune (1965) stays in the store: refused")]
    public void A_listener_can_refuse(string? reason, string expected)
    {
        books.Removing += (_, e) => (e.Cancel, e.Reason) = (true, reason);

        Assert.Equal(new Problem(expected), books.Remove(Samples.Dune.Isbn).Value);
        Assert.Equal(3, books.Count);
    }

    [Fact]
    public void The_same_key_cannot_be_added_twice()
    {
        Assert.IsType<Problem>(books.Add(Samples.Dune with { Title = "Another Dune" }).Value);
        Assert.Equal("Dune", books.ByKey[Samples.Dune.Isbn].Title);
    }
}
