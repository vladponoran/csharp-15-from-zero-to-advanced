// Listing 21.6: the complete equality pattern for a sealed class
Book a = new Book("978-0-441-17271-9", "Dune", 1965);
Book b = new Book("978-0-441-17271-9", "Dune", 1965);
Book other = new Book("978-0-14-143951-8", "Emma", 1815);
Book? none = null;

Console.WriteLine($"a.Equals(b):          {a.Equals(b)}");
Console.WriteLine($"a.Equals((object)b):  {a.Equals((object)b)}");
Console.WriteLine($"a.Equals(other):      {a.Equals(other)}");
Console.WriteLine($"a.Equals(none):       {a.Equals(none)}");
Console.WriteLine($"a.Equals(\"Dune\"):     {a.Equals("Dune")}");
Console.WriteLine($"same hash code:       {a.GetHashCode() == b.GetHashCode()}");
Console.WriteLine($"object.Equals(none, null): {object.Equals(none, null)}");
Console.WriteLine($"EqualityComparer:     {EqualityComparer<Book>.Default.Equals(a, b)}");
Console.WriteLine($"a == b:               {a == b}   (no operator yet: references)");
Console.WriteLine($"Equals(object) calls: {Book.ObjectCalls}, Equals(Book) calls: {Book.TypedCalls}");

sealed class Book(string isbn, string title, int year) : IEquatable<Book>
{
    public static int ObjectCalls;
    public static int TypedCalls;

    public string Isbn { get; } = isbn;
    public string Title { get; } = title;
    public int Year { get; } = year;

    public bool Equals(Book? other)
    {
        TypedCalls++;
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Isbn == other.Isbn && Title == other.Title && Year == other.Year;
    }

    public override bool Equals(object? obj)
    {
        ObjectCalls++;
        return Equals(obj as Book);
    }

    public override int GetHashCode() => HashCode.Combine(Isbn, Title, Year);
}
