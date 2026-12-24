using System.Globalization;

namespace Parcels.Files;

public static class ParcelFile
{
    // One parcel per line: receiver;country;grams
    public static IEnumerable<Parcel> Read(TextReader text)
    {
        while (text.ReadLine() is string line)
        {
            yield return line.Split(';') is [var receiver, var country, var weight] && int.TryParse(weight, CultureInfo.InvariantCulture, out int grams)
                ? new Parcel(receiver, country, grams)
                : throw new FormatException($"not a parcel: '{line}'");
        }
    }
}
