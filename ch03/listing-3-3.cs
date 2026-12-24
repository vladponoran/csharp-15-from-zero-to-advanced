// Listing 3.3: the minimal toolkit, part 2: methods and exceptions
Console.WriteLine($"Square(7) = {Square(7)}");
Console.WriteLine($"Describe(-3) = {Describe(-3)}");

int[] values = [10, 20, 30];
try
{
    Console.WriteLine("Reading values[5]...");
    Console.WriteLine(values[5]);
    Console.WriteLine("This line is never reached.");
}
catch (IndexOutOfRangeException e)
{
    Console.WriteLine($"Caught {e.GetType().Name}: {e.Message}");
}
Console.WriteLine("The program continues after the catch block.");

static int Square(int n)
{
    return n * n;
}

static string Describe(int n)
{
    if (n < 0)
    {
        return "negative";
    }
    return "not negative";
}
