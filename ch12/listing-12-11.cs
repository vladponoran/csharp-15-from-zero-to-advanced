// Listing 12.11: throwing exceptions: statements, expressions and guard helpers
Console.WriteLine($"Percent(30, 120) = {Percent(30, 120)}");
string[] cases = ["total 0", "part -5", "part > total", "name empty"];
foreach (string c in cases)
{
    try
    {
        switch (c)
        {
            case "total 0": Percent(1, 0); break;
            case "part -5": Percent(-5, 10); break;
            case "part > total": Percent(20, 10); break;
            default: Greet(""); break;
        }
    }
    catch (ArgumentException e)                     // also catches ArgumentOutOfRangeException
    {
        Console.WriteLine($"{c,-13} {e.GetType().Name}: {e.Message.Replace(Environment.NewLine, " ")}");
        Console.WriteLine($"{"",-13} ParamName = {e.ParamName}");
    }
}

static double Percent(int part, int total)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(total);
    ArgumentOutOfRangeException.ThrowIfNegative(part);
    if (part > total)
    {
        throw new ArgumentOutOfRangeException(nameof(part), part, "The part cannot exceed the total.");
    }
    return 100.0 * part / total;
}

static string Greet(string name)
{
    string checkedName = name.Length > 0 ? name : throw new ArgumentException("A name is required.", nameof(name));
    return $"Hello, {checkedName}!";
}
