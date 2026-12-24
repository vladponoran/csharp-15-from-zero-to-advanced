// Listing 29.10: lambda expressions: the forms, and the anonymous methods that came before them
int[] years = [1965, 1815, 1974, 1817];

Func<int, bool> modern = year => year > 1900;              // one parameter, an expression body
Func<int, int, int> later = (a, b) => a > b ? a : b;       // two parameters need parentheses
Func<string> now = () => "2027";                           // no parameters: empty parentheses
Func<int, string> century = (int year) => $"{year / 100 + 1}th century";   // explicit type
Action<string> shout = text =>                             // a statement body, in braces
{
    string loud = text.ToUpperInvariant();
    Console.WriteLine($"{loud}!");
};
Func<int, int, int> first = (a, _) => a;                   // a parameter we do not need
Func<int, int, int> neither = (_, _) => 0;                 // two discards

Console.WriteLine($"modern(1965): {modern(1965)}, later: {later(1815, 1817)}, now: {now()}");
Console.WriteLine($"century(1817): {century(1817)}, first: {first(1, 2)}, neither: {neither(1, 2)}");
shout("quiet please");

// The same filter as a lambda, an anonymous method, and an anonymous method without parameters.
Console.WriteLine(string.Join(", ", Keep(years, y => y < 1900)));
Console.WriteLine(string.Join(", ", Keep(years, delegate (int y) { return y < 1900; })));
Console.WriteLine(string.Join(", ", Keep(years, delegate { return true; })));   // ignores the int

static int[] Keep(int[] source, Func<int, bool> condition)
{
    List<int> kept = [];
    foreach (int item in source)
    {
        if (condition(item))
        {
            kept.Add(item);
        }
    }
    return [.. kept];
}
