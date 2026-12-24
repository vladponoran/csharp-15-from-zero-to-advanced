using Library;

var books = new KeyedStore<string, Book>(new BookByIsbn());
Book[] arrivals =
[
    new("978-0441013593", "Dune", "Herbert", 1965),
    new("978-0441478125", "The Left Hand of Darkness", "Le Guin", 1969),
    new("978-0141439587", "Emma", "Austen", 1815),
    new("978-0441013593", "Dune (second copy)", "Herbert", 1965),
    new("978-0061054884", "The Dispossessed", "Le Guin", 1974),
    new("978-0141439518", "Pride and Prejudice", "Austen", 1813),
];
foreach (Book book in arrivals)
{
    Console.WriteLine($"add {book.Title,-26} -> {Describe(books.Add(book))}");
}

Console.WriteLine($"find Emma:    {Describe(books.Find("978-0141439587"))}");
Console.WriteLine($"find missing: {Describe(books.Find("000"))}");

Book[] sorted = Paging.SortedCopy(books.ToArray(), new ByAuthorThenYear());
for (int number = 1; ; number++)
{
    Page<Book> page = Paging.PageOf(sorted, number, 2);
    Console.Write($"page {page.Number}/{page.TotalPages}:");
    foreach (Book book in page.Items)
    {
        Console.Write($" {book.Author} {book.Year};");
    }
    Console.WriteLine();
    if (page.IsLast)
    {
        break;
    }
}

var members = new KeyedStore<int, Member>(new MemberById());
members.Add(new Member(7, "Ada"));
members.Add(new Member(9, "Grace"));
Console.WriteLine($"member 9:     {Describe(members.Find(9))}");
Console.WriteLine($"removed 7:    {members.Remove(7)}, {members.Count} member(s) left");

static string Describe<T>(Result<T> result) => result switch
{
    null => "nothing",
    T value => $"ok, {value}",
    Problem problem => $"refused, {problem.Message}",
};
