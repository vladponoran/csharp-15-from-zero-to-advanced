using Lectern.App;
using Lectern.Services;

namespace Lectern.Tests;

public sealed class OpenScansTests : IDisposable
{
    private readonly string folder = Path.Combine(AppContext.BaseDirectory, "test-files", Guid.NewGuid().ToString("N"));
    private readonly Story story = new();

    public OpenScansTests() => Directory.CreateDirectory(folder);

    public void Dispose() => Directory.Delete(folder, recursive: true);

    [Fact]
    public async Task What_was_open_is_asked_again_at_the_next_start()
    {
        await TalkAsync(new Source(_ => new NoAnswer("no internet")), "9780141183633\n9780141183633\nwait\nexit");
        Assert.Equal(["9780141183633", "9780141183633"], File.ReadLines(Path.Combine(folder, "scans.txt")));      // two copies, two lines

        await TalkAsync(new Source(ean => new Book(ean, "Kim", 1901, "Rudyard Kipling", 368)), "wait\nexit");
        Assert.Empty(File.ReadLines(Path.Combine(folder, "scans.txt")));
        Assert.Equal(6, story.Reopen().Library.Copies.Count);
    }

    private async Task TalkAsync(ITitleSource source, string lines)
    {
        await using var front = new FrontDesk(story.Reopen());
        await using var intake = new Intake(front, source, workers: 2);
        var scans = new OpenScans(Path.Combine(folder, "scans.txt"));
        await new Conversation(front, intake, new StringReader(lines), TextWriter.Null, echo: false, scans).RunAsync();
    }

    private sealed class Source(Func<Ean, Lookup> answer) : ITitleSource
    {
        public Task<Lookup> FindAsync(Ean ean, CancellationToken token) => Task.FromResult(answer(ean));
    }
}
