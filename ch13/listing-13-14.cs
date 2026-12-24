// Listing 13.14: how much memory an object takes on the heap
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
const int Count = 100_000;

long before = GC.GetAllocatedBytesForCurrentThread();
Empty[] empties = new Empty[Count];
long arrayBytes = GC.GetAllocatedBytesForCurrentThread() - before;
Console.WriteLine($"array of {Count:N0} references: {arrayBytes:N0} bytes ({(double)arrayBytes / Count:F2} per element)");

before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < Count; i++)
{
    empties[i] = new Empty();
}
Report("Empty (no fields)", before);

OneInt[] ones = new OneInt[Count];
before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < Count; i++)
{
    ones[i] = new OneInt();
}
Report("OneInt (an int)", before);

ThreeInts[] threes = new ThreeInts[Count];
before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < Count; i++)
{
    threes[i] = new ThreeInts();
}
Report("ThreeInts (three ints)", before);

WithString[] texts = new WithString[Count];
before = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < Count; i++)
{
    texts[i] = new WithString();
}
Report("WithString (a reference)", before);
Console.WriteLine($"objects still in use: {empties.Length + ones.Length + threes.Length + texts.Length:N0}");

static void Report(string label, long start)
{
    long bytes = GC.GetAllocatedBytesForCurrentThread() - start;
    Console.WriteLine($"{label,-25} {(double)bytes / Count:F2} bytes per object");
}

class Empty
{
}

class OneInt
{
    public int A = 1;
}

class ThreeInts
{
    public int A = 1, B = 2, C = 3;
}

class WithString
{
    public string Text = "shared";                  // 8 bytes for the reference; the string is shared
}
