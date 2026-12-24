// StandIn.cs: answers like Open Library, but on this computer, and only for a few books. For the listings of Chapter 54
using System.Collections.Concurrent;
using System.Net;

public static class StandIn
{
    // Answers in the form of the real service. The numbers of pages can be different there. For The Grapes of Wrath, the year is missing.
    private static readonly Dictionary<string, string> books = new()
    {
        ["9780441013593"] = Doc("Dune", "Frank Herbert", 1965, 604),
        ["9780141439587"] = Doc("Emma", "Jane Austen", 1815, 474),
        ["9780141183633"] = Doc("Kim", "Rudyard Kipling", 1901, 368),
        ["9780140424393"] = Doc("Paradise Lost", "John Milton", 1667, 512),
        ["9780141439518"] = Doc("Pride and Prejudice", "Jane Austen", 1813, 435),
        ["9780140449136"] = Doc("Crime and Punishment", "Fyodor Dostoyevsky", 1866, 671),
        ["9780141439556"] = Doc("Wuthering Heights", "Emily Brontë", 1847, 416),
        ["9780142437247"] = Doc("Moby Dick", "Herman Melville", 1851, 720),
        ["9780679783275"] = Doc("The Brothers Karamazov", "Fyodor Dostoyevsky", 1880, 912),
        ["9780143039433"] = """{"title":"The Grapes of Wrath","author_name":["John Steinbeck"],"number_of_pages_median":464}""",
        ["9789730000016"] = Doc("Enigma Otiliei", "George Călinescu", 1938, 480),
    };

    // Each number is answered with 503 for the first few times. 0 means: a service without any trouble.
    public static LocalServer Start(TimeSpan latency, int busy = 0)
    {
        var asked = new ConcurrentDictionary<string, int>();
        return new LocalServer(async context =>
        {
            string number = context.Request.QueryString["isbn"] ?? "";
            await Task.Delay(latency);
            if (asked.AddOrUpdate(number, 1, (_, count) => count + 1) <= busy)
            {
                await context.SendAsync("busy", (int)HttpStatusCode.ServiceUnavailable);
                return;
            }
            await context.SendJsonAsync($$"""{"docs":[{{books.GetValueOrDefault(number)}}]}""");
        });
    }

    public static IReadOnlyCollection<string> Numbers => books.Keys;

    private static string Doc(string title, string author, int year, int pages) =>
        $$"""{"title":"{{title}}","author_name":["{{author}}"],"first_publish_year":{{year}},"number_of_pages_median":{{pages}}}""";
}
