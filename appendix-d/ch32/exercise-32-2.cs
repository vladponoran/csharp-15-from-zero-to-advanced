// Exercise 32.2: counting, grouping and looking up the words of a text
string text = """
    Listen, the silent night was a stone in the garden. Enlist the stars, said the night,
    and the garden will listen; a stone is silent, and inlets are tinsel in the dark.
    """;
string[] words = text
    .Split([' ', '\n', '\r', ',', '.', ';'], StringSplitOptions.RemoveEmptyEntries)
    .Select(w => w.ToLowerInvariant())
    .ToArray();

// (a) The five most frequent words: CountBy, then the largest count first and equal counts by word
var top = words.CountBy(w => w)
               .OrderByDescending(p => p.Value)
               .ThenBy(p => p.Key, StringComparer.Ordinal)
               .Take(5);
Console.WriteLine($"top 5: {string.Join(", ", top.Select(p => $"{p.Key} {p.Value}"))}");

// (b) The distinct words by first letter, in query syntax, only letters with at least three words
var byLetter =
    from w in words.Distinct()
    group w by w[0] into g
    where g.Count() >= 3
    orderby g.Key
    select $"{g.Key}: {string.Join(" ", g.Order(StringComparer.Ordinal))}";
Console.WriteLine(string.Join(" | ", byLetter));

// (c) Anagrams: the key of a word is its letters in order, so anagrams share a key
ILookup<string, string> anagrams = words.Distinct().ToLookup(w => string.Concat(w.Order()));
foreach (IGrouping<string, string> group in anagrams.Where(g => g.Count() > 1))
{
    Console.WriteLine($"anagrams of '{group.Key}': {string.Join(", ", group)}");
}
Console.WriteLine($"anagrams of 'night': {string.Join(", ", anagrams[string.Concat("night".Order())])}");
Console.WriteLine($"anagrams of 'moon':  {anagrams[string.Concat("moon".Order())].Count()} words");

// (d) GroupBy runs again for every enumeration; the lookup was built once
int keyCalls = 0;
var grouped = words.GroupBy(w => { keyCalls++; return w.Length; });
int groups = grouped.Count() + grouped.Count();
Console.WriteLine($"GroupBy enumerated twice: {groups / 2} groups, {keyCalls} key computations for {words.Length} words");
keyCalls = 0;
ILookup<int, string> byLength = words.ToLookup(w => { keyCalls++; return w.Length; });
groups = byLength.Count + byLength.Count;
Console.WriteLine($"ToLookup read twice:      {groups / 2} groups, {keyCalls} key computations");
