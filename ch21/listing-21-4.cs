// Listing 21.4: comparisons that the compiler warns about
string title = "Dune";
object boxed = new string(['D', 'u', 'n', 'e']);
Console.WriteLine(title == boxed);         // reference comparison
Console.WriteLine(boxed == title);         // the same, with the operands swapped

int count = 3;
Console.WriteLine(count == count);         // always true

Tag tag = new Tag("new");
Console.WriteLine(tag.Equals(new Tag("new")));

class Tag(string name)
{
    public string Name { get; } = name;

    public override bool Equals(object? obj) => obj is Tag other && Name == other.Name;
    // no GetHashCode
}
