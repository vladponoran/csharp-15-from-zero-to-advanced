// Listing 15.12: a static constructor runs once, just before the class is first used
Console.WriteLine("program starts");
Console.WriteLine($"const: {Config.Version}");      // a constant: the class is not touched
Console.WriteLine($"name: {nameof(Config)}, type: {typeof(Config).Name}");
Console.WriteLine("first real use:");
Console.WriteLine($"Get(\"mode\") = {Config.Get("mode")}");
Console.WriteLine("second use:");
Console.WriteLine($"Get(\"retries\") = {Config.Get("retries")}");
Console.WriteLine();

Console.WriteLine("creating the first session");
Session a = new Session();
Console.WriteLine("creating the second session");
Session b = new Session();
Console.WriteLine($"sessions: {Session.Created}");

static class Config
{
    public const int Version = 3;

    private static readonly string[] keys = Trace("static field initializer: keys", ["mode", "retries"]);
    private static readonly string[] values;

    static Config()                                 // no access modifier, no parameters
    {
        Console.WriteLine("  static constructor of Config");
        values = ["fast", "5"];                     // a static readonly field: assignable here
    }

    public static string Get(string key)
    {
        for (int i = 0; i < keys.Length; i++)
        {
            if (keys[i] == key)
            {
                return values[i];
            }
        }
        return "(missing)";
    }

    private static string[] Trace(string message, string[] value)
    {
        Console.WriteLine($"  {message}");
        return value;
    }
}

class Session
{
    public static int Created { get; private set; }

    static Session()
    {
        Console.WriteLine("  static constructor of Session");
    }

    public Session()
    {
        Created++;
        Console.WriteLine($"  instance constructor, session {Created}");
    }
}
