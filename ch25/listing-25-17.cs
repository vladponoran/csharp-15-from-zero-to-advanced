// Listing 25.17: the Enum constraint
Console.WriteLine($"genres:   {EnumTools.Names<Genre>()}");
Console.WriteLine($"services: {EnumTools.Names<Services>()}");
Console.WriteLine($"parse:    {EnumTools.ParseOr("poetry", Genre.Unknown)}, {EnumTools.ParseOr("cookery", Genre.Unknown)}, " +
                  $"{EnumTools.ParseOr("42", Genre.Unknown)}");

Services desk = Services.Loans | Services.Printing;
Console.WriteLine($"flags:    {EnumTools.FlagsOf(desk)}");
Console.WriteLine($"flags:    {EnumTools.FlagsOf(Services.None)}");
Console.WriteLine($"Kind:     {EnumTools.Kind<Genre>()}, {EnumTools.Kind<Enum>()}");
// EnumTools.Names<int>();                            // error CS0315: int is not an Enum

static class EnumTools
{
    public static string Names<T>() where T : struct, Enum => string.Join(", ", Enum.GetNames<T>());

    public static T ParseOr<T>(string text, T fallback) where T : struct, Enum =>
        Enum.TryParse(text, ignoreCase: true, out T value) && Enum.IsDefined(value) ? value : fallback;

    public static string FlagsOf<T>(T value) where T : struct, Enum
    {
        string result = "";
        foreach (T flag in Enum.GetValues<T>())
        {
            if (!EqualityComparer<T>.Default.Equals(flag, default) && value.HasFlag(flag))
            {
                result += result.Length == 0 ? $"{flag}" : $" + {flag}";
            }
        }
        return result.Length == 0 ? "(none)" : result;
    }

    public static string Kind<T>() where T : Enum =>   // without struct, System.Enum itself is allowed
        typeof(T).IsAbstract ? $"{typeof(T).Name} (abstract)" : typeof(T).Name;
}

enum Genre { Unknown, Novel, Poetry, Drama }

[Flags]
enum Services { None = 0, Loans = 1, Printing = 2, Wifi = 4 }
