// Listing 36.21: an event whose listeners all run, and whose failures are thrown together
var news = new NewsDesk();
news.Published += (_, title) => Console.WriteLine($"  archive: {title}");
news.Published += (_, _) => throw new IOException("the mail server is down");
news.Published += (_, title) => Console.WriteLine($"  screen:  {title}");
news.Published += (_, title) => throw new ArgumentException($"no translation for '{title}'");

try
{
    news.Publish("New opening hours");
}
catch (AggregateException e)
{
    Console.WriteLine(e.Message);
    foreach (Exception inner in e.InnerExceptions)
    {
        Console.WriteLine($"  {inner.GetType().Name}: {inner.Message}");
    }
}

class NewsDesk
{
    public event EventHandler<string>? Published;

    public void Publish(string title)
    {
        List<Exception>? failures = null;                      // created only if something fails
        foreach (EventHandler<string> listener in Delegate.EnumerateInvocationList(Published))
        {
            try
            {
                listener(this, title);
            }
            catch (Exception e)                                // one listener is one unit of work
            {
                (failures ??= []).Add(e);
            }
        }
        if (failures is not null)
        {
            throw new AggregateException($"{failures.Count} listener(s) failed.", failures);
        }
    }
}
