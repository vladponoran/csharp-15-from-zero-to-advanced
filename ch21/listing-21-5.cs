// Listing 21.5: what IEquatable<T> changes for a struct
PlainSeat[] plain = new PlainSeat[100];
FastSeat[] fast = new FastSeat[100];
for (int i = 0; i < 100; i++)
{
    plain[i] = new PlainSeat(i / 10, i % 10);
    fast[i] = new FastSeat(i / 10, i % 10);
}

Console.WriteLine($"plain: found at {Array.IndexOf(plain, new PlainSeat(9, 9))}");
Console.WriteLine($"fast:  found at {Array.IndexOf(fast, new FastSeat(9, 9))}");

PlainSeat.Calls = 0;
FastSeat.ObjectCalls = 0;
FastSeat.TypedCalls = 0;
long before = GC.GetAllocatedBytesForCurrentThread();
Array.IndexOf(plain, new PlainSeat(9, 9));
long plainBytes = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
Array.IndexOf(fast, new FastSeat(9, 9));
long fastBytes = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine($"PlainSeat: Equals(object) called {PlainSeat.Calls} times, {plainBytes} bytes allocated");
Console.WriteLine($"FastSeat:  Equals(object) called {FastSeat.ObjectCalls} times, Equals(FastSeat) {FastSeat.TypedCalls} times, {fastBytes} bytes allocated");

IEquatable<FastSeat> asInterface = fast[0];      // boxes once, here
Console.WriteLine($"through the interface: {asInterface.Equals(new FastSeat(0, 0))}");

readonly struct PlainSeat(int row, int number)
{
    public static int Calls;
    public int Row { get; } = row;
    public int Number { get; } = number;

    public override bool Equals(object? obj)
    {
        Calls++;
        return obj is PlainSeat other && Row == other.Row && Number == other.Number;
    }
    public override int GetHashCode() => HashCode.Combine(Row, Number);
}

readonly struct FastSeat(int row, int number) : IEquatable<FastSeat>
{
    public static int ObjectCalls;
    public static int TypedCalls;
    public int Row { get; } = row;
    public int Number { get; } = number;

    public bool Equals(FastSeat other)
    {
        TypedCalls++;
        return Row == other.Row && Number == other.Number;
    }
    public override bool Equals(object? obj)
    {
        ObjectCalls++;
        return obj is FastSeat other && Equals(other);
    }
    public override int GetHashCode() => HashCode.Combine(Row, Number);
}
