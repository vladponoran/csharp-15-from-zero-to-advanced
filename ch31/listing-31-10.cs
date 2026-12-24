// Listing 31.10: Where and Select in detail: the index overloads, the change of type, and the eager checks
string[] words = ["delegate", "event", "lambda", "query", "iterator", "record"];

// Where keeps or drops each item; the second overload also receives the item's position
Console.WriteLine($"short:          {string.Join(" ", words.Where(w => w.Length <= 6))}");
Console.WriteLine($"at even index:  {string.Join(" ", words.Where((w, i) => i % 2 == 0))}");
Console.WriteLine($"grows:          {string.Join(" ", words.Where((w, i) => i > 0 && w.Length > words[i - 1].Length))}");

// Select makes exactly one result for each item, of any type
IEnumerable<int> lengths = words.Select(w => w.Length);
IEnumerable<(int Position, string Word)> numbered = words.Select((w, i) => (i + 1, w));
IEnumerable<(string, string)> halves = words.Select(w => (w[..(w.Length / 2)], w[(w.Length / 2)..]));
Console.WriteLine($"lengths:        {string.Join(" ", lengths)}");
Console.WriteLine($"numbered:       {string.Join(" ", numbered)}");
Console.WriteLine($"halves:         {string.Join(" ", halves.Select(h => $"{h.Item1}/{h.Item2}"))}");

// Method groups and composed conditions are as good as lambdas
Func<string, bool> hasE = w => w.Contains('e');
Func<string, bool> isLong = w => w.Length > 6;
Func<string, bool> both = w => hasE(w) && isLong(w);
Console.WriteLine($"e and long:     {string.Join(" ", words.Where(both))}");
Console.WriteLine($"upper:          {string.Join(" ", words.Select(Shout))}");

// The arguments are checked when the operator is called, not when the query runs
string[]? missing = null;
Func<string, bool>? noCondition = null;
try
{
    var never = words.Where(noCondition!);                        // nothing is enumerated here
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"Where(null):    {e.GetType().Name}, parameter '{e.ParamName}'");
}
try
{
    var never = missing!.Select(w => w.Length);
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"null.Select:    {e.GetType().Name}, parameter '{e.ParamName}'");
}

static string Shout(string word) => word.ToUpperInvariant() + "!";
