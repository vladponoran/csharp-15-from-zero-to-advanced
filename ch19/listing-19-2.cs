// Listing 19.2: the size of structs and where their bytes live
using System.Runtime.CompilerServices;
#pragma warning disable CS0649   // fields never assigned: only the sizes matter here

Console.WriteLine($"PointS (two doubles):         {Unsafe.SizeOf<PointS>(),3} bytes");
Console.WriteLine($"PointC (a reference):         {Unsafe.SizeOf<PointC>(),3} bytes");
Console.WriteLine($"Padded (byte, double, byte):  {Unsafe.SizeOf<Padded>(),3} bytes");
Console.WriteLine($"Ordered (double, byte, byte): {Unsafe.SizeOf<Ordered>(),3} bytes");
Console.WriteLine($"Empty (no fields):            {Unsafe.SizeOf<Empty>(),3} bytes");
Console.WriteLine($"Tagged (string, int):         {Unsafe.SizeOf<Tagged>(),3} bytes");

long before = GC.GetAllocatedBytesForCurrentThread();
PointS local = new PointS();
local.X = 3;
long localBytes = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
PointS[] structs = new PointS[1000];
long structBytes = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
PointC[] classes = new PointC[1000];
for (int i = 0; i < classes.Length; i++)
{
    classes[i] = new PointC();
}
long classBytes = GC.GetAllocatedBytesForCurrentThread() - before;

Console.WriteLine($"a local struct:             {localBytes,6} bytes on the heap");
Console.WriteLine($"1,000 structs in an array:  {structBytes,6} bytes");
Console.WriteLine($"1,000 objects and an array: {classBytes,6} bytes");
GC.KeepAlive(structs);
GC.KeepAlive(classes);

struct PointS
{
    public double X;
    public double Y;
}

class PointC
{
    public double X;
    public double Y;
}

struct Padded
{
    public byte First;
    public double Middle;
    public byte Last;
}

struct Ordered
{
    public double Middle;
    public byte First;
    public byte Last;
}

struct Empty
{
}

struct Tagged
{
    public string Name;
    public int Id;
}
