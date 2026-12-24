// Listing 43.8: dates as text
using System.Globalization;

DateTimeOffset moment = new(2027, 3, 5, 18, 7, 9, 45, TimeSpan.FromHours(2));
var invariant = CultureInfo.InvariantCulture;
Console.WriteLine("format              result");
foreach (string format in new[] { "O", "s", "u", "R", "d", "D", "t", "T", "g", "G", "Y", "M" })
{
    Console.WriteLine($"{format,-20}{moment.ToString(format, invariant)}");
}
foreach (string format in new[] { "yyyy-MM-dd HH:mm", "d MMMM yyyy", "ddd, dd MMM yy", "h:mm tt", "HH:mm:ss.fff", "HH:mm:ss.FFF", "yyyy-MM-dd'T'HH:mm:sszzz", "yyyy-mm-dd", "hh:mm", "%d" })
{
    Console.WriteLine($"{format,-26}{moment.ToString(format, invariant)}");
}

Console.WriteLine("\nculture  d             yyyy-MM-dd    HH:mm    dd/MM/yyyy");
foreach (string name in new[] { "en-US", "en-GB", "de-DE", "ro-RO", "th-TH", "fi-FI" })
{
    var culture = CultureInfo.GetCultureInfo(name);
    Console.WriteLine($"{name,-9}{moment.ToString("d", culture),-14}{moment.ToString("yyyy-MM-dd", culture),-14}{moment.ToString("HH:mm", culture),-9}{moment.ToString("dd/MM/yyyy", culture)}");
}
