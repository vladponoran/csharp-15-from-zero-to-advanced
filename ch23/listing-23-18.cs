// Listing 23.18: static extension members
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// Called on the type, as if DateOnly, int and Math had declared them
DateOnly due = DateOnly.FromIso("2027-01-06");
Console.WriteLine($"due {due:yyyy-MM-dd}, library founded {DateOnly.LibraryFounded:yyyy-MM-dd}");
Console.WriteLine($"parsed: {int.ParseOrDefault("42", -1)}, {int.ParseOrDefault("forty", -1)}");
Console.WriteLine($"share: {Math.Percent(37, 120):F1} %");
Console.WriteLine($"calls to ParseOrDefault: {int.ParseCalls}");

static class StaticExtensions
{
    private static int parseCalls;                  // a static field of the class, not of the block

    // No receiver name: the block contains only static members
    extension(DateOnly)
    {
        public static DateOnly LibraryFounded => new DateOnly(1891, 3, 1);

        public static DateOnly FromIso(string text) =>
            DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    extension(int)
    {
        public static int ParseCalls => parseCalls;

        public static int ParseOrDefault(string text, int fallback)
        {
            parseCalls++;
            return int.TryParse(text, out int value) ? value : fallback;
        }
    }

    // Math is a static class: it can be extended with static members
    extension(Math)
    {
        public static double Percent(double part, double whole) => part * 100 / whole;
    }
}
