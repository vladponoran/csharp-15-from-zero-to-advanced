// Listing 28.7: what a struct enumerator saves
using System.Collections.Immutable;

List<int> list = [1965, 1815, 1854];
ImmutableArray<int> immutable = [1965, 1815, 1854];
int[] array = [1965, 1815, 1854];
IEnumerable<int> listAsInterface = list;
IEnumerable<int> immutableAsInterface = immutable;           // boxes the struct ImmutableArray<int> once, here
IEnumerable<int> arrayAsInterface = array;
IEnumerable<int> emptyList = new List<int>();

for (int round = 1; round <= 2; round++)                     // the first round also pays for one-time setup
{
    Console.WriteLine($"round {round}, bytes allocated by one foreach:");
    Console.WriteLine($"  List<int>                   {OverList(list)}");
    Console.WriteLine($"  List<int> as IEnumerable    {OverInterface(listAsInterface)}");
    Console.WriteLine($"  ImmutableArray<int>         {OverImmutable(immutable)}");
    Console.WriteLine($"  ImmutableArray as interface {OverInterface(immutableAsInterface)}");
    Console.WriteLine($"  int[]                       {OverArray(array)}");
    Console.WriteLine($"  int[] as IEnumerable        {OverInterface(arrayAsInterface)}");
    Console.WriteLine($"  empty List as IEnumerable   {OverInterface(emptyList)}");
}

static long OverList(List<int> items)                        // List<int>.Enumerator, a struct on the stack
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    int sum = 0;
    foreach (int item in items) sum += item;
    return GC.GetAllocatedBytesForCurrentThread() - before;
}

static long OverImmutable(ImmutableArray<int> items)         // ImmutableArray<int>.Enumerator, a struct
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    int sum = 0;
    foreach (int item in items) sum += item;
    return GC.GetAllocatedBytesForCurrentThread() - before;
}

static long OverArray(int[] items)                           // a for loop over the indices
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    int sum = 0;
    foreach (int item in items) sum += item;
    return GC.GetAllocatedBytesForCurrentThread() - before;
}

static long OverInterface(IEnumerable<int> items)            // IEnumerator<int>: an object on the heap
{
    long before = GC.GetAllocatedBytesForCurrentThread();
    int sum = 0;
    foreach (int item in items) sum += item;
    return GC.GetAllocatedBytesForCurrentThread() - before;
}
