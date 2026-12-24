// Listing 12.14: inner exceptions: wrapping a low-level error in a meaningful one
string[] settings = ["port=8080", "timeout=30s", "retries=3"];
try
{
    int[] values = LoadNumbers(settings);
    Console.WriteLine(string.Join(", ", values));
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"Message:        {e.Message}");
    Console.WriteLine($"Inner:          {e.InnerException?.GetType().Name}: {e.InnerException?.Message}");
    Console.WriteLine($"Base exception: {e.GetBaseException().GetType().Name}");

    int depth = 0;
    for (Exception? current = e; current is not null; current = current.InnerException)
    {
        Console.WriteLine($"{new string(' ', depth * 2)}level {depth}: {current.GetType().Name}");
        depth++;
    }

    Console.WriteLine("--- ToString() shows the whole chain:");
    Console.WriteLine(e.ToString());
}

static int[] LoadNumbers(string[] lines)
{
    int[] result = new int[lines.Length];
    for (int i = 0; i < lines.Length; i++)
    {
        try
        {
            string text = lines[i].Substring(lines[i].IndexOf('=') + 1);
            result[i] = int.Parse(text);
        }
        catch (FormatException e)
        {
            // Keep the original exception as InnerException, add what the caller needs to know
            throw new InvalidOperationException($"Setting {i + 1} (\"{lines[i]}\") is not a whole number.", e);
        }
    }
    return result;
}
