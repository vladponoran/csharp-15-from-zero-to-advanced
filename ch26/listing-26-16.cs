// Listing 26.16: a set of unique elements
var tags = new HashSet<string>();
Console.WriteLine($"Add fantasy:  {tags.Add("fantasy")}");
Console.WriteLine($"Add classic:  {tags.Add("classic")}");
Console.WriteLine($"Add fantasy:  {tags.Add("fantasy")}   <- already there, nothing changes");
Console.WriteLine($"Count {tags.Count}, Contains classic {tags.Contains("classic")}, Remove poetry {tags.Remove("poetry")}");

string[] borrowed = ["Ana", "Ion", "ana", "Maria", "Ion", "ANA"];
var readers = new HashSet<string>(borrowed);         // duplicates disappear
Console.WriteLine($"exact:        {readers.Count} readers: {string.Join(", ", readers)}");

HashSet<string> ignoreCase = [with(StringComparer.OrdinalIgnoreCase), .. borrowed];   // C# 15
Console.WriteLine($"ignore case:  {ignoreCase.Count} readers: {string.Join(", ", ignoreCase)}");

List<int> years = [1965, 1815, 1965, 1922, 1815, 1965];
var seen = new HashSet<int>();
var firstTimes = new List<int>();
foreach (int year in years)
{
    if (seen.Add(year))                              // true only the first time: keeps the order
    {
        firstTimes.Add(year);
    }
}
Console.WriteLine($"distinct, in order: {string.Join(", ", firstTimes)}");

if (ignoreCase.TryGetValue("ion", out string? stored))
{
    Console.WriteLine($"TryGetValue(\"ion\") returns the stored element: {stored}");
}
