// Listing 23.12: Deconstruct as an extension method
TimeSpan duration = TimeSpan.FromMinutes(135);
var (hours, minutes) = duration;                 // calls the extension Deconstruct
Console.WriteLine($"{duration} is {hours} h {minutes} min");

Version version = new Version(11, 0, 101);
(int major, int minor) = version;
Console.WriteLine($"{version}: major {major}, minor {minor}");

Version[] installed = [new Version(10, 0, 403), new Version(11, 0, 101)];
foreach (var (ma, mi) in installed)              // deconstruction in foreach, through the extension
{
    Console.WriteLine($"SDK line {ma}.{mi}");
}

static class DeconstructExtensions
{
    public static void Deconstruct(this TimeSpan span, out int hours, out int minutes)
    {
        hours = (int)span.TotalHours;
        minutes = span.Minutes;
    }

    public static void Deconstruct(this Version version, out int major, out int minor)
    {
        major = version.Major;
        minor = version.Minor;
    }
}
