// Exercise 52.2, unchanged from listing 52.2: an interface with helpers, for every .NET since .NET Framework 4.6.1
using System;

namespace Tides;

public interface ITide
{
    double WaterAt(int hour);                       // meters above the lowest water

    const double Reserve = 0.5;                     // meters that must remain under a ship

    static bool IsSafe(ITide tide, double depth, double draft, int hour) =>
        depth + tide.WaterAt(hour) >= draft + Reserve;
}

public class TwelveHourTide(int highWater, double range) : ITide
{
    public double WaterAt(int hour) =>
        Math.Round(range * (1 + Math.Cos(2 * Math.PI * (hour - highWater) / 12)) / 2, 1);
}
