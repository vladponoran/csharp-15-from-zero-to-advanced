// Exercise 1.4 (solution): Subtract next to Add
Console.WriteLine(Calculator.Add(2, 3));
Console.WriteLine(Calculator.Subtract(10, 4));

static class Calculator
{
    public static int Add(int x, int y)
    {
        return x + y;
    }

    public static int Subtract(int x, int y)
    {
        return x - y;
    }
}
