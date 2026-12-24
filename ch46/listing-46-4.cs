// Listing 46.4: the large object heap
byte[] small = new byte[84_975], large = new byte[84_976];
Console.WriteLine($"84,975 bytes: generation {GC.GetGeneration(small)}");
Console.WriteLine($"84,976 bytes: generation {GC.GetGeneration(large)}");

// It is the size of the object that counts, not of what it refers to
Console.WriteLine($"string[10_000] with long texts: generation {GC.GetGeneration(Enumerable.Range(0, 10_000).Select(_ => new string('x', 100)).ToArray())}");
Console.WriteLine($"string[10_622]:                 generation {GC.GetGeneration(new string[10_622])}");
Console.WriteLine($"a text of 42,489 letters:       generation {GC.GetGeneration(new string('x', 42_489))}");

// A list that grows leaves its old arrays behind, and the large ones among them on the large object heap
int before = GC.CollectionCount(2);
int large2 = 0;
for (int round = 0; round < 200; round++)
{
    var numbers = new List<int>();
    for (int i = 0; i < 1_000_000; i++)
    {
        numbers.Add(i);
    }
    large2 += numbers.Count;
}
int growing = GC.CollectionCount(2) - before;

before = GC.CollectionCount(2);
for (int round = 0; round < 200; round++)
{
    var numbers = new List<int>(1_000_000);                    // the right size from the beginning
    for (int i = 0; i < 1_000_000; i++)
    {
        numbers.Add(i);
    }
    large2 += numbers.Count;
}
Console.WriteLine($"200 lists of a million numbers: {growing} collections of generation 2 while growing, {GC.CollectionCount(2) - before} with a capacity");
GC.KeepAlive(large2);
