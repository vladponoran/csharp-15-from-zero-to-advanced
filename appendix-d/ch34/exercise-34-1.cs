// Exercise 34.1: the values of a settings file, classified with type, constant, relational and logical patterns
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

(string Key, object? Value)[] settings =
[
    ("port", 8080), ("admin-port", 443), ("debug-port", 0), ("bad-port", 70000), ("big-port", 8080L),
    ("ratio", 0.75), ("bad-ratio", double.NaN), ("limit", double.PositiveInfinity),
    ("mode", "auto"), ("name", ""), ("theme", "Dark"), ("verbose", true),
    ("timeout", TimeSpan.FromSeconds(30)), ("delay", TimeSpan.FromSeconds(-1)), ("start", DayOfWeek.Monday),
    ("missing", null), ("tags", new[] { "a", "b" }),
];
foreach (var (key, value) in settings)
{
    Console.WriteLine($"{key,-11} {Describe(value)}");
}

// (b) The trap of the boxed long: a pattern with int constants never matches a long
object port = 8080L;
Console.WriteLine($"8080L is > 0 and <= 65535: {port is > 0 and <= 65535}; as a long: {port is long and > 0 and <= 65535}");

static string Describe(object? value) => value switch
{
    null => "missing",
    bool on => $"a switch, {(on ? "on" : "off")}",
    0 => "any free port",
    int and (< 0 or > 65535) => "not a port",
    int and < 1024 => "a system port",
    int n => $"port {n}",
    long n and >= 0 and <= 65535 => $"port {n} (written as a long)",
    long => "a long out of range",
    double.NaN => "not a number",
    double.PositiveInfinity or double.NegativeInfinity => "unlimited",
    double and >= 0 and <= 1 => $"a ratio of {value:P0}",
    double d => $"the number {d}",
    "" => "an empty string",
    "auto" or "none" => $"the keyword {value}",
    string s => $"the text \"{s}\"",
    TimeSpan t when t < TimeSpan.Zero => "a negative duration",
    TimeSpan t => $"a duration of {t.TotalSeconds} s",
    Enum e => $"the {e.GetType().Name} {e}",
    _ => $"an unsupported {value.GetType().Name}",
};
