// Listing 21.7: IEquatable<T> in a hierarchy
Item paper = new Item("Dune");
Ebook small = new Ebook("Dune", 2.5);
Ebook large = new Ebook("Dune", 9.0);

Console.WriteLine("Equals(Item) is not virtual:");
Console.WriteLine($"  small.Equals(large):           {small.Equals(large)}");
Console.WriteLine($"  small.Equals((Item)large):     {small.Equals((Item)large)}");
Console.WriteLine($"  paper.Equals(small):           {paper.Equals(small)}");
Console.WriteLine($"  EqualityComparer<Item>:        {EqualityComparer<Item>.Default.Equals(small, large)}");

FixedItem fixedPaper = new FixedItem("Dune");
FixedEbook fixedSmall = new FixedEbook("Dune", 2.5);
FixedEbook fixedLarge = new FixedEbook("Dune", 9.0);
Console.WriteLine("Equals(FixedItem) is virtual and checks the type:");
Console.WriteLine($"  small.Equals((FixedItem)large): {fixedSmall.Equals((FixedItem)fixedLarge)}");
Console.WriteLine($"  paper.Equals(small):            {fixedPaper.Equals(fixedSmall)}, small.Equals(paper): {fixedSmall.Equals(fixedPaper)}");
Console.WriteLine($"  EqualityComparer<FixedItem>:    {EqualityComparer<FixedItem>.Default.Equals(fixedSmall, fixedLarge)}");
Console.WriteLine($"  equal ebooks: {fixedSmall.Equals(new FixedEbook("Dune", 2.5))}");

class Item(string title) : IEquatable<Item>
{
    public string Title { get; } = title;
    public bool Equals(Item? other) => other is not null && Title == other.Title;
    public override bool Equals(object? obj) => Equals(obj as Item);
    public override int GetHashCode() => Title.GetHashCode();
}

class Ebook(string title, double sizeMb) : Item(title), IEquatable<Ebook>
{
    public double SizeMb { get; } = sizeMb;
    public bool Equals(Ebook? other) => base.Equals(other) && SizeMb == other!.SizeMb;
    public override bool Equals(object? obj) => Equals(obj as Ebook);
    public override int GetHashCode() => HashCode.Combine(Title, SizeMb);
}

class FixedItem(string title) : IEquatable<FixedItem>
{
    public string Title { get; } = title;

    public virtual bool Equals(FixedItem? other) =>
        other is not null && GetType() == other.GetType() && Title == other.Title;
    public override bool Equals(object? obj) => Equals(obj as FixedItem);
    public override int GetHashCode() => Title.GetHashCode();
}

class FixedEbook(string title, double sizeMb) : FixedItem(title)
{
    public double SizeMb { get; } = sizeMb;

    public override bool Equals(FixedItem? other) =>
        base.Equals(other) && SizeMb == ((FixedEbook)other!).SizeMb;
    public override int GetHashCode() => HashCode.Combine(Title, SizeMb);
}
