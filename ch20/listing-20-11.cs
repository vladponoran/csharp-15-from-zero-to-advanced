// Listing 20.11: a positional record and what the compiler generates for it
Book dune = new Book("Dune", "Frank Herbert", 1965);
Console.WriteLine(dune);
Console.WriteLine($"{dune.Title} by {dune.Author}, {dune.Year}");

Book later = dune with { Year = 2005 };
Console.WriteLine(later);

var (title, author, year) = dune;                 // calls the generated Deconstruct
Console.WriteLine($"deconstructed: {title} / {author} / {year}");

(string t, _, int y) = later;                     // a discard skips a position
Console.WriteLine($"title and year: {t}, {y}");

Book named = new Book(Year: 1813, Title: "Pride and Prejudice", Author: "Jane Austen");
Console.WriteLine($"{named.Title}: {named.Age(2026)} years old");

Point origin = new Point(0, 0);
Console.WriteLine($"{origin}, equal to new Point(0, 0): {origin == new Point(0, 0)}");

record Book(string Title, string Author, int Year)
{
    public int Age(int now) => now - Year;
}

record Point(int X, int Y);
