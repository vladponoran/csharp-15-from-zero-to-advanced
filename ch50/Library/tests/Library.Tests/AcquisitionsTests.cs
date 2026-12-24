using System.Collections.Immutable;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

namespace Library.Tests;

// No file and no network: the two interfaces of the acquisitions are played by small classes.
public class AcquisitionsTests
{
    private const string Kim = "978-0141183633", Emma = "978-0141439587", Unknown = "978-0394753522";

    private readonly CatalogInMemory catalog = new() { Content = [Samples.Dune] };
    private readonly FakeLogger<Acquisitions> logger = new();

    private async Task<AcquisitionReport> RunAsync(Func<string, Lookup> service, params string[] scanned)
    {
        var acquisitions = new Acquisitions(catalog, new Titles(service), logger);
        return Assert.IsType<AcquisitionReport>((await acquisitions.RunAsync(scanned, Samples.Today, TestContext.Current.CancellationToken)).Value);
    }

    [Fact]
    public async Task A_book_that_is_found_comes_into_the_catalog()
    {
        AcquisitionReport report = await RunAsync(_ => new BookInfo("Kim", "Kipling", 1901, 368), Kim);

        Assert.Empty(report.Problems);
        Assert.Equal([Samples.Dune, Samples.Kim with { Added = Samples.Today }], catalog.Content);
    }

    [Fact]
    public async Task Without_a_new_book_nothing_is_saved()
    {
        AcquisitionReport report = await RunAsync(_ => new UnknownBook(), Unknown, Samples.Dune.Isbn);

        Assert.Equal([new Problem($"nobody knows {Unknown}"), new Problem($"{Samples.Dune.Isbn} is already there")], report.Problems);
        Assert.Equal(0, catalog.Saved);
        Assert.DoesNotContain(logger.Collector.GetSnapshot(), entry => entry.Level >= LogLevel.Warning);      // no reason to wake up anybody
    }

    [Fact]
    public async Task A_silent_service_is_asked_once_and_leaves_a_warning()
    {
        var asked = new List<string>();
        AcquisitionReport report = await RunAsync(isbn => { asked.Add(isbn); return new NoAnswer("too slow"); }, Kim, Emma);

        Assert.Equal([Kim], asked);
        Assert.Equal([Kim, Emma], report.Later);
        FakeLogRecord warning = Assert.Single(logger.Collector.GetSnapshot(), entry => entry.Level == LogLevel.Warning);
        Assert.Equal(Kim, warning.GetStructuredStateValue("Isbn"));
    }

    private sealed class Titles(Func<string, Lookup> answer) : ITitleSource
    {
        public Task<Lookup> FindAsync(string isbn, CancellationToken token = default) => Task.FromResult(answer(isbn));
    }

    private sealed class CatalogInMemory : ICatalogStorage
    {
        public ImmutableArray<Publication> Content { get; set; } = [];
        public int Saved { get; private set; }

        public Task<Result<ImmutableArray<Publication>>> LoadAsync(CancellationToken token = default) =>
            Task.FromResult<Result<ImmutableArray<Publication>>>(Content);

        public Task SaveAsync(IEnumerable<Publication> publications, CancellationToken token = default)
        {
            Content = [.. publications];
            Saved++;
            return Task.CompletedTask;
        }
    }
}
