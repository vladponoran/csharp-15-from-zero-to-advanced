// Listing 2.4: unit tests for Statistics
using Calc.Core;

namespace Calc.Tests;

public class StatisticsTests
{
    [Fact]
    public void Sum_AddsAllValues()
    {
        int result = Statistics.Sum([1, 2, 3, 4]);
        Assert.Equal(10, result);
    }

    [Fact]
    public void Average_OfOneAndTwo_IsOnePointFive()
    {
        double result = Statistics.Average([1, 2]);
        Assert.Equal(1.5, result);
    }
}
