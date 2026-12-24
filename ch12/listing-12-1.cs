// Listing 12.1: an unhandled exception and its stack trace
Console.WriteLine("Starting the report");
int[] counts = [12, 7, 0, 5];
PrintReport(counts);
Console.WriteLine("This line is never reached");

static void PrintReport(int[] values)
{
    for (int i = 0; i < values.Length; i++)
    {
        Console.WriteLine($"item {i}: 100 / {values[i]} = {Share(100, values[i])}");
    }
}

static int Share(int total, int part)
{
    return Divide(total, part);
}

static int Divide(int dividend, int divisor)
{
    return dividend / divisor;                      // throws DivideByZeroException for divisor 0
}
