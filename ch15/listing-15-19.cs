// Listing 15.19: constants are computed by the compiler; static readonly fields when the program runs
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Console.WriteLine($"seconds per week: {Limits.SecondsPerWeek}");
Console.WriteLine($"{Limits.Title}, max {Limits.MaxItems} items, fee {Limits.Fee}, key {Limits.Key}");
Console.WriteLine($"half of int.MaxValue: {Limits.Half}, tau: {Limits.Tau}");
Console.WriteLine($"wrapped: {Limits.Wrapped}, infinity: {Limits.Infinity}, joined: {Limits.Joined}");
Console.WriteLine(Describe(3));
Console.WriteLine(Describe(Limits.MaxItems));
Console.WriteLine(Greet());

const int Local = Limits.MaxItems * 2;              // a local constant built from another constant
Console.WriteLine($"local constant: {Local}");

Console.WriteLine($"new line on this system: {Settings.NewLineLength} character(s)");
Console.WriteLine($"weekdays: {string.Join(", ", Settings.Weekdays)}");
Console.WriteLine($"default rate: {Settings.DefaultRate}");

static string Describe(int items) => items switch
{
    0 => "empty",
    Limits.MaxItems => "full",                      // a constant can be a case label
    _ => $"{items} items",
};

static string Greet(string name = Limits.Guest) => $"Hello, {name}!";   // and a default value

class Limits
{
    public const int MaxItems = 12;                 // const is implicitly static
    public const int SecondsPerWeek = 7 * 24 * 60 * 60;
    public const int Half = int.MaxValue / 2;
    public const double Tau = Math.PI * 2;          // Math.PI is itself a constant
    public const int Wrapped = unchecked(int.MaxValue + 1);   // overflow allowed explicitly
    public const double Infinity = 1.0 / 0;         // floating-point division by zero: not an error
    public const decimal Fee = 2.50m;
    public const string Product = "Basket";
    public const string Version = "2.1";
    public const string Title = $"{Product} {Version}";            // constant strings only
    public const string Key = nameof(MaxItems);
    public const string Joined = Product + " " + Version;   // + on constant strings
    public const string Guest = "guest";
}

class Settings
{
    public static readonly int NewLineLength = Environment.NewLine.Length;   // known at run time
    public static readonly string[] Weekdays = ["Mon", "Tue", "Wed", "Thu", "Fri"];
    public static readonly decimal DefaultRate = ComputeRate();

    private static decimal ComputeRate() => Limits.Fee * 2;
}
