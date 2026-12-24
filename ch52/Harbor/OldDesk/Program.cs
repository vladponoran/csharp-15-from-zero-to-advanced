// Listing 52.7: the same rules in a program for .NET Framework, written in C# 7.3
using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Tides;

static class Program
{
    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        ITide tide = new TwelveHourTide(highWater: 6, range: 3);
        Console.WriteLine($"{RuntimeInformation.FrameworkDescription}, reserve {ITide.Reserve} m");
        for (int hour = 0; hour < 24; hour += 3)
        {
            string answer = ITide.IsSafe(tide, 6.0, 7.4, hour) ? "yes" : "no";
            Console.WriteLine($"{hour,2}:00  water {tide.WaterAt(hour):0.0} m  Delta may lie at the pier: {answer}");
        }
    }
}
