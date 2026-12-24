#!/usr/bin/env dotnet
#:property Optimize=true
// Challenge 46: counting words without a string for each word
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
string text = Example(2_000_000);

var simple = new Dictionary<string, int>();
long before = GC.GetAllocatedBytesForCurrentThread();
foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
{
    simple[word] = simple.GetValueOrDefault(word) + 1;
}
long withStrings = GC.GetAllocatedBytesForCurrentThread() - before;

before = GC.GetAllocatedBytesForCurrentThread();
var counter = new WordCounter();
foreach (Range range in text.AsSpan().Split(' '))
{
    if (text.AsSpan(range) is { IsEmpty: false } word)
    {
        counter[word]++;                                       // the indexer returns the number itself
    }
}
long withViews = GC.GetAllocatedBytesForCurrentThread() - before;

bool same = counter.Count == simple.Count;
int most = 0;
string favorite = "";
foreach (WordCounter.Entry entry in counter)
{
    same &= simple.TryGetValue(entry.Word.ToString(), out int count) && count == entry.Count;
    if (entry.Count > most)
    {
        (most, favorite) = (entry.Count, entry.Word.ToString());
    }
}
Console.WriteLine($"{text.Length / 1e6:F1} million characters, {counter.Count:N0} different words, the same result: {same}");
Console.WriteLine($"most frequent: {favorite}, {most:N0} times; never seen: {counter["dragon"]}");
Console.WriteLine($"with strings: {withStrings / 1e6:F1} MB, with views: {withViews / 1e6:F1} MB");

static string Example(int words)
{
    var random = new Random(46);
    return string.Create(words * 6, random, static (target, random) =>
    {
        target.Fill(' ');
        for (int i = 0; i < target.Length; i += 6)
        {
            int length = random.Next(1, 6);
            for (int k = 0; k < length; k++)
            {
                target[i + k] = (char)('a' + Math.Min(random.Next(12), random.Next(12)));
            }
        }
    });
}

// A hash table whose words all stand one behind the other in a single array
sealed class WordCounter
{
    private char[] letters = new char[1024];
    private int lettersUsed;
    private Slot[] slots = new Slot[256];
    private int[] buckets = NewBuckets(256);                   // the first slot of each chain, or -1

    public int Count { get; private set; }

    // A new word is added with 0. The reference is valid until the next new word, which may move the slots.
    public ref int this[ReadOnlySpan<char> word]
    {
        get
        {
            int hash = string.GetHashCode(word);
            for (int i = buckets[Bucket(hash)]; i >= 0; i = slots[i].Next)
            {
                ref Slot slot = ref slots[i];
                if (slot.Hash == hash && letters.AsSpan(slot.Start, slot.Length).SequenceEqual(word))
                {
                    return ref slot.Count;
                }
            }
            return ref Add(word, hash);
        }
    }

    public Enumerator GetEnumerator() => new(this);

    private ref int Add(ReadOnlySpan<char> word, int hash)
    {
        if (Count == slots.Length)
        {
            Array.Resize(ref slots, 2 * Count);
            buckets = NewBuckets(slots.Length);
            for (int i = 0; i < Count; i++)
            {
                Link(i);
            }
        }
        if (lettersUsed + word.Length > letters.Length)
        {
            Array.Resize(ref letters, Math.Max(2 * letters.Length, lettersUsed + word.Length));
        }
        word.CopyTo(letters.AsSpan(lettersUsed));
        slots[Count] = new Slot { Hash = hash, Start = lettersUsed, Length = word.Length };
        lettersUsed += word.Length;
        Link(Count);
        return ref slots[Count++].Count;
    }

    private void Link(int i)
    {
        ref int first = ref buckets[Bucket(slots[i].Hash)];
        slots[i].Next = first;
        first = i;
    }

    private int Bucket(int hash) => hash & (buckets.Length - 1);              // the length is a power of two

    private static int[] NewBuckets(int length)
    {
        int[] buckets = new int[length];
        buckets.AsSpan().Fill(-1);
        return buckets;
    }

    private struct Slot
    {
        public int Hash, Start, Length, Next, Count;
    }

    public readonly ref struct Entry(ReadOnlySpan<char> word, int count)
    {
        public ReadOnlySpan<char> Word { get; } = word;
        public int Count { get; } = count;
    }

    public struct Enumerator(WordCounter owner)
    {
        private int index = -1;

        public readonly Entry Current
        {
            get
            {
                ref readonly Slot slot = ref owner.slots[index];
                return new(owner.letters.AsSpan(slot.Start, slot.Length), slot.Count);
            }
        }

        public bool MoveNext() => ++index < owner.Count;
    }
}
