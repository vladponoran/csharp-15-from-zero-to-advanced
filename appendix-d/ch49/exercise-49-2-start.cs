// Exercise 49.2: tests that cannot be trusted
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class BasketTests
{
    private static readonly Basket basket = new();

    [Fact]
    public void Test1()
    {
        basket.Add("Dune", 9.50m);
        Assert.True(basket.Count == 1);
    }

    [Fact]
    public void Test2()
    {
        decimal total = basket.Total;
        Assert.Equal(total, basket.Total);
    }

    [Fact]
    public void Test3()
    {
        try
        {
            basket.Add("Emma", -1m);
        }
        catch (Exception)
        {
        }
    }

    [Fact]
    public void Test4()
    {
        var full = new Basket();
        decimal expected = 0;
        for (int i = 0; i < 5; i++)
        {
            full.Add($"Title {i}", i * 1.5m);
            expected += i * 1.5m;
        }
        if (full.Total > 0)
        {
            Assert.Equal(expected, full.Total);
        }
    }

    [Fact]
    public void Test5() => Assert.Equal(DateTime.Now, new Basket().Created, TimeSpan.FromSeconds(1));

    [Fact]
    public void Test6()
    {
        var one = new Basket();
        one.Add("Dune", 9.50m);
        Assert.Contains("1 book(s), 9", one.ToString());
    }
}

public class Basket
{
    private readonly List<(string Title, decimal Price)> books = [];

    public DateTime Created { get; } = DateTime.Now;
    public int Count => books.Count;
    public decimal Total => books.Sum(book => book.Price);

    public void Add(string title, decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        books.Add((title, price));
    }

    public override string ToString() => $"{Count} book(s), {Total:F2} EUR";
}
