// Listing 15.20: what the compiler refuses in constant declarations
Console.WriteLine(Limits.Count);

class Limits
{
    public const int Count = Environment.ProcessorCount;   // CS0133: known only at run time
    public const int Version = 2;
    public const string Label = $"v{Version}";      // CS0133: an int in an interpolated constant
    public const DateTime Start = new DateTime(2026, 1, 1);   // CS0283: not a constant type
    public const int[] Sizes = [1, 2, 3];           // CS0133: arrays are created at run time
    public const object Name = "basket";            // CS0134: only null for other reference types
    public static const int Max = 10;               // CS0504: const is already static
    public const int Big = int.MaxValue + 1;        // CS0220: overflow at compile time
    public const string Unit = "kg";
    public const string Padded = $"{Unit,10}";      // CS0133: alignment needs formatting at run time
    public const int? Missing = null;               // CS0283: nullable value types are not constant types
    public const int Ratio = 10 / 0;                // CS0020: integer division by constant zero
    public const int A = B + 1;                     // CS0110: a circular definition
    public const int B = A + 1;
}
