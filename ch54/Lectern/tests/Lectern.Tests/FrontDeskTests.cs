using Lectern.Services;
using static Lectern.Tests.Story;

namespace Lectern.Tests;

public class FrontDeskTests
{
    private readonly Story story = new();

    [Fact]
    public async Task A_copy_is_lent_only_once()
    {
        await using var front = new FrontDesk(story.Desk);
        using var start = new ManualResetEventSlim();
        Task<Decision>[] wishes = [.. Enumerable.Range(0, 100).Select(i => Task.Run(() =>
        {
            start.Wait();
            return front.AskAsync(desk => desk.Handle(new Lend(Dune1, i % 2 == 0 ? Ana : Ion)));
        }))];
        start.Set();
        Decision[] answers = await Task.WhenAll(wishes);
        Assert.Single(answers, answer => answer is Accepted);
        Assert.Single(story.Store.Entries.SelectMany(entry => entry.Events).OfType<CopyLent>());
    }

    [Fact]
    public async Task After_a_failure_nobody_waits_forever()
    {
        await using var front = new FrontDesk(story.Desk);
        using var busy = new ManualResetEventSlim();
        Task<int> first = front.AskAsync(desk => { busy.Wait(); return 1; });
        story.Store.IsFull = true;
        Task<Decision> second = front.AskAsync(desk => desk.Handle(new Lend(Dune1, Ana)));
        Task<int> third = front.AskAsync(desk => 3);                            // stands in the line while the second one fails
        busy.Set();

        Assert.Equal(1, await first);
        await Assert.ThrowsAsync<IOException>(() => second);
        await Assert.ThrowsAsync<IOException>(() => third);
        await Assert.ThrowsAsync<IOException>(() => front.AskAsync(desk => 4));
    }

    [Fact]
    public async Task Whoever_stands_in_the_line_is_still_served()
    {
        var front = new FrontDesk(story.Desk);
        Task<int>[] wishes = [.. Enumerable.Range(0, 100).Select(i => front.AskAsync(desk => i))];
        await front.DisposeAsync();
        Assert.Equal(Enumerable.Range(0, 100), await Task.WhenAll(wishes));
        await Assert.ThrowsAsync<InvalidOperationException>(() => front.AskAsync(desk => 101));
    }
}
