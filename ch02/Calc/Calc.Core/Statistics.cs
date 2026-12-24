// Listing 2.3: a small class library to test (with a bug)
namespace Calc.Core;

public static class Statistics
{
    public static int Sum(int[] values)
    {
        int total = 0;
        foreach (int value in values)
        {
            total += value;
        }
        return total;
    }

    public static double Average(int[] values)
    {
        return Sum(values) / values.Length;
    }
}
