// Listing 20.4: replacing the generated equality of a record
Isbn a = new Isbn { Text = "978-0-441-17271-9" };
Isbn b = new Isbn { Text = "9780441172719" };
Isbn c = new Isbn { Text = "978-0-441-01359-3" };
Console.WriteLine($"{a.Text} == {b.Text}: {a == b}");
Console.WriteLine($"{a.Text} != {c.Text}: {a != c}");
Console.WriteLine(a);
Console.WriteLine($"Equals(object): {a.Equals((object)b)}");
Console.WriteLine($"same hash code: {a.GetHashCode() == b.GetHashCode()}");

TaggedIsbn tagged = new TaggedIsbn { Text = "9780441172719", Tag = "new" };
Console.WriteLine($"Isbn == TaggedIsbn: {a == tagged}, {tagged == a}");

Title t1 = new Title { Text = "Dune", Year = 1965 };
Title t2 = new Title { Text = "DUNE", Year = 1965 };
Console.WriteLine($"titles equal, case ignored: {t1 == t2}");

record Isbn
{
    public string Text { get; init; } = "";
    public string Digits => Text.Replace("-", "");

    public virtual bool Equals(Isbn? other)
    {
        return other is not null
            && EqualityContract == other.EqualityContract
            && Digits == other.Digits;
    }

    public override int GetHashCode() => Digits.GetHashCode();
}

record TaggedIsbn : Isbn
{
    public string Tag { get; init; } = "";
}

sealed record Title
{
    public string Text { get; init; } = "";
    public int Year { get; init; }

    public bool Equals(Title? other)
    {
        return other is not null
            && string.Equals(Text, other.Text, StringComparison.OrdinalIgnoreCase)
            && Year == other.Year;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Text.ToUpperInvariant(), Year);
    }
}
