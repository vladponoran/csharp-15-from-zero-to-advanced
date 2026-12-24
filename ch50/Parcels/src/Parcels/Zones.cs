namespace Parcels;

// How the countries are divided is our own affair, and it changes often.
internal static class Zones
{
    internal static int FactorFor(string country) => country switch
    {
        "RO" => 1,
        "BG" or "HU" or "MD" => 2,
        _ => 3,
    };
}
