// Listing 1.2: a small taste of the language
List<Book> books =
[
    new("The Pragmatic Programmer", 1999, 352),
    new("Clean Code", 2008, 464),
    new("Refactoring", 2018, 448),
];

int totalPages = books.Sum(b => b.Pages);
Console.WriteLine($"Books: {books.Count}, total pages: {totalPages}");

foreach (Book book in books.Where(b => b.Year >= 2000).OrderBy(b => b.Title))
{
    Console.WriteLine($"- {book.Title} ({book.Year})");
}

record Book(string Title, int Year, int Pages);
