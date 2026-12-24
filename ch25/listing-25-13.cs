// Listing 25.13: a base class constraint
Book[] books =
[
    new("Dune", 1965, "Herbert"),
    new("The Dispossessed", 1974, "Le Guin"),
    new("Emma", 1815, "Austen"),
];
Magazine[] magazines = [new("Locus", 2026, 788), new("Analog", 2027, 1)];

Book newestBook = Shelves.Newest(books);               // T = Book: the result is a Book
Console.WriteLine($"newest book: {newestBook.Title} by {newestBook.Author}");
Console.WriteLine($"newest magazine: issue {Shelves.Newest(magazines).Issue}");

Publication plain = Shelves.NewestPublication(books);  // the result is only a Publication
Console.WriteLine($"as a publication: {plain.Title}, author: {((Book)plain).Author}");

Shelves.PrintAll(books);
Shelves.PrintAll(magazines);

static class Shelves
{
    public static T Newest<T>(T[] items) where T : Publication
    {
        T newest = items[0];
        foreach (T item in items)
        {
            if (item.Year > newest.Year)               // Year is a member of Publication
            {
                newest = item;
            }
        }
        return newest;
    }

    public static Publication NewestPublication(Publication[] items) => Newest(items);

    public static void PrintAll<T>(T[] items) where T : Publication
    {
        foreach (T item in items)
        {
            Console.WriteLine($"  {typeof(T).Name}: {item.Describe()}");   // a virtual call
        }
    }
}

abstract class Publication(string title, int year)
{
    public string Title { get; } = title;
    public int Year { get; } = year;
    public abstract string Describe();
}

class Book(string title, int year, string author) : Publication(title, year)
{
    public string Author { get; } = author;
    public override string Describe() => $"{Title} ({Year}), {Author}";
}

class Magazine(string title, int year, int issue) : Publication(title, year)
{
    public int Issue { get; } = issue;
    public override string Describe() => $"{Title} no. {Issue} ({Year})";
}
