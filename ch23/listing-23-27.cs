// Listing 23.27: extension indexers wherever an indexer can appear
Shelf? nothing = null;
Console.WriteLine($"nothing?[0]: {nothing?[0] ?? "(no shelf)"}");       // null-conditional access

Shelf shelf = new Shelf(3) { [0] = "Dune", [1] = "Emma" };           // object initializer
Console.WriteLine($"initialized: {shelf.Describe()}");

shelf[0] += " (1965)";                                                // compound assignment
shelf[2] ??= "Walden";                                                // ??= on an empty slot
Console.WriteLine($"after += and ??=: {shelf.Describe()}");

sealed class Shelf(int size)
{
    private readonly string?[] titles = new string?[size];
    public string? GetTitle(int position) => titles[position];
    public void SetTitle(int position, string? title) => titles[position] = title;
    public string Describe() => string.Join(", ", titles);
}

static class ShelfExtensions
{
    extension(Shelf shelf)
    {
        public string? this[int position]
        {
            get => shelf.GetTitle(position);
            set => shelf.SetTitle(position, value);
        }
    }
}
