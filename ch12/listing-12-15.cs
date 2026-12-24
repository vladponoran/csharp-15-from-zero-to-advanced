// Listing 12.15: AggregateException: reporting several errors at once
string[] records = ["Ana:34", "Bogdan:x", "Carmen", "Dan:41", "Elena:-2"];
try
{
    int[] ages = ReadAges(records);
    Console.WriteLine($"ages: {string.Join(", ", ages)}");
}
catch (AggregateException e)
{
    Console.WriteLine($"Message: {e.Message}");
    Console.WriteLine($"InnerExceptions.Count: {e.InnerExceptions.Count}");
    foreach (Exception inner in e.InnerExceptions)
    {
        Console.WriteLine($"  {inner.Message}");
        Console.WriteLine($"    caused by {inner.InnerException?.GetType().Name}");
    }
    Console.WriteLine($"InnerException is the first one: {e.InnerException == e.InnerExceptions[0]}");
}

static int[] ReadAges(string[] lines)
{
    int[] ages = new int[lines.Length];
    Exception[] errors = new Exception[lines.Length];
    int errorCount = 0;
    for (int i = 0; i < lines.Length; i++)
    {
        try
        {
            string[] parts = lines[i].Split(':');
            int age = int.Parse(parts[1]);
            ArgumentOutOfRangeException.ThrowIfNegative(age);
            ages[i] = age;
        }
        catch (Exception e)                         // one record is one unit of work: note it, go on
        {
            errors[errorCount] = new InvalidDataException($"Record {i + 1} (\"{lines[i]}\") is invalid.", e);
            errorCount++;
        }
    }
    if (errorCount > 0)
    {
        throw new AggregateException($"{errorCount} of {lines.Length} records are invalid.", errors[..errorCount]);
    }
    return ages;
}
