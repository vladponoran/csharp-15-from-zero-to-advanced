namespace Parcels;

/// <summary>Something that is sent to a person in a country.</summary>
/// <param name="Receiver">The name of the person.</param>
/// <param name="Country">The two letters of the country, for example RO.</param>
/// <param name="Grams">The weight in grams.</param>
public sealed record Parcel(string Receiver, string Country, int Grams);

/// <summary>What it costs to send a parcel.</summary>
public static class PriceList
{
    /// <summary>The heaviest parcel that is accepted, in grams.</summary>
    public static int MaxGrams => 5000;

    /// <summary>The price of a parcel in euros.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The parcel is too heavy, or has no weight.</exception>
    public static decimal For(Parcel parcel)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(parcel.Grams);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(parcel.Grams, MaxGrams);
        decimal price = parcel.Grams switch
        {
            <= 100 => 2.00m,
            <= 1000 => 4.50m,
            _ => 9.00m,
        };
        return price * Zones.FactorFor(parcel.Country);
    }
}
