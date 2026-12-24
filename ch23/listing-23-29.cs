// Listing 23.29: extension indexers with params and optional parameters
Shelf shelf = new Shelf("Dune", "Emma", "Walden", "Ulysses");

Console.WriteLine(shelf[0, 2, 3]);               // params: any number of positions
Console.WriteLine(shelf[1]);                     // the int indexer, not the params form
Console.WriteLine(shelf["emma"]);                // optional parameter left out
Console.WriteLine(shelf["emma", ignoreCase: false]);   // given by name

sealed class Shelf(params string[] titles)
{
    private readonly string[] titles = titles;
    public int Size => titles.Length;
    public string GetTitle(int position) => titles[position];
}

static class ShelfExtensions
{
    extension(Shelf shelf)
    {
        public string this[int position] => $"one title: {shelf.GetTitle(position)}";

        public string this[params int[] positions]
        {
            get
            {
                string[] chosen = new string[positions.Length];
                for (int i = 0; i < positions.Length; i++) chosen[i] = shelf.GetTitle(positions[i]);
                return $"{positions.Length} titles: {string.Join(", ", chosen)}";
            }
        }

        public string this[string title, bool ignoreCase = true]
        {
            get
            {
                StringComparison comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
                for (int i = 0; i < shelf.Size; i++)
                {
                    if (string.Equals(shelf.GetTitle(i), title, comparison)) return $"'{title}' at {i}";
                }
                return $"'{title}' not found";
            }
        }
    }
}
