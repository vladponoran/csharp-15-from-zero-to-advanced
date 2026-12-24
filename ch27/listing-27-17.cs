// Listing 27.17: ask for the smallest interface that the method needs
using System.Collections.Immutable;

int[] array = [1965, 1815, 1854];
List<int> list = [1817, 1922];
HashSet<int> set = [1965, 1974];
ImmutableArray<int> immutable = [2001];

Console.WriteLine($"Total:   {Total(array)}, {Total(list)}, {Total(set)}, {Total(immutable)}, {Total([1, 2, 3])}");
Console.WriteLine($"Average: {Average(array)}, {Average(set)}, {Average([])}");
Console.WriteLine($"Middle:  {Middle(array)}, {Middle(list)}, {Middle(immutable)}");
Console.WriteLine($"Lists:   {OnlyLists(list)}");
// Console.WriteLine(Middle(set));                    // error CS1503: a HashSet<int> has no index
// Console.WriteLine(OnlyLists(array));               // error CS1503: an array is not a List<int>

static long Total(IEnumerable<int> years)             // needs only foreach
{
    long total = 0;
    foreach (int year in years)
    {
        total += year;
    }
    return total;
}

static string Average(IReadOnlyCollection<int> years)  // needs foreach and Count
{
    return years.Count == 0 ? "none" : (Total(years) / years.Count).ToString();
}

static int Middle(IReadOnlyList<int> years)            // needs Count and an indexer
{
    return years[years.Count / 2];
}

static int OnlyLists(List<int> years) => years.Count;  // accepts lists, and nothing else
