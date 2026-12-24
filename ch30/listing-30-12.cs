// Listing 30.12: a listener that throws, and a publisher that protects the others
var feed = new NewsFeed();
feed.Published += (sender, e) => Console.WriteLine($"  screen: {e.Headline}");
feed.Published += (sender, e) => throw new InvalidOperationException("the mail server is down");
feed.Published += (sender, e) => Console.WriteLine($"  archive: {e.Headline}");

Console.WriteLine("raised with ?.Invoke:");
try
{
    feed.PublishSimply("Library opens on Sundays");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  the publisher's caller got: {ex.Message}");
}

Console.WriteLine("raised listener by listener:");
int failures = feed.PublishSafely("New books in March");
Console.WriteLine($"  {failures} listener(s) failed; the publisher went on");

public sealed record HeadlineEventArgs(string Headline);

public sealed class NewsFeed
{
    public event EventHandler<HeadlineEventArgs>? Published;

    public void PublishSimply(string headline) =>
        Published?.Invoke(this, new HeadlineEventArgs(headline));    // stops at the first exception

    public int PublishSafely(string headline)
    {
        EventHandler<HeadlineEventArgs>? handlers = Published;      // read the field once
        if (handlers is null)
        {
            return 0;
        }
        var e = new HeadlineEventArgs(headline);
        int failures = 0;
        foreach (Delegate d in handlers.GetInvocationList())
        {
            var handler = (EventHandler<HeadlineEventArgs>)d;
            try
            {
                handler(this, e);
            }
            catch (Exception ex)
            {
                failures++;
                Console.WriteLine($"  listener {handler.Method.Name} failed: {ex.Message}");
            }
        }
        return failures;
    }
}
