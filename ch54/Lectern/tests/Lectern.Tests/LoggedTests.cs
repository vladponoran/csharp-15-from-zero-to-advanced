using Lectern.App;
using Lectern.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using static Lectern.Tests.Story;

namespace Lectern.Tests;

public class LoggedTests
{
    // The random commands of listing 53.34, and a log that must never contain a name or a reason.
    [Fact]
    public void The_log_knows_no_names_and_no_reasons()
    {
        var logger = new FakeLogger<LoggedStore>();
        var random = new Random(54);
        var story = new Story();
        var desk = (Desk)Desk.Open(new LoggedStore(story.Store, logger), new Rulebook(new Policy()), TimeProvider.System).Value!;
        for (int i = 0; i < 2000; i++)
        {
            desk.Handle(InvariantTests.AnyCommand(random, desk.Library));
        }
        desk.Handle(new Join("Eva Marin", MemberKind.Adult));

        string[] messages = [.. logger.Collector.GetSnapshot().Select(record => record.Message)];
        Assert.InRange(messages.Length, 500, 5000);
        string[] secrets = ["Ana", "Radu", "Ion", "Pop", "Mia", "Eva", "Marin", "wrong", "mistake", "damaged", "EUR", "20"];
        Assert.All(messages, message => Assert.DoesNotContain(message.Split(' '), secrets.Contains));
    }

    [Fact]
    public void What_was_not_written_is_not_in_the_log()
    {
        var logger = new FakeLogger<LoggedStore>();
        var store = new MemoryStore { IsFull = true };
        Assert.Throws<IOException>(() => new LoggedStore(store, logger).Append(new Entry(DateTimeOffset.UnixEpoch, [new CopyReturned(Dune1)])));
        Assert.Equal(0, logger.Collector.Count);
    }

    [Fact]
    public async Task Only_a_missing_answer_is_a_warning()
    {
        var logger = new FakeLogger<LoggedSource>();
        await new LoggedSource(new Always(new NotKnown()), logger).FindAsync(DuneNumber, TestContext.Current.CancellationToken);
        await new LoggedSource(new Always(new NoAnswer("busy")), logger).FindAsync(DuneNumber, TestContext.Current.CancellationToken);
        FakeLogRecord warning = Assert.Single(logger.Collector.GetSnapshot(), record => record.Level >= LogLevel.Warning);
        Assert.Equal("9780441013593", warning.GetStructuredStateValue("Ean"));
    }

    private sealed class Always(Lookup answer) : ITitleSource
    {
        public Task<Lookup> FindAsync(Ean ean, CancellationToken token) => Task.FromResult(answer);
    }
}
