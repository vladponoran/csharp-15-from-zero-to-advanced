namespace Library.Tests;

public sealed class TitleServiceTests : IDisposable
{
    private readonly ManualClock clock = new(new DateTimeOffset(2027, 3, 1, 9, 0, 0, TimeSpan.Zero));
    private readonly ServiceStandIn network;
    private readonly TitleService service;

    public TitleServiceTests()
    {
        network = new ServiceStandIn(clock, new() { ["9780441013593"] = """{"title":"Dune","author_name":["Frank Herbert"]}""" });
        service = TitleService.Create(network, clock);
    }

    public void Dispose() => network.Dispose();

    // Moves the clock until the answer is there, or until the time limit of the test cancels the token.
    private async Task<object?> FindAsync(string isbn, CancellationToken token)
    {
        Task<Lookup> running = service.FindAsync(isbn, token);
        while (!running.IsCompleted)
        {
            clock.Advance(TimeSpan.FromMilliseconds(100));
            await Task.Delay(1, token);
        }
        return (await running).Value;
    }

    [Fact(Timeout = 10_000)]
    public async Task Finds_a_title() =>
        Assert.Equal(new BookInfo("Dune", "Frank Herbert", null, null), await FindAsync("978-0441013593", TestContext.Current.CancellationToken));

    [Fact(Timeout = 10_000)]
    public async Task Knows_that_a_book_is_unknown() =>
        Assert.Equal(new UnknownBook(), await FindAsync("978-0140424393", TestContext.Current.CancellationToken));

    [Fact(Timeout = 10_000)]
    public async Task Asks_again_when_the_service_is_busy()
    {
        network.BusyAnswers = 1;
        Assert.IsType<BookInfo>(await FindAsync("978-0441013593", TestContext.Current.CancellationToken));
        Assert.Equal(2, network.TakeLog().Split(", ").Length);
    }

    [Fact(Timeout = 10_000)]
    public async Task Gives_up_when_the_service_is_down()
    {
        network.IsDown = true;
        Assert.Equal(new NoAnswer("the service cannot be reached"), await FindAsync("978-0441013593", TestContext.Current.CancellationToken));
    }
}
