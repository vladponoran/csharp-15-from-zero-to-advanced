// Listing 1.5: a method to look at in IL
Console.WriteLine(Calculator.Add(2, 3));
Console.WriteLine(Calculator.Add(-7, 7));

static class Calculator
{
    public static int Add(int x, int y)
    {
        return x + y;
    }
}
