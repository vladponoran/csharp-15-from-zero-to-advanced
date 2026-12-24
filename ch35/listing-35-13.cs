// Listing 35.13: the same decisions as an if chain, as a switch, and as virtual methods
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Media[] shelf = [new Book("Dune", 412), new Magazine("Nature", 7215), new Dvd("Alien", 117)];
Article[] catalog = [new Printed("Dune", 412), new Periodical("Nature", 7215), new Film("Alien", 117)];
for (int i = 0; i < shelf.Length; i++)
{
    Console.WriteLine($"{shelf[i].Title,-7} if: {FeeWithIf(shelf[i], 10),5:0.00}  switch: {Fee(shelf[i], 10),5:0.00}  " +
                      $"virtual: {catalog[i].Fee(10),5:0.00}  label: {Label(shelf[i])}");
}

// 1. An if chain: no help from the compiler, and a final return for "anything else"
static decimal FeeWithIf(Media item, int daysLate)
{
    if (item is Book)
    {
        return 0.25m * daysLate;
    }
    if (item is Magazine)
    {
        return 0.10m * daysLate;
    }
    if (item is Dvd dvd)
    {
        return dvd.Minutes > 120 ? 1.50m * daysLate : 1.00m * daysLate;
    }
    return 0;                                   // reached by any case added later
}

// 2. A switch over a closed hierarchy: one function per operation, checked by the compiler
static decimal Fee(Media item, int daysLate) => item switch
{
    Book => 0.25m * daysLate,
    Magazine => 0.10m * daysLate,
    Dvd { Minutes: > 120 } => 1.50m * daysLate,
    Dvd => 1.00m * daysLate,
};

// A second operation is one more function; the records do not change
static string Label(Media item) => item switch
{
    Book(var title, var pages) => $"BK {title.ToUpperInvariant()} {pages}p",
    Magazine(var title, var issue) => $"MG {title.ToUpperInvariant()} #{issue}",
    Dvd(var title, var minutes) => $"DV {title.ToUpperInvariant()} {minutes}min",
};

closed record Media(string Title);
sealed record Book(string Title, int Pages) : Media(Title);
sealed record Magazine(string Title, int Issue) : Media(Title);
sealed record Dvd(string Title, int Minutes) : Media(Title);

// 3. Virtual methods: one class per case, each carries its own version of every operation
abstract record Article(string Title)
{
    public abstract decimal Fee(int daysLate);
}
record Printed(string Title, int Pages) : Article(Title)
{
    public override decimal Fee(int daysLate) => 0.25m * daysLate;
}
record Periodical(string Title, int Issue) : Article(Title)
{
    public override decimal Fee(int daysLate) => 0.10m * daysLate;
}
record Film(string Title, int Minutes) : Article(Title)
{
    public override decimal Fee(int daysLate) => (Minutes > 120 ? 1.50m : 1.00m) * daysLate;
}
