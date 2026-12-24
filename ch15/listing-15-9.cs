// Listing 15.9: a static class: a named group of helpers that is never instantiated
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine($"10 km = {Units.KilometersToMiles(10):F2} miles");
Console.WriteLine($"26.2 miles = {Units.MilesToKilometers(26.2):F2} km");
Console.WriteLine($"1.80 m = {Units.FeetAndInches(1.80)}");
Console.WriteLine($"conversions so far: {Units.Conversions}");

Console.WriteLine(TextTools.Center("menu", 12, '*'));
Console.WriteLine(TextTools.Center("settings", 12, '*'));
Console.WriteLine($"[{TextTools.Repeat("ab", 3)}]");

static class Units
{
    private const double KilometersPerMile = 1.609344;
    private const double MetersPerInch = 0.0254;

    public static int Conversions { get; private set; }   // static state is allowed too

    public static double KilometersToMiles(double km)
    {
        Conversions++;
        return km / KilometersPerMile;
    }

    public static double MilesToKilometers(double miles)
    {
        Conversions++;
        return miles * KilometersPerMile;
    }

    public static string FeetAndInches(double meters)
    {
        Conversions++;
        int totalInches = (int)Math.Round(meters / MetersPerInch);
        return $"{totalInches / 12} ft {totalInches % 12} in";
    }
}

static class TextTools
{
    public static string Center(string text, int width, char fill)
    {
        int left = (width - text.Length) / 2;
        int right = width - text.Length - left;
        return new string(fill, left) + text + new string(fill, right);
    }

    public static string Repeat(string text, int times)
    {
        string result = "";
        for (int i = 0; i < times; i++)
        {
            result += text;
        }
        return result;
    }
}
