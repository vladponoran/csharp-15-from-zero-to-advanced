// Listing 26.9: the operations of a dictionary
var stock = new Dictionary<string, int>();
stock.Add("Dune", 3);                                // Add: a new key
stock["Emma"] = 2;                                   // the indexer: adds, or replaces
stock["Dune"] = 4;                                   // replaces the value of an existing key
Console.WriteLine($"Count {stock.Count}, Dune {stock["Dune"]}, Emma {stock["Emma"]}");

if (stock.TryGetValue("Walden", out int copies))     // the Try pattern: no exception
{
    Console.WriteLine($"Walden: {copies}");
}
else
{
    Console.WriteLine($"Walden: not in stock (copies = {copies})");
}

Console.WriteLine($"ContainsKey Emma:    {stock.ContainsKey("Emma")}");
Console.WriteLine($"ContainsValue 4:     {stock.ContainsValue(4)}");
Console.WriteLine($"GetValueOrDefault:   {stock.GetValueOrDefault("Walden")}, {stock.GetValueOrDefault("Walden", -1)}");
Console.WriteLine($"TryAdd Dune:         {stock.TryAdd("Dune", 10)}, Dune is still {stock["Dune"]}");
Console.WriteLine($"Remove Emma:         {stock.Remove("Emma", out int removed)}, it had {removed}");
Console.WriteLine($"Remove Emma again:   {stock.Remove("Emma")}");

try
{
    stock.Add("Dune", 1);
}
catch (ArgumentException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

try
{
    Console.WriteLine(stock["Walden"]);
}
catch (KeyNotFoundException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

var shelves = new Dictionary<string?, int>();        // warning CS8714: string? as a key
try
{
    shelves[null] = 1;
}
catch (ArgumentNullException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
