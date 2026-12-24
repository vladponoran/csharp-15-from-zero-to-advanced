// Listing 16.10: primary constructors in a hierarchy, and a parameter stored twice
Book book = new Book("Dune", 1965, "Frank Herbert");
Console.WriteLine(book.Describe());

Dvd dvd = new Dvd("Arrival");
Console.WriteLine(dvd.Describe());

Ebook ebook = new Ebook("draft title", 2026, "Ana");
ebook.Rename("Final Title");
Console.WriteLine($"Item.Title: {ebook.Title}, Ebook.Label(): {ebook.Label()}");

class Item(string title, int year)
{
    public string Title { get; private set; } = title;
    public int Year { get; } = year;

    public void Rename(string newTitle) => Title = newTitle;
    public string Describe() => $"{Title} ({Year})";
}

class Book(string title, int year, string author) : Item(title, year)  // arguments go to Item's primary constructor
{
    public string Author { get; } = author;
}

class Dvd : Item                                    // no primary constructor here: base(...) on the constructor
{
    public Dvd(string title) : base(title, 0) { }
}

class Ebook(string title, int year, string author) : Book(title, year, author)
{
    public string Label() => $"{title} [e-book]";   // CS9107 (warning): title is captured here as well
}
