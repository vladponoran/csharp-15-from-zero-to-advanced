// Listing 32.9: GroupBy: a sequence of groups, each with a key and the items that have it
Book[] books =
[
    new("Dune", "Herbert", 1965, 412),
    new("Emma", "Austen", 1815, 474),
    new("The Dispossessed", "Le Guin", 1974, 387),
    new("Persuasion", "Austen", 1817, 249),
    new("The Left Hand of Darkness", "le Guin", 1969, 304),
    new("Pride and Prejudice", "Austen", 1813, 480),
];

// Each group is an IGrouping<string, Book>: a Key, and a sequence of the books with that key
IEnumerable<IGrouping<string, Book>> byAuthor = books.GroupBy(b => b.Author);
foreach (IGrouping<string, Book> group in byAuthor)
{
    Console.WriteLine($"{group.Key} ({group.Count()}): {string.Join(", ", group.Select(b => b.Title))}");
}

// An element selector chooses what goes into the groups; a comparer decides which keys are equal
Console.WriteLine("ignoring case, titles only:");
foreach (IGrouping<string, string> group in books.GroupBy(b => b.Author, b => b.Title, StringComparer.OrdinalIgnoreCase))
{
    Console.WriteLine($"  {group.Key}: {string.Join(", ", group)}");
}

// A result selector turns each key and its items into one result
var summary = books.GroupBy(
    b => b.Year / 100 + 1,
    (century, items) => $"century {century}: {items.Count()} books, {items.Sum(b => b.Pages)} pages");
Console.WriteLine(string.Join("; ", summary));

// Listing 26.13 again: counting words and grouping them by length, without a dictionary in sight
string[] words = "the cat and the dog and the bird saw the cat".Split(' ');
Console.WriteLine($"counts:  {string.Join(", ", words.CountBy(w => w))}");
Console.WriteLine($"grouped: {string.Join(", ", words.GroupBy(w => w).Select(g => $"[{g.Key}, {g.Count()}]"))}");
foreach (var group in words.Distinct().GroupBy(w => w.Length))
{
    Console.WriteLine($"{group.Key} letters: {string.Join(", ", group)}");
}

record Book(string Title, string Author, int Year, int Pages);
