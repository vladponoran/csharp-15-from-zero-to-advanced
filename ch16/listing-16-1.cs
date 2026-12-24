// Listing 16.1: a base class and two derived classes
Book book = new Book("The Pragmatic Programmer", 1999, "Hunt and Thomas", 352);
Dvd dvd = new Dvd("Arrival", 2016, 116);

Console.WriteLine(book.Describe());                 // declared in Item, inherited by Book
Console.WriteLine(book.DescribeBook());             // declared in Book
Console.WriteLine(dvd.Describe());
Console.WriteLine(dvd.DescribeDvd());

Console.WriteLine($"book.Title: {book.Title}, book.Author: {book.Author}");
Console.WriteLine($"Age of the DVD in 2026: {dvd.AgeIn(2026)} years");

Item item = book;                                   // a Book is an Item
Console.WriteLine($"item.Describe(): {item.Describe()}");
Console.WriteLine($"same object: {object.ReferenceEquals(item, book)}, type: {item.GetType().Name}");

class Item
{
    public Item(string title, int year)
    {
        Title = title;
        Year = year;
    }

    public string Title { get; }
    public int Year { get; }

    public string Describe() => $"{Title} ({Year})";
    public int AgeIn(int currentYear) => currentYear - Year;
}

class Book : Item                                   // Book derives from Item
{
    public Book(string title, int year, string author, int pages) : base(title, year)
    {
        Author = author;
        Pages = pages;
    }

    public string Author { get; }
    public int Pages { get; }

    public string DescribeBook() => $"{Describe()}, by {Author}, {Pages} pages";
}

class Dvd : Item
{
    public Dvd(string title, int year, int minutes) : base(title, year)
    {
        Minutes = minutes;
    }

    public int Minutes { get; }

    public string DescribeDvd() => $"{Title} ({Year}), DVD, {Minutes} min";
}
