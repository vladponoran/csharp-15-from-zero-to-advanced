// Listing 23.19: extension blocks that the compiler refuses (build only)
Console.WriteLine("ok".Length);

static class Refused
{
    extension(string text)
    {
        public int Visits;                                  // CS9282: a field
        public int Counter { get; set; }                    // CS9282: an auto-property
        public event Action? Changed;                       // CS9282: an event
        public string Title { get => text; init { } }       // CS9304: an init accessor
    }

    extension(ref string text) { }                           // CS9300: ref receiver of a class type
    extension(in string text) { }                            // CS9301: in receiver of a class type

    extension(DateOnly)
    {
        public int Year2 => 0;                              // CS9303: instance member, unnamed receiver
    }

    extension<T>(int number)
    {
        public int Twice => number * 2;                     // CS9295: T is never used
    }

    public static string Shout(this string text) => text;
    extension(string text)
    {
        public string Shout() => text;                      // CS0111: the same method as Shout above
    }
}

class NotStatic
{
    extension(string text) { }                              // CS9283: not a static class
}
