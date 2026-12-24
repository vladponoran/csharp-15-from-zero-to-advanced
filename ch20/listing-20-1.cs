// Listing 20.1: the same data as a class and as a record
BookClass c1 = new BookClass { Title = "Dune", Author = "Frank Herbert", Year = 1965 };
BookClass c2 = new BookClass { Title = "Dune", Author = "Frank Herbert", Year = 1965 };
Console.WriteLine("class:");
Console.WriteLine($"  c1 == c2:           {c1 == c2}");
Console.WriteLine($"  c1.Equals(c2):      {c1.Equals(c2)}");
Console.WriteLine($"  same hash code:     {c1.GetHashCode() == c2.GetHashCode()}");
Console.WriteLine($"  c1.ToString():      {c1}");

BookRecord r1 = new BookRecord { Title = "Dune", Author = "Frank Herbert", Year = 1965 };
BookRecord r2 = new BookRecord { Title = "Dune", Author = "Frank Herbert", Year = 1965 };
BookRecord r3 = new BookRecord { Title = "Dune", Author = "Frank Herbert", Year = 1984 };
Console.WriteLine("record:");
Console.WriteLine($"  r1 == r2:           {r1 == r2}");
Console.WriteLine($"  r1.Equals(r2):      {r1.Equals(r2)}");
Console.WriteLine($"  same hash code:     {r1.GetHashCode() == r2.GetHashCode()}");
Console.WriteLine($"  same object:        {ReferenceEquals(r1, r2)}");
Console.WriteLine($"  r1 != r3:           {r1 != r3}");
Console.WriteLine($"  r1.ToString():      {r1}");
Console.WriteLine($"  r1 == null:         {r1 == null}");

class BookClass
{
    public string Title { get; init; } = "";
    public string Author { get; init; } = "";
    public int Year { get; init; }
}

record BookRecord
{
    public string Title { get; init; } = "";
    public string Author { get; init; } = "";
    public int Year { get; init; }
}
