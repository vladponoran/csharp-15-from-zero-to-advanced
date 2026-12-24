using System.Collections.Immutable;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

namespace Library.Tests;

// The conversation at the counter, with a practice library in a folder of its own.
public sealed class CounterTests : IDisposable
{
    private readonly string folder = Path.Combine(AppContext.BaseDirectory, "test-files", Guid.NewGuid().ToString("N"));
    private readonly FakeLogger<Counter> logger = new();
    private readonly ManualClock time = Practice.Clock();

    public void Dispose() => Directory.Delete(folder, recursive: true);        // only what this test has created

    private async Task<SavedDesk> OpenAsync()
    {
        await Practice.PrepareAsync(folder);
        var members = Assert.IsType<ImmutableArray<Member>>(MemberFile.Load(Path.Combine(folder, "members.txt")).Value);
        var clock = new LibraryClock(time, TimeZoneInfo.Utc);
        var hours = new OpeningHours(new Dictionary<DayOfWeek, (TimeOnly, TimeOnly)> { [DayOfWeek.Monday] = (new(9, 0), new(18, 0)) }, []);
        return Assert.IsType<SavedDesk>((await SavedDesk.OpenAsync(folder, members, Fines.PerDay(0.25m), clock, hours)).Value);
    }

    private async Task<string> TalkAsync(SavedDesk desk, ICatalogStorage storage, string input)
    {
        var acquisitions = new Acquisitions(storage, TitleService.Create(Practice.Network(time), TimeProvider.System), new FakeLogger<Acquisitions>());
        var counter = new Counter(desk, acquisitions, new LibraryClock(time, TimeZoneInfo.Utc), logger, time);
        var output = new StringWriter { NewLine = "\n" };
        await counter.RunAsync(new StringReader(input), output, echo: false, TestContext.Current.CancellationToken);
        return output.ToString();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_file_that_cannot_be_written_does_not_stop_the_work(bool isProtected)
    {
        using SavedDesk desk = await OpenAsync();
        Exception trouble = isProtected ? new UnauthorizedAccessException("write-protected") : new IOException("the disk is full");

        string output = await TalkAsync(desk, new BrokenStorage(trouble), "new 978-0140424393\nlend dune to Ana");

        Assert.StartsWith("> ? this did not work, please tell the office\n> lent: Dune to Ana", output);
        FakeLogRecord error = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal((LogLevel.Error, trouble), (error.Level, error.Exception));
    }

    [Fact]
    public async Task The_next_practice_goes_on_where_the_last_one_has_ended()
    {
        using (SavedDesk first = await OpenAsync())
        {
            await TalkAsync(first, new SavedCatalog(Path.Combine(folder, "catalog.json")), "lend dune to Ana\nwait 30\nreturn dune");
        }
        ManualClock next = Practice.Clock();
        using SavedDesk second = await OpenAsync();
        Practice.Continue(next, second.Earlier);
        Assert.Equal(time.GetUtcNow(), next.GetUtcNow());
    }

    private sealed class BrokenStorage(Exception trouble) : ICatalogStorage
    {
        public Task<Result<ImmutableArray<Publication>>> LoadAsync(CancellationToken token = default) =>
            Task.FromResult<Result<ImmutableArray<Publication>>>(ImmutableArray<Publication>.Empty);

        public Task SaveAsync(IEnumerable<Publication> publications, CancellationToken token = default) => Task.FromException(trouble);
    }
}
