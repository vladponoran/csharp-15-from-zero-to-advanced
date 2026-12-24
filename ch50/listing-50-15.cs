// Listing 50.15: new abilities by wrapping
using System.Diagnostics;

var remote = new RemoteTitles();
ITitles plain = remote;
ITitles cached = new CachedTitles(remote);
ITitles careful = new CachedTitles(new RetryingTitles(remote, attempts: 3));

Try("plain", plain);
Try("cached", cached);
Try("cached and retrying", careful);

void Try(string name, ITitles titles)
{
    remote.Requests = 0;
    var answers = new List<string>();
    foreach (string isbn in (string[])["1", "2", "1", "1"])
    {
        try
        {
            answers.Add(titles.Find(isbn));
        }
        catch (IOException e)
        {
            answers.Add(e.Message);
        }
    }
    Console.WriteLine($"{name}: {string.Join(", ", answers)} ({remote.Requests} requests)");
}

public interface ITitles
{
    string Find(string isbn);
}

public sealed class RemoteTitles : ITitles
{
    public int Requests { get; set; }

    public string Find(string isbn) => ++Requests % 3 == 1 ? throw new IOException("no answer") : isbn == "1" ? "Dune" : "Emma";
}

public sealed class CachedTitles(ITitles inner) : ITitles
{
    private readonly Dictionary<string, string> known = [];

    public string Find(string isbn)
    {
        if (!known.TryGetValue(isbn, out string? title))
        {
            title = inner.Find(isbn);
            known.Add(isbn, title);
        }
        return title;
    }
}

public sealed class RetryingTitles(ITitles inner, int attempts) : ITitles
{
    public string Find(string isbn)
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return inner.Find(isbn);
            }
            catch (IOException) when (attempt < attempts)
            {
            }
        }
    }
}
