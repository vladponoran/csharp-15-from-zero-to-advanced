#!/usr/bin/env dotnet
#:property Optimize=true
// Exercise 46.1: the same results without garbage
string[] titles = ["Dune", "Emma", "Kim", "War and Peace", "The Left Hand of Darkness"];

Compare("the longest title", () => titles.OrderByDescending(t => t.Length).First().Length, () => LongestOf(titles));
Compare("words in all titles", () => titles.Sum(t => t.Split(' ').Length), () => WordsIn(titles));
Compare("starts with 'the'", () => titles.Count(t => t.ToLower().StartsWith("the")), () => StartWith(titles, "the"));
Compare("letters of an ISBN", () => string.Concat("978-0441013593".Where(char.IsDigit)).Length, () => DigitsIn("978-0441013593"));

static int LongestOf(ReadOnlySpan<string> titles)
{
    int longest = 0;
    foreach (string title in titles)
    {
        longest = Math.Max(longest, title.Length);
    }
    return longest;
}

static int WordsIn(ReadOnlySpan<string> titles)
{
    int words = 0;
    foreach (string title in titles)
    {
        words += title.AsSpan().Count(' ') + 1;
    }
    return words;
}

static int StartWith(ReadOnlySpan<string> titles, ReadOnlySpan<char> beginning)
{
    int count = 0;
    foreach (string title in titles)
    {
        count += title.AsSpan().StartsWith(beginning, StringComparison.OrdinalIgnoreCase) ? 1 : 0;
    }
    return count;
}

static int DigitsIn(ReadOnlySpan<char> text)
{
    int count = 0;
    foreach (char c in text)
    {
        count += char.IsAsciiDigit(c) ? 1 : 0;
    }
    return count;
}

static void Compare(string name, Func<int> first, Func<int> second)
{
    var (a, before) = Measure(first);
    var (b, after) = Measure(second);
    Console.WriteLine($"{name,-20} {a,2} with {before,4} bytes, {b,2} with {after} bytes");
}

static (int Result, long Bytes) Measure(Func<int> work)
{
    work();                                                    // the first call prepares things
    long before = GC.GetAllocatedBytesForCurrentThread();
    int result = work();
    return (result, GC.GetAllocatedBytesForCurrentThread() - before);
}
