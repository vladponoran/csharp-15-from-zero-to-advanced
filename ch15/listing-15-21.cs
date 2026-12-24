// Listing 15.21: where a static readonly field cannot replace a constant, and who may assign it
Console.WriteLine(Describe(5));
Console.WriteLine(Greet());

static string Describe(int items)
{
    switch (items)
    {
        case Settings.MaxItems:                     // CS9135: a case label needs a constant
            return "full";
        default:
            return $"{items} items";
    }
}

static string Greet(string name = Settings.Guest) => name;   // CS1736: a default value too

class Settings
{
    public static readonly int MaxItems = 12;
    public static readonly string Guest = "guest";
    public const int Limit = 3;

    public static void Change()
    {
        MaxItems = 20;                              // CS0198: only in a static constructor
        Limit = 4;                                  // CS0131: a constant is not a variable
    }
}
