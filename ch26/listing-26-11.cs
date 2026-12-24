// Listing 26.11: comparers, initializers and with(...)
var exact = new Dictionary<string, int> { ["Dune"] = 1965 };
var ignoreCase = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) { ["Dune"] = 1965 };
Console.WriteLine($"exact has DUNE:        {exact.ContainsKey("DUNE")}");
Console.WriteLine($"ignoreCase has DUNE:   {ignoreCase.ContainsKey("DUNE")}");

ignoreCase["DUNE"] = 1966;                           // the same key: the value changes, the key does not
Console.WriteLine($"after setting DUNE:    {string.Join(", ", ignoreCase)}");
Console.WriteLine($"Comparer:              {ignoreCase.Comparer == StringComparer.OrdinalIgnoreCase}");

Dictionary<string, int> fromExpression = [with(StringComparer.OrdinalIgnoreCase)];   // C# 15
fromExpression["emma"] = 1815;
Console.WriteLine($"with(comparer), EMMA:  {fromExpression["EMMA"]}");

var withAdd = new Dictionary<string, int>           // collection initializer: calls Add(key, value)
{
    { "Dune", 1965 },
    { "Emma", 1815 },
};
var withIndexer = new Dictionary<string, int>       // index initializer: calls the indexer's set
{
    ["Dune"] = 1965,
    ["Dune"] = 1966,                                 // replaces silently
};
Console.WriteLine($"initializers:          {withAdd.Count} and {withIndexer.Count}, Dune {withIndexer["Dune"]}");

try
{
    var duplicate = new Dictionary<string, int> { { "Dune", 1965 }, { "Dune", 1966 } };
}
catch (ArgumentException e)
{
    Console.WriteLine($"duplicate with Add:    {e.Message}");
}

var copy = new Dictionary<string, int>(ignoreCase);  // copies the pairs, but NOT the comparer
Console.WriteLine($"copy has dune:         {copy.ContainsKey("dune")}");
var keptCopy = new Dictionary<string, int>(ignoreCase, ignoreCase.Comparer);
Console.WriteLine($"copy with Comparer:    {keptCopy.ContainsKey("dune")}");
