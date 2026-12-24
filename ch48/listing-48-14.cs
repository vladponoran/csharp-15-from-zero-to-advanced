// Listing 48.14: a mistake that waits for the day of the release
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
decimal fine = 0.25m;

#if DEBUG
Console.WriteLine($"debug: the fine is {fine}");
#else
Console.WriteLine($"the fine is {finePerDay}");          // the variable was renamed last week
#endif
