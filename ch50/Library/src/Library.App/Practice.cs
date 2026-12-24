using System.Collections.Immutable;

namespace Library;

// A small library for new colleagues, with a service that is only played. Settings.Read gives it a folder of its own.
public static class Practice
{
    public static ManualClock Clock() => new(new DateTimeOffset(2027, 3, 1, 8, 0, 0, TimeSpan.Zero));

    // The next practice goes on where the last one has ended: at the last line of the journal.
    public static void Continue(ManualClock clock, ImmutableArray<JournalEntry> earlier)
    {
        if (earlier is [.., { At: DateTimeOffset last }] && last > clock.GetUtcNow())
        {
            clock.Advance(last - clock.GetUtcNow());
        }
    }

    public static HttpMessageHandler Network(TimeProvider clock) => new ServiceStandIn(clock, new()
    {
        ["9780140424393"] = """{"title":"Paradise Lost","author_name":["John Milton"],"first_publish_year":1667,"number_of_pages_median":512}""",
    });

    public static async Task PrepareAsync(string folder)
    {
        Directory.CreateDirectory(folder);
        if (File.Exists(Path.Combine(folder, "catalog.json")))
        {
            return;
        }
        await new SavedCatalog(Path.Combine(folder, "catalog.json")).SaveAsync(
        [
            new Book("978-0441013593", "Dune", "Herbert", 1965, 412),
            new Book("978-0141439587", "Emma", "Austen", 1815, 474),
        ]);
        await File.WriteAllLinesAsync(Path.Combine(folder, "members.txt"), ["1;Ana", "2;Ion"]);
    }
}
