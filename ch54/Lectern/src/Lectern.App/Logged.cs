using Lectern.Services;
using Microsoft.Extensions.Logging;

namespace Lectern.App;

// A store that also tells the log what has happened. The desk does not notice the difference.
public sealed class LoggedStore(IEventStore inner, ILogger<LoggedStore> logger) : IEventStore
{
    public IReadOnlyList<Entry> Entries => inner.Entries;

    public void Append(Entry entry)
    {
        inner.Append(entry);                                                    // if this fails, nothing has happened, and nothing is logged
        if (logger.IsEnabled(LogLevel.Information))
        {
            foreach (Event happened in entry.Events)
            {
                logger.Happened(Describe(happened));
            }
        }
    }

    // Only numbers. A name, a reason or an amount that somebody owes does not belong in a log, and each _ is such a value.
    public static string Describe(Event happened) => happened switch
    {
        TitleAdded(var title) => $"title {title.Ean} added",
        CopyAdded(var copy, var ean) => $"copy {copy} of {ean} added",
        CopyWithdrawn(var copy, _) => $"copy {copy} withdrawn",
        MemberJoined(var member, _, _, _) => $"member {member} joined",
        MembershipExtended(var member, _) => $"membership of {member} extended",
        CopyLent(var copy, var member, _) => $"copy {copy} lent to {member}",
        LoanRenewed(var copy, _) => $"loan of {copy} renewed",
        CopyReturned(var copy) => $"copy {copy} returned",
        HoldPlaced(var ean, var member) => $"{member} waits for {ean}",
        HoldCancelled(var ean, var member) => $"{member} no longer waits for {ean}",
        CopySetAside(var copy, var member, _) => $"copy {copy} set aside for {member}",
        CopyReleased(var copy) => $"copy {copy} released",
        FeeCharged(var member, _, var copy) => $"fee for {copy} charged to {member}",
        FeePaid(var member, _) => $"{member} has paid",
        LoanUndone(var copy, var member, _) => $"loan of {copy} to {member} undone",
        FeeWaived(var member, _, _) => $"fee of {member} waived",
    };
}

// A source that also tells the log when the service is in trouble.
public sealed class LoggedSource(ITitleSource inner, ILogger<LoggedSource> logger) : ITitleSource
{
    public async Task<Lookup> FindAsync(Ean ean, CancellationToken token)
    {
        Lookup answer = await inner.FindAsync(ean, token);
        if (answer is NoAnswer(var reason))
        {
            logger.NoAnswer(ean, reason);
        }
        else
        {
            logger.Answered(ean, answer.Value!.GetType().Name);
        }
        return answer;
    }
}

// All the messages of the program, with their numbers.
internal static partial class Messages
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Lectern {Version} has started: {Entries} entries, {Workers} workers, {Service}")]
    public static partial void Started(this ILogger logger, Version? version, int entries, int workers, Uri service);

    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "Lectern has ended")]
    public static partial void Ended(this ILogger logger);

    [LoggerMessage(EventId = 3, Level = LogLevel.Error, Message = "Lectern does not start: {Problem}")]
    public static partial void NotStarted(this ILogger logger, string problem);

    [LoggerMessage(EventId = 4, Level = LogLevel.Critical, Message = "Lectern has stopped, because something could not be written")]
    public static partial void Stopped(this ILogger logger, Exception e);

    // Nobody knows what stands in the message of an exception that nobody has expected. So only its type and its place are written.
    [LoggerMessage(EventId = 5, Level = LogLevel.Critical, Message = "Lectern has stopped, because it contains a mistake: {Kind} {Place}")]
    public static partial void Failed(this ILogger logger, string kind, string? place);

    [LoggerMessage(EventId = 10, Level = LogLevel.Information, Message = "{Happened}")]
    public static partial void Happened(this ILogger logger, string happened);

    [LoggerMessage(EventId = 20, Level = LogLevel.Warning, Message = "No answer for {Ean}: {Reason}")]
    public static partial void NoAnswer(this ILogger logger, Ean ean, string reason);

    [LoggerMessage(EventId = 21, Level = LogLevel.Debug, Message = "The answer for {Ean} is {Kind}")]
    public static partial void Answered(this ILogger logger, Ean ean, string kind);
}
