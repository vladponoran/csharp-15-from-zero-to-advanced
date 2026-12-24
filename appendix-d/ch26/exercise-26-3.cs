// Exercise 26.3: recommendations from sets of books
var history = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
{
    ["Ana"] = ["Dune", "Emma", "Walden", "Persuasion"],
    ["Ion"] = ["Dune", "Emma", "Beloved", "Ulysses"],
    ["Maria"] = ["Walden", "Beloved"],
    ["Dan"] = ["Dune", "Emma", "Persuasion", "Middlemarch", "Beloved"],
};

foreach (string reader in new[] { "ana", "Maria", "Petru" })
{
    Console.WriteLine($"{reader}: {string.Join(", ", Recommend(history, reader, 2))}");
}

static List<string> Recommend(Dictionary<string, HashSet<string>> history, string reader, int minimumShared)
{
    var result = new SortedSet<string>(StringComparer.Ordinal);       // sorted and without duplicates
    if (!history.TryGetValue(reader, out HashSet<string>? own))
    {
        return ["(unknown reader)"];
    }
    foreach (var (other, books) in history)
    {
        if (ReferenceEquals(books, own))
        {
            continue;                                // the reader's own entry
        }
        var shared = new HashSet<string>(own);
        shared.IntersectWith(books);
        if (shared.Count >= minimumShared)
        {
            var news = new HashSet<string>(books);
            news.ExceptWith(own);
            result.UnionWith(news);
        }
    }
    return result.Count > 0 ? [.. result] : ["(nothing yet)"];
}
