// Exercise 12.3 (solution): validating arguments with guard helpers
Test(1, 10, 3);
Test(5, 5, 1);
Test(1, 10, 0);
Test(10, 1, 2);
Test(-3, 3, 2);

static void Test(int start, int end, int step)
{
    try
    {
        int[] range = MakeRange(start, end, step);
        Console.WriteLine($"MakeRange({start}, {end}, {step}) = [{string.Join(", ", range)}]");
    }
    catch (ArgumentException e)
    {
        string firstLine = e.Message.Split(Environment.NewLine)[0];
        Console.WriteLine($"MakeRange({start}, {end}, {step}) -> {e.GetType().Name} for '{e.ParamName}': {firstLine}");
    }
}

static int[] MakeRange(int start, int end, int step)
{
    ArgumentOutOfRangeException.ThrowIfNegative(start);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step);
    ArgumentOutOfRangeException.ThrowIfGreaterThan(start, end);
    int[] result = new int[(end - start) / step + 1];
    for (int i = 0; i < result.Length; i++)
    {
        result[i] = start + i * step;
    }
    return result;
}
