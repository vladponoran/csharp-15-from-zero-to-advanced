// Listing 12.20: the last line of defense: one catch for everything, at the top of the program
try
{
    PrintReport([12, 7, 0, 5]);
    return 0;
}
catch (Exception e)                                 // the right place for catch (Exception): the top
{
    Console.Error.WriteLine($"error: the report failed ({e.GetType().Name}: {e.Message})");
    Console.Error.WriteLine("details for the developers:");
    Console.Error.WriteLine(e.ToString());
    return 2;
}

static void PrintReport(int[] values)
{
    Console.WriteLine("Report");
    for (int i = 0; i < values.Length; i++)
    {
        Console.WriteLine($"item {i}: 100 / {values[i]} = {100 / values[i]}");
    }
}
