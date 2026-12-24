// Listing 19.25: switch expressions over an enum
Console.WriteLine(Color(Severity.Warning));
Console.WriteLine(Label(Severity.Error));
Console.WriteLine(Label((Severity)7));

try
{
    Console.WriteLine(Color((Severity)7));
}
catch (Exception e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static string Color(Severity severity) => severity switch
{
    Severity.Info => "blue",                  // every named value is handled...
    Severity.Warning => "yellow",
    Severity.Error => "red"
};                                            // ...but not the unnamed ones: warning CS8524

static string Label(Severity severity) => severity switch
{
    Severity.Info => "info",
    Severity.Warning => "warning",
    Severity.Error => "error",
    _ => $"unknown ({(int)severity})"
};

enum Severity
{
    Info,
    Warning,
    Error
}
