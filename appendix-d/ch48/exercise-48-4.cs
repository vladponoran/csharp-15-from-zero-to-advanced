#!/usr/bin/env dotnet
// Exercise 48.4: the repaired report
#:property TargetFrameworks=net11.0;net11.0-windows
#pragma warning disable CS0618                          // the old price is needed for comparison, until the list of 2027 is there
using System.Diagnostics;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Checks.Prices();
Console.WriteLine($"old {Prices.Old}, new {Prices.New}");
Bell.Ring();

static class Checks
{
    [Conditional("DEBUG")]
    public static void Prices()
    {
        Console.WriteLine("checking the prices");
        if (global::Prices.New <= 0)
        {
            throw new InvalidOperationException("a price is missing");
        }
    }
}

static class Bell
{
    public static void Ring()
    {
        if (OperatingSystem.IsWindows())
        {
            Console.Beep(440, 200);
        }
        Console.WriteLine("ding");
    }
}

static class Prices
{
    [Obsolete("use New")]
    public const decimal Old = 0.20m;
    public const decimal New = 0.25m;
}
