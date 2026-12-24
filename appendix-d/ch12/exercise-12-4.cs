// Exercise 12.4 (solution): wrapping errors with inner exceptions
string[] records = ["Ana:34", "Bogdan:41", "Carmen", "Dan:forty"];
for (int pass = 1; pass <= 2; pass++)
{
    string[] input = pass == 1 ? records[..2] : records;
    try
    {
        int[] ages = ReadAges(input);
        Console.WriteLine($"pass {pass}: ages {string.Join(", ", ages)}");
    }
    catch (InvalidDataException e)
    {
        Console.WriteLine($"pass {pass}: {e.Message}");
        for (Exception? inner = e.InnerException; inner is not null; inner = inner.InnerException)
        {
            Console.WriteLine($"  caused by {inner.GetType().Name}: {inner.Message}");
        }
    }
}

static int[] ReadAges(string[] lines)
{
    int[] ages = new int[lines.Length];
    for (int i = 0; i < lines.Length; i++)
    {
        try
        {
            string[] parts = lines[i].Split(':');
            ages[i] = int.Parse(parts[1]);
        }
        catch (Exception e) when (e is FormatException or IndexOutOfRangeException)
        {
            throw new InvalidDataException($"Record {i + 1} (\"{lines[i]}\") is invalid.", e);
        }
    }
    return ages;
}
