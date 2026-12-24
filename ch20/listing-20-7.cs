// Listing 20.7: with expressions create modified copies
Book original = new Book { Title = "Dune", Author = "Frank Herbert", Year = 1965, Tags = ["sf", "classic"] };
Book reprint = original with { Year = 1984 };
Book renamed = original with { Title = "Dune Messiah", Year = 1969 };
Book clone = original with { };

Console.WriteLine(original);
Console.WriteLine(reprint);
Console.WriteLine(renamed);
Console.WriteLine($"clone == original: {clone == original}, same object: {ReferenceEquals(clone, original)}");

clone.Tags[0] = "science fiction";               // the copy is shallow
Console.WriteLine($"original.Tags[0]:  {original.Tags[0]}");
Console.WriteLine($"still equal:       {clone == original}");

Book asBase = new AudioBook { Title = "Emma", Author = "Jane Austen", Year = 1815, Tags = [], Hours = 12 };
Book changed = asBase with { Year = 2003 };       // the static type is Book
Console.WriteLine(changed);
Console.WriteLine($"runtime type: {changed.GetType().Name}");

Member ana = new Member { Name = "Ana", Since = 2020 };      // Name is required
Member renewed = ana with { Since = 2026 };                 // the copy already has a Name
Console.WriteLine($"{ana} -> {renewed}");

record Book
{
    public string Title { get; init; } = "";
    public string Author { get; init; } = "";
    public int Year { get; init; }
    public string[] Tags { get; init; } = [];
}

record AudioBook : Book
{
    public int Hours { get; init; }
}

record Member
{
    public required string Name { get; init; }
    public int Since { get; init; }
}
