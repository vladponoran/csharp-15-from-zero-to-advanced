// Listing 23.26: ^ and .. through extension members
Shelf shelf = new Shelf("Dune", "Emma", "Walden", "Ulysses", "Beloved");

Console.WriteLine($"shelf[^1]:   {shelf[^1]}");               // Count and this[int]
Console.WriteLine($"shelf[^2]:   {shelf[^2]}");
Shelf middle = shelf[1..4];                                    // Count and Slice
Console.WriteLine($"shelf[1..4]: {middle.Describe()}");
Console.WriteLine($"shelf[..2]:  {shelf[..2].Describe()}");

sealed class Shelf(params string[] titles)
{
    private readonly string[] titles = titles;
    public int Size => titles.Length;
    public string GetTitle(int position) => titles[position];
    public string[] CopyTitles(int start, int length) => titles[start..(start + length)];
    public string Describe() => string.Join(", ", titles);
}

static class ShelfExtensions
{
    extension(Shelf shelf)
    {
        // The three members that the compiler looks for
        public int Count => shelf.Size;
        public string this[int position] => shelf.GetTitle(position);
        public Shelf Slice(int start, int length) => new Shelf(shelf.CopyTitles(start, length));
    }
}
