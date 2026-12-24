// Exercise 49.2: tests that can be trusted
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using System.Globalization;
using Xunit;

public class BasketTests
{
    private static readonly DateTimeOffset noon = new(2027, 3, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly Basket basket = new(new StoppedClock(noon));              // a new one for each test

    [Fact]
    public void A_new_basket_is_empty()
    {
        Assert.Equal(0, basket.Count);
        Assert.Equal(0m, basket.Total);
        Assert.Equal(noon, basket.Created);
    }

    [Fact]
    public void Adding_changes_count_and_total()
    {
        basket.Add("Dune", 9.50m);
        basket.Add("Emma", 7.25m);
        Assert.Equal(2, basket.Count);
        Assert.Equal(16.75m, basket.Total);                                    // calculated by hand
    }

    [Fact]
    public void A_negative_price_is_refused_and_changes_nothing()
    {
        Assert.Throws<ArgumentOutOfRangeException>("price", () => basket.Add("Emma", -1m));
        Assert.Equal(0, basket.Count);
    }

    [CulturedFact(["en-US", "ro-RO"])]
    public void The_text_has_the_same_form_in_every_culture()
    {
        basket.Add("Dune", 9.50m);
        Assert.Equal("1 book(s), 9.50 EUR", basket.ToString());
    }
}

public sealed class StoppedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

public class Basket(TimeProvider clock)
{
    private readonly List<(string Title, decimal Price)> books = [];

    public DateTimeOffset Created { get; } = clock.GetUtcNow();
    public int Count => books.Count;
    public decimal Total => books.Sum(book => book.Price);

    public void Add(string title, decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        books.Add((title, price));
    }

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Count} book(s), {Total:F2} EUR");
}
