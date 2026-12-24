// Listing 23.24: extension indexers
int permissions = 0b_1011;                       // bits 0, 1 and 3 are set
for (int bit = 3; bit >= 0; bit--)
{
    Console.Write(permissions[bit] ? '1' : '0');  // an indexer on int
}
Console.WriteLine($" = {permissions}");

Shelf shelf = new Shelf("Dune", "Emma", "Walden");
Console.WriteLine($"shelf[1]: {shelf[1]}");                 // by position
Console.WriteLine($"shelf[\"Walden\"]: {shelf["Walden"]}"); // by title: the position
shelf[1] = "Persuasion";                                    // the set accessor
Console.WriteLine($"after shelf[1] = ...: {shelf.Describe()}");

// A class from a library that we cannot change: no indexer of its own
sealed class Shelf(params string[] titles)
{
    private readonly string[] titles = titles;
    public int Size => titles.Length;
    public string GetTitle(int position) => titles[position];
    public void SetTitle(int position, string title) => titles[position] = title;
    public string Describe() => string.Join(", ", titles);
}

static class IndexerExtensions
{
    // An indexer needs a named receiver: it is always an instance member
    extension(int value)
    {
        public bool this[int bit] => (value & (1 << bit)) != 0;
    }

    extension(Shelf shelf)
    {
        public string this[int position]
        {
            get => shelf.GetTitle(position);
            set => shelf.SetTitle(position, value);
        }

        public int this[string title]
        {
            get
            {
                for (int i = 0; i < shelf.Size; i++)
                {
                    if (shelf.GetTitle(i) == title) return i;
                }
                return -1;
            }
        }
    }
}
