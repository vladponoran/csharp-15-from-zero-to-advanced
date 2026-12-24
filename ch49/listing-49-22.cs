// Listing 49.22: test doubles written by hand
#:package xunit.v3@4.0.4
#:property UseMicrosoftTestingPlatformRunner=true
using Xunit;

public class RemindersTests
{
    private static readonly Loan dune = new("Dune", "ana@example.com", new DateOnly(2027, 3, 22)),
                                 emma = new("Emma", "ion@example.com", new DateOnly(2027, 3, 22)),
                                 kim = new("Kim", "ana@example.com", new DateOnly(2027, 3, 25));

    private readonly FakeMailbox mailbox = new();

    private Reminders On(int day, params Loan[] loans) =>
        new(() => loans, mailbox, new StoppedClock(new DateTimeOffset(2027, 3, day, 12, 0, 0, TimeSpan.Zero)));

    [Fact]
    public async Task Only_books_for_tomorrow_are_mentioned()
    {
        int sent = await On(21, dune, emma, kim).SendAsync(TestContext.Current.CancellationToken);

        Assert.Equal(2, sent);
        Assert.Equal(["to ana@example.com: Dune is due tomorrow", "to ion@example.com: Emma is due tomorrow"], mailbox.Letters);
    }

    [Fact]
    public async Task Nothing_to_do_means_no_mail()
    {
        Assert.Equal(0, await On(20, dune, emma, kim).SendAsync(TestContext.Current.CancellationToken));
        Assert.Empty(mailbox.Letters);
    }

    [Fact]
    public async Task A_broken_address_does_not_stop_the_others()
    {
        mailbox.Broken.Add("ana@example.com");

        int sent = await On(21, dune, emma).SendAsync(TestContext.Current.CancellationToken);

        Assert.Equal(1, sent);
        Assert.Equal("to ion@example.com: Emma is due tomorrow", Assert.Single(mailbox.Letters));
    }
}

// A stub: it gives the answer that the test needs.
public sealed class StoppedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;    // not the one of the computer
}

// A fake that is also a spy: it works, but only in memory, and it remembers what has happened.
public sealed class FakeMailbox : IMailbox
{
    public List<string> Letters { get; } = [];

    public HashSet<string> Broken { get; } = [];

    public Task SendAsync(string to, string text, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (Broken.Contains(to))
        {
            return Task.FromException(new IOException($"cannot reach {to}"));
        }
        Letters.Add($"to {to}: {text}");
        return Task.CompletedTask;
    }
}

public interface IMailbox
{
    Task SendAsync(string to, string text, CancellationToken token);
}

public record Loan(string Title, string Address, DateOnly Due);

public class Reminders(Func<IEnumerable<Loan>> loans, IMailbox mailbox, TimeProvider clock)
{
    // Writes to everybody whose book is due tomorrow, and returns the number of mails.
    public async Task<int> SendAsync(CancellationToken token)
    {
        DateOnly tomorrow = DateOnly.FromDateTime(clock.GetLocalNow().Date).AddDays(1);
        int sent = 0;
        foreach (Loan loan in loans().Where(loan => loan.Due == tomorrow))
        {
            try
            {
                await mailbox.SendAsync(loan.Address, $"{loan.Title} is due tomorrow", token);
                sent++;
            }
            catch (IOException)
            {
                // the next reader still wants to know
            }
        }
        return sent;
    }
}
