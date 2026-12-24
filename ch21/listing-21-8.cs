// Listing 21.8: how a hash table uses GetHashCode and Equals
Console.WriteLine("1. Equals without GetHashCode:");
TitleSet broken = new TitleSet(1024);
NoHash stored = new NoHash("Dune");
NoHash wanted = new NoHash("Dune");
broken.Add(stored);
Console.WriteLine($"   Equals: {stored.Equals(wanted)}, same hash code: {stored.GetHashCode() == wanted.GetHashCode()}");
Console.WriteLine($"   Contains(another \"Dune\"): {broken.Contains(wanted)}");

Console.WriteLine("2. Equals with a matching GetHashCode:");
TitleSet good = new TitleSet(8);
string[] titles = ["Dune", "Emma", "Ulysses", "Beloved", "Dracula", "Hamlet", "Walden", "Lolita"];
foreach (string t in titles) good.Add(new GoodHash(t));
good.Print();
Counting.EqualsCalls = 0;
Console.WriteLine($"   Contains(\"Walden\"): {good.Contains(new GoodHash("Walden"))}, Equals calls: {Counting.EqualsCalls}");

Console.WriteLine("3. a constant hash code:");
TitleSet slow = new TitleSet(8);
foreach (string t in titles) slow.Add(new ConstantHash(t));
slow.Print();
Counting.EqualsCalls = 0;
Console.WriteLine($"   Contains(\"Walden\"): {slow.Contains(new ConstantHash("Walden"))}, Equals calls: {Counting.EqualsCalls}");

// A set of titles: an array of buckets, each bucket a small array.
class TitleSet(int bucketCount)
{
    private readonly Counting[][] buckets = new Counting[bucketCount][];

    private int BucketOf(Counting item) => (item.GetHashCode() & 0x7FFFFFFF) % buckets.Length;

    public bool Contains(Counting item)
    {
        Counting[]? bucket = buckets[BucketOf(item)];
        if (bucket is null) return false;
        foreach (Counting candidate in bucket)
            if (candidate.Equals(item)) return true;
        return false;
    }

    public void Add(Counting item)
    {
        if (Contains(item)) return;
        int index = BucketOf(item);
        buckets[index] = [.. buckets[index] ?? [], item];
    }

    public void Print()
    {
        for (int i = 0; i < buckets.Length; i++)
            Console.WriteLine($"   bucket {i}: {Describe(buckets[i])}");
    }

    private static string Describe(Counting[]? bucket)
    {
        if (bucket is null) return "-";
        string text = "";
        foreach (Counting c in bucket) text += c.Title + " ";
        return text;
    }
}

abstract class Counting(string title)
{
    public static int EqualsCalls;
    public string Title { get; } = title;

    public override bool Equals(object? obj)
    {
        EqualsCalls++;
        return obj is Counting other && GetType() == other.GetType() && Title == other.Title;
    }
    public override int GetHashCode() => base.GetHashCode();   // identity, like object
}

class NoHash(string title) : Counting(title) { }

class GoodHash(string title) : Counting(title)
{
    public override int GetHashCode() => Fnv(Title);

    // a fixed hash (FNV-1a, section 5.6), so that the buckets are the same in every run
    private static int Fnv(string text)
    {
        uint hash = 2166136261;
        foreach (char c in text) hash = unchecked((hash ^ c) * 16777619);
        return (int)hash;
    }
}

class ConstantHash(string title) : Counting(title)
{
    public override int GetHashCode() => 42;
}
