// Listing 46.1: what objects cost
Console.WriteLine($"object          {Cost(() => new object()),3} bytes");
Console.WriteLine($"Counter         {Cost(() => new Counter()),3} bytes: one int");
Console.WriteLine($"Position        {Cost(() => new Position()),3} bytes: two ints");
Console.WriteLine($"Book            {Cost(() => new Book()),3} bytes: two references, an int and a bool");
Console.WriteLine($"a boxed int     {Cost(() => (object)Environment.ProcessId),3} bytes");
Console.WriteLine($"int[0]          {Cost(() => new int[0]),3} bytes");
Console.WriteLine($"int[10]         {Cost(() => new int[10]),3} bytes: 40 for the numbers");
Console.WriteLine($"byte[1]         {Cost(() => new byte[1]),3} bytes");
Console.WriteLine($"4 letters       {Cost(() => new string('x', 4)),3} bytes: 8 for the letters");
Console.WriteLine($"Position[1000]  {Cost(() => new Position[1000]),6} bytes: only references, all null");
Console.WriteLine($"Point[1000]     {Cost(() => new Point[1000]),6} bytes: the structs themselves");

// How many bytes a function allocates on the heap; the first call is not counted, because it also prepares things
static long Cost(Func<object> create)
{
    GC.KeepAlive(create());
    long before = GC.GetAllocatedBytesForCurrentThread();
    object made = create();
    long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
    GC.KeepAlive(made);
    return bytes;
}

class Counter { public int Value { get; set; } }
class Position { public int X { get; set; } public int Y { get; set; } }
class Book { public string? Title { get; set; } public string? Author { get; set; } public int Year { get; set; } public bool Lent { get; set; } }
struct Point { public int X { get; set; } public int Y { get; set; } }
