// Listing 15.3: static properties: auto-implemented, computed, validated with field, and lazily created
Console.WriteLine($"level: {Log.MinimumLevel}, messages: {Log.Count}");
Log.Write(1, "connecting");
Log.Write(3, "connected");
Log.MinimumLevel = 2;
Log.Write(1, "sending 12 bytes");                   // below the minimum level: ignored
Log.Write(4, "server not responding");
Console.WriteLine($"level: {Log.MinimumLevel}, messages: {Log.Count}, last: {Log.Last}");

try
{
    Log.MinimumLevel = 9;
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine($"MinimumLevel = 9 refused, still {Log.MinimumLevel}");
}

Console.WriteLine($"Settings created yet? {Settings.IsCreated}");
Settings first = Settings.Current;
Settings second = Settings.Current;
Console.WriteLine($"Settings created yet? {Settings.IsCreated}, same object: {object.ReferenceEquals(first, second)}");
Console.WriteLine($"theme: {Settings.Current.Theme}");

class Log
{
    public static int Count { get; private set; }  // static auto-property

    public static string Last { get; private set; } = "(none)";

    public static int MinimumLevel                  // static property with the field keyword
    {
        get;
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, 1);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 5);
            field = value;
        }
    } = 1;

    public static void Write(int level, string message)
    {
        if (level < MinimumLevel)
        {
            return;
        }
        Count++;
        Last = message;
        Console.WriteLine($"  [{level}] {message}");
    }
}

class Settings
{
    private static Settings? current;

    private Settings()
    {
        Console.WriteLine("  (creating the settings)");
    }

    public static bool IsCreated => current is not null;   // computed static property

    public static Settings Current => current ??= new Settings();   // created on first use

    public string Theme { get; set; } = "light";
}
