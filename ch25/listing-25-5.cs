// Listing 25.5: the unmanaged constraint
using System.Runtime.CompilerServices;

Raw.Report<int>();
Raw.Report<double>();
Raw.Report<Level>();
Raw.Report<Shelf>();
Raw.Report<Pair<short>>();                              // a generic struct of unmanaged parts is unmanaged
// Raw.Report<Note>();                                  // error CS8377: Note contains a string reference

Console.WriteLine($"Note contains references: {RuntimeHelpers.IsReferenceOrContainsReferences<Note>()}");
Console.WriteLine($"Pair<string> contains references: {RuntimeHelpers.IsReferenceOrContainsReferences<Pair<string>>()}");

static class Raw
{
    public static void Report<T>() where T : unmanaged
    {
        T? missing = null;                              // unmanaged implies struct: T? is Nullable<T>
        Console.WriteLine($"{typeof(T).Name,-8} {Unsafe.SizeOf<T>(),2} bytes, " +
            $"references: {RuntimeHelpers.IsReferenceOrContainsReferences<T>()}, T? has value: {missing.HasValue}");
    }
}

enum Level : byte { Low, High }

record struct Shelf(int Number, double Width);

record struct Pair<T>(T First, T Second);

record struct Note(string Text);
