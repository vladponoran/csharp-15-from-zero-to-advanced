// Listing 25.12: a constraint calls interface members without boxing
const int N = 1000;
int later = 0;

long before = GC.GetAllocatedBytesForCurrentThread();
for (int year = 0; year < N; year++)
{
    if (Compare.ThroughInterface(year, 500)) later++;  // the int is boxed to become an IComparable<int>
}
long boxed = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
for (int year = 0; year < N; year++)
{
    if (Compare.ThroughConstraint(year, 500)) later++; // T = int: no box
}
long constrained = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine($"later: {later}");
Console.WriteLine($"interface parameter:  {boxed,6} bytes for {N} calls");
Console.WriteLine($"constrained generic:  {constrained,6} bytes for {N} calls");

static class Compare
{
    public static bool ThroughInterface(IComparable<int> value, int other) => value.CompareTo(other) > 0;

    public static bool ThroughConstraint<T>(T value, T other) where T : IComparable<T> => value.CompareTo(other) > 0;
}
