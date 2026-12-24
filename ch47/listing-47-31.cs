// Listing 47.31: attributes that the runtime obeys
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

Console.WriteLine($"Loose: {Unsafe.SizeOf<Loose>()} bytes, Packed: {Unsafe.SizeOf<Packed>()} bytes");

// Two fields at the same place: the bits of a float, read as an int
var bits = new Bits { Number = 1.0f };
Console.WriteLine($"1.0f is stored as {bits.Whole:X8}, sign {bits.Highest >> 7}, {Unsafe.SizeOf<Bits>()} bytes");

// Eight values in a struct without an array
var week = new Week();
week[0] = 12;
week[6] = 30;
int sum = 0;
foreach (int loans in week)
{
    sum += loans;
}
Span<int> weekend = week[5..];
Console.WriteLine($"a week: {sum} loans, at the weekend {weekend[0] + weekend[1]}, {Unsafe.SizeOf<Week>()} bytes");

// Each thread has its own
Counters.Mine = 1;
Counters.Shared = 1;
var thread = new Thread(() => Console.WriteLine($"another thread sees {Counters.Shared} and {Counters.Mine}"));
thread.Start();
thread.Join();

// Some of them are not stored as attributes, but as a part of the description
Console.WriteLine($"Packed: layout {typeof(Packed).StructLayoutAttribute!.Value}, pack {typeof(Packed).StructLayoutAttribute!.Pack}");
Console.WriteLine($"Add:    {typeof(Counters).GetMethod("Add")!.MethodImplementationFlags}");
Console.WriteLine($"Week:   {typeof(Week).GetCustomAttribute<InlineArrayAttribute>()!.Length} elements");

record struct Loose(byte Shelf, long Number, byte Floor);

[StructLayout(LayoutKind.Sequential, Pack = 1)]                // no gaps between the fields
record struct Packed(byte Shelf, long Number, byte Floor);

[StructLayout(LayoutKind.Explicit)]                            // the program decides where each field is
struct Bits
{
    [FieldOffset(0)] public float Number;
    [FieldOffset(0)] public int Whole;
    [FieldOffset(3)] public byte Highest;
}

[InlineArray(7)]                                               // the field exists seven times
struct Week { private int day; }

static class Counters
{
    [ThreadStatic] public static int Mine;
    public static int Shared;

    [MethodImpl(MethodImplOptions.NoInlining)]                 // the JIT compiler has to leave the call as it is
    public static int Add(int a, int b) => a + b;
}
