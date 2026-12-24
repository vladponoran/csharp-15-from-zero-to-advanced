// Listing 25.29: members that only integers or only floating-point types have
using System.Globalization;
using System.Numerics;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Bits.Describe((byte)12);
Bits.Describe(12);
Bits.Describe(-12);
Bits.Describe(1024L);

Console.WriteLine($"diagonal (double): {Shapes.Diagonal(3.0, 4.0)}, (float): {Shapes.Diagonal(1f, 1f)}, (Half): {Shapes.Diagonal((Half)1, (Half)1)}");
Console.WriteLine($"mean of 1 and NaN: {Shapes.SafeMean(1.0, double.NaN)}, of 2.5 and 3.5: {Shapes.SafeMean(2.5, 3.5)}");

static class Bits
{
    public static void Describe<T>(T value) where T : IBinaryInteger<T>
    {
        int bits = int.CreateChecked(T.PopCount(T.AllBitsSet));   // the width of T, in bits
        Console.WriteLine($"{typeof(T).Name,-5} {value,5}: {bits} bits, ones {T.PopCount(value)}, " +
            $"power of 2: {T.IsPow2(value)}, >> 1 = {value >> 1}, >>> 1 = {value >>> 1}");
    }
}

static class Shapes
{
    public static T Diagonal<T>(T width, T height) where T : IRootFunctions<T> =>
        T.Sqrt(width * width + height * height);       // Sqrt is a member of IRootFunctions<T>

    public static T SafeMean<T>(T first, T second) where T : IFloatingPointIeee754<T> =>
        T.IsNaN(first) || T.IsNaN(second) ? T.Zero : (first + second) / (T.One + T.One);
}
