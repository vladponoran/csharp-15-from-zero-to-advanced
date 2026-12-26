// Challenge 15: a Color class with predefined colors, a factory method and a cache
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

Color red = Color.Red;
Color parsed = Color.FromHex("#FF0000");
Console.WriteLine($"{red.Name} = {red.Hex}, FromHex(\"#FF0000\") is Color.Red: {object.ReferenceEquals(red, parsed)}");

Color teal = Color.FromHex("#008080");
Color again = Color.FromHex("#008080");
Console.WriteLine($"{teal.Name} = {teal.Hex}, created once: {object.ReferenceEquals(teal, again)}");

string[] inputs = ["#00ff00", "#12345", "#GG0000", "#336699"];
foreach (string input in inputs)
{
    string result = Color.TryFromHex(input, out Color? color) ? $"{color.Name} {color.Hex}" : "invalid";
    Console.WriteLine($"TryFromHex(\"{input}\"): {result}");
}
Console.WriteLine($"colors in the cache: {Color.CachedCount}");

class Color
{
    private static Color[] cache = new Color[4];
    private static int count;

    public static readonly Color Black;
    public static readonly Color White;
    public static readonly Color Red;
    public static readonly Color Green;
    public static readonly Color Blue;

    static Color()
    {
        Black = Add(0, 0, 0, "Black");
        White = Add(255, 255, 255, "White");
        Red = Add(255, 0, 0, "Red");
        Green = Add(0, 255, 0, "Green");
        Blue = Add(0, 0, 255, "Blue");
    }

    private Color(byte r, byte g, byte b, string name)
    {
        R = r;
        G = g;
        B = b;
        Name = name;
    }

    public byte R { get; }
    public byte G { get; }
    public byte B { get; }
    public string Name { get; }
    public string Hex => $"#{R:X2}{G:X2}{B:X2}";

    public static int CachedCount => count;

    public static Color FromHex(string hex)
    {
        if (TryFromHex(hex, out Color? color))
        {
            return color;
        }
        throw new FormatException($"'{hex}' is not a color in the form #RRGGBB.");
    }

    public static bool TryFromHex(string hex, [NotNullWhen(true)] out Color? color)
    {
        color = null;
        if (hex.Length != 7 || hex[0] != '#'
            || !TryParseByte(hex, 1, out byte r) || !TryParseByte(hex, 3, out byte g) || !TryParseByte(hex, 5, out byte b))
        {
            return false;
        }
        color = Find(r, g, b) ?? Add(r, g, b, $"Custom{count + 1}");
        return true;
    }

    private static bool TryParseByte(string hex, int start, out byte value) =>
        byte.TryParse(hex.Substring(start, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out value);

    private static Color? Find(byte r, byte g, byte b)
    {
        for (int i = 0; i < count; i++)
        {
            if (cache[i].R == r && cache[i].G == g && cache[i].B == b)
            {
                return cache[i];
            }
        }
        return null;
    }

    private static Color Add(byte r, byte g, byte b, string name)
    {
        if (count == cache.Length)
        {
            Array.Resize(ref cache, cache.Length * 2);
        }
        Color color = new Color(r, g, b, name);
        cache[count] = color;
        count++;
        return color;
    }
}
