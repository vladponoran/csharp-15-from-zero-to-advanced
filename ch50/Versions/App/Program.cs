using Rates;

Console.WriteLine($"Rates {typeof(Limits).Assembly.GetName().Version}");
Console.WriteLine($"MaxGrams, a constant:         {Limits.MaxGrams}");
Console.WriteLine($"MaxPieces, static readonly:   {Limits.MaxPieces}");
Console.WriteLine($"Greet, with a default value:  {Limits.Greet()}");
try
{
    Console.WriteLine($"Label, with a new parameter:  {Weigh()}");
}
catch (MissingMethodException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static string Weigh() => Limits.Label(200);
