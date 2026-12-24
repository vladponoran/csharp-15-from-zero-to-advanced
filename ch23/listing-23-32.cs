// Listing 23.32: extension indexers need C# 15 (build only)
#:property LangVersion=14

int flags = 0b_0101;
Console.WriteLine(flags.IsSet(2));               // an extension method: fine in C# 14
Console.WriteLine(flags[2]);

static class BitExtensions
{
    extension(int value)
    {
        public bool IsSet(int bit) => (value & (1 << bit)) != 0;
        public bool this[int bit] => (value & (1 << bit)) != 0;    // CS9327 in C# 14
    }
}
