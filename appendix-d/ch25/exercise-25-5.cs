// Exercise 25.5: helpers for enum types
Console.WriteLine($"after Novel: {EnumTools.Next(Genre.Novel)}, after Drama: {EnumTools.Next(Genre.Drama)}");
Console.WriteLine($"after (Genre)42: {EnumTools.Next((Genre)42)}");
Console.WriteLine($"flags: Genre {EnumTools.IsFlags<Genre>()}, Services {EnumTools.IsFlags<Services>()}");

Services desk = EnumTools.Combine([Services.Loans, Services.Wifi]);
Console.WriteLine($"combined: {desk}, as a number {(int)desk}");
Console.WriteLine($"combined nothing: {EnumTools.Combine(Array.Empty<Services>())}");

static class EnumTools
{
    public static T Next<T>(T value) where T : struct, Enum
    {
        T[] values = Enum.GetValues<T>();
        int index = Array.IndexOf(values, value);      // -1 for a value without a name
        return values[(index + 1) % values.Length];
    }

    public static bool IsFlags<T>() where T : struct, Enum =>
        typeof(T).IsDefined(typeof(FlagsAttribute), inherit: false);

    public static T Combine<T>(T[] flags) where T : struct, Enum
    {
        ulong bits = 0;
        foreach (T flag in flags)
        {
            bits |= Convert.ToUInt64(flag);            // boxes the value to read its number
        }
        return (T)Enum.ToObject(typeof(T), bits);      // and back: boxing again, then unboxing
    }
}

enum Genre { Unknown, Novel, Poetry, Drama }

[Flags]
enum Services { None = 0, Loans = 1, Printing = 2, Wifi = 4 }
