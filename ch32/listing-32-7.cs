// Listing 32.7: Any, All and Contains: questions with a yes or no answer
Book[] books =
[
    new("Dune", "Herbert", 1965, 412),
    new("Emma", "Austen", 1815, 474),
    new("Persuasion", "Austen", 1817, 249),
    new("Neuromancer", "Gibson", 1984, 271),
];

Console.WriteLine($"Any():                   {books.Any()}");
Console.WriteLine($"Any(before 1800):        {books.Any(b => b.Year < 1800)}");
Console.WriteLine($"All(over 200 pages):     {books.All(b => b.Pages > 200)}");
Console.WriteLine($"All(by Austen):          {books.All(b => b.Author == "Austen")}");

// Any stops at the first match; Count() > 0 counts everything to answer the same question
int reads = 0;
IEnumerable<int> Years()
{
    foreach (Book book in books)
    {
        reads++;
        yield return book.Year;
    }
}
bool any = Years().Any(y => y < 1900);
Console.WriteLine($"Any(y < 1900): {any}, read {reads}");
reads = 0;
bool counted = Years().Count(y => y < 1900) > 0;
Console.WriteLine($"Count(y < 1900) > 0: {counted}, read {reads}");

// On an empty sequence, Any is false and All is true: no item breaks the rule
Book[] none = [];
Console.WriteLine($"empty: Any {none.Any()}, All(over 9000 pages) {none.All(b => b.Pages > 9000)}");

// Contains uses Equals, or a comparer passed as an argument
string[] authors = ["Herbert", "Austen", "Gibson"];
Console.WriteLine($"Contains(austen): {authors.Contains("austen")}, ignoring case: {authors.Contains("austen", StringComparer.OrdinalIgnoreCase)}");
// Records compare by value, so a new but equal book is found
Console.WriteLine($"Contains(new Dune): {books.Contains(new Book("Dune", "Herbert", 1965, 412))}");

// A collection's own Contains, with the collection's own comparer, is used when no comparer is passed
var shelf = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Dune", "Emma" };
Console.WriteLine($"set: Contains(DUNE) {shelf.Contains("DUNE")}");
Console.WriteLine($"as a sequence: {((IEnumerable<string>)shelf).Contains("DUNE")}");
Console.WriteLine($"with a comparer of null: {shelf.Contains("DUNE", null)}");
Console.WriteLine($"after a Where: {shelf.Where(t => true).Contains("DUNE")}");

record Book(string Title, string Author, int Year, int Pages);
