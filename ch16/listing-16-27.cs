// Listing 16.27: Equals and GetHashCode that compare contents
Book a = new Book("978-0441172719", "Dune");
Book b = new Book("978-0441172719", "Dune (paperback)");    // same ISBN, another object
Book c = new Book("978-0141439587", "Emma");
Book? none = null;

Console.WriteLine($"a.Equals(b): {a.Equals(b)}, a.Equals(c): {a.Equals(c)}, a.Equals(a): {a.Equals(a)}");
Console.WriteLine($"b.Equals(a): {b.Equals(a)}, a.Equals(null): {a.Equals(none)}, a.Equals(\"Dune\"): {a.Equals("Dune")}");
Console.WriteLine($"hash codes: a/b equal {a.GetHashCode() == b.GetHashCode()}, a/c equal {a.GetHashCode() == c.GetHashCode()}");
Console.WriteLine($"a == b: {a == b}, object.Equals(a, b): {object.Equals(a, b)}, ReferenceEquals: {object.ReferenceEquals(a, b)}");

Book[] shelf = [c, b];
Console.WriteLine($"Array.IndexOf(shelf, a): {Array.IndexOf(shelf, a)}");  // finds b, which equals a

Edition first = new Edition("978-0441172719", 1);
Edition second = new Edition("978-0441172719", 1);
Console.WriteLine($"Edition equal: {first.Equals(second)}, hashes equal: {first.GetHashCode() == second.GetHashCode()}");

class Book
{
    public Book(string isbn, string title)
    {
        Isbn = isbn;
        Title = title;
    }

    public string Isbn { get; }
    public string Title { get; }

    public override bool Equals(object? obj)
    {
        if (obj is not Book other)                  // null or another type: not equal
        {
            return false;
        }
        return Isbn == other.Isbn;                  // the ISBN identifies a book
    }

    public override int GetHashCode() => Isbn.GetHashCode();
}

class Edition
{
    public Edition(string isbn, int number)
    {
        Isbn = isbn;
        Number = number;
    }

    public string Isbn { get; }
    public int Number { get; }

    public override bool Equals(object? obj) =>
        obj is Edition other && Isbn == other.Isbn && Number == other.Number;

    public override int GetHashCode() => HashCode.Combine(Isbn, Number);   // several fields
}
