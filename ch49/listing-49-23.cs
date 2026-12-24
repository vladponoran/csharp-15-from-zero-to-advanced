// Listing 49.23: test doubles made by a library
#:package xunit.v3@4.0.4
#:package NSubstitute@6.2.0
#:property UseMicrosoftTestingPlatformRunner=true
#:property PublishAot=false
using NSubstitute;
using Xunit;

public class OrderDeskTests
{
    private readonly ISupplier supplier = Substitute.For<ISupplier>();     // an object of a class that nobody has written
    private readonly CancellationToken token = TestContext.Current.CancellationToken;

    [Fact]
    public async Task Orders_what_is_cheap_enough()
    {
        supplier.PriceAsync("Dune", Arg.Any<CancellationToken>()).Returns(9.50m);

        Assert.True(await new OrderDesk(supplier).BuyAsync("Dune", maximum: 10m, token));

        await supplier.Received(1).OrderAsync("Dune", 9.50m, token);
    }

    [Fact]
    public async Task Does_not_order_what_is_too_expensive()
    {
        supplier.PriceAsync("Dune", Arg.Any<CancellationToken>()).Returns(12m);

        Assert.False(await new OrderDesk(supplier).BuyAsync("Dune", maximum: 10m, token));

        await supplier.DidNotReceive().OrderAsync(Arg.Any<string>(), Arg.Any<decimal>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Asks_again_after_a_failure()
    {
        supplier.PriceAsync("Dune", Arg.Any<CancellationToken>()).Returns(_ => throw new IOException("busy"), _ => 9.50m);

        Assert.True(await new OrderDesk(supplier).BuyAsync("Dune", maximum: 10m, token));

        await supplier.Received(2).PriceAsync("Dune", token);
    }

    [Fact]
    public async Task This_one_fails()
    {
        supplier.PriceAsync("Emma", Arg.Any<CancellationToken>()).Returns(9.50m);          // the test prepares Emma, and buys Dune

        await new OrderDesk(supplier).BuyAsync("Dune", maximum: 10m, token);

        await supplier.Received(1).OrderAsync("Dune", 9.50m, token);
    }
}

public interface ISupplier
{
    Task<decimal> PriceAsync(string title, CancellationToken token);
    Task OrderAsync(string title, decimal price, CancellationToken token);
}

public class OrderDesk(ISupplier supplier)
{
    public async Task<bool> BuyAsync(string title, decimal maximum, CancellationToken token)
    {
        decimal price;
        try
        {
            price = await supplier.PriceAsync(title, token);
        }
        catch (IOException)
        {
            price = await supplier.PriceAsync(title, token);
        }
        if (price > maximum)
        {
            return false;
        }
        await supplier.OrderAsync(title, price, token);
        return true;
    }
}
