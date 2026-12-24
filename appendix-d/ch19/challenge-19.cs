// Challenge: a set of bytes in 32 bytes of memory
using System.Runtime.CompilerServices;

ByteSet vowels = ByteSet.Of("aeiou");
ByteSet word = ByteSet.Of("education");
ByteSet digits = ByteSet.Range((byte)'0', (byte)'9');

Console.WriteLine($"vowels: {vowels} ({vowels.Count} values)");
Console.WriteLine($"word:   {word}");
Console.WriteLine($"word ∩ vowels: {word.Intersect(vowels)}");
Console.WriteLine($"word ∪ digits: {word.Union(digits)}");
Console.WriteLine($"word - vowels: {word.Except(vowels)}");

ByteSet copy = word;                              // a copy of the 32 bytes
copy = copy.Add((byte)'z');
Console.WriteLine($"copy has z: {copy.Contains((byte)'z')}, word has z: {word.Contains((byte)'z')}");

ByteSet edges = new ByteSet().Add(0).Add(63).Add(64).Add(127).Add(128).Add(255);
Console.WriteLine($"edges: {edges.Describe()}");
ByteSet many = ByteSet.Range(10, 20).Union(ByteSet.Range(200, 255)).Add(100);
Console.WriteLine($"many: {many.Describe()} ({many.Count} values)");
Console.WriteLine($"empty: '{new ByteSet().Describe()}', size: {Unsafe.SizeOf<ByteSet>()} bytes");
Console.WriteLine($"equal: {word.SetEquals(ByteSet.Of("noitacude"))}");

readonly struct ByteSet
{
    private readonly ulong bits0, bits1, bits2, bits3;   // values 0-63, 64-127, 128-191, 192-255

    private ByteSet(ulong b0, ulong b1, ulong b2, ulong b3)
    {
        bits0 = b0;
        bits1 = b1;
        bits2 = b2;
        bits3 = b3;
    }

    public static ByteSet Of(string text)
    {
        ByteSet set = new ByteSet();
        foreach (char c in text)
        {
            set = set.Add((byte)c);
        }
        return set;
    }

    public static ByteSet Range(byte first, byte last)
    {
        ByteSet set = new ByteSet();
        for (int value = first; value <= last; value++)  // int: a byte loop would never end at 255
        {
            set = set.Add((byte)value);
        }
        return set;
    }

    public bool Contains(byte value) => (Word(value >> 6) & (1UL << (value & 63))) != 0;

    public ByteSet Add(byte value) => With(value >> 6, Word(value >> 6) | (1UL << (value & 63)));

    public ByteSet Remove(byte value) => With(value >> 6, Word(value >> 6) & ~(1UL << (value & 63)));

    public ByteSet Union(ByteSet other) =>
        new ByteSet(bits0 | other.bits0, bits1 | other.bits1, bits2 | other.bits2, bits3 | other.bits3);

    public ByteSet Intersect(ByteSet other) =>
        new ByteSet(bits0 & other.bits0, bits1 & other.bits1, bits2 & other.bits2, bits3 & other.bits3);

    public ByteSet Except(ByteSet other) =>
        new ByteSet(bits0 & ~other.bits0, bits1 & ~other.bits1, bits2 & ~other.bits2, bits3 & ~other.bits3);

    public bool SetEquals(ByteSet other) =>
        bits0 == other.bits0 && bits1 == other.bits1 && bits2 == other.bits2 && bits3 == other.bits3;

    public int Count => (int)(ulong.PopCount(bits0) + ulong.PopCount(bits1) + ulong.PopCount(bits2) + ulong.PopCount(bits3));

    private ulong Word(int index) => index switch
    {
        0 => bits0,
        1 => bits1,
        2 => bits2,
        _ => bits3
    };

    private ByteSet With(int index, ulong word) => index switch
    {
        0 => new ByteSet(word, bits1, bits2, bits3),
        1 => new ByteSet(bits0, word, bits2, bits3),
        2 => new ByteSet(bits0, bits1, word, bits3),
        _ => new ByteSet(bits0, bits1, bits2, word)
    };

    // characters, for printable sets
    public override string ToString()
    {
        string result = "";
        for (int value = 0; value < 256; value++)
        {
            if (Contains((byte)value))
            {
                result += (char)value;
            }
        }
        return "{" + result + "}";
    }

    // numbers, with runs shown as ranges: "10-20, 100, 200-255"
    public string Describe()
    {
        string result = "";
        int value = 0;
        while (value < 256)
        {
            if (!Contains((byte)value))
            {
                value++;
                continue;
            }
            int start = value;
            while (value + 1 < 256 && Contains((byte)(value + 1)))
            {
                value++;
            }
            result += (result.Length > 0 ? ", " : "") + (start == value ? $"{start}" : $"{start}-{value}");
            value++;
        }
        return result;
    }
}
