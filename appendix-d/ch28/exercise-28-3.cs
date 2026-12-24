// Exercise 28.3: a lazy pipeline over the words of a text
string[] lines =
[
    "It was the best of times,",
    "it was the worst of times,",
    "it was the age of wisdom,",
    "it was the age of foolishness,",
    "it was the epoch of belief,",
];
HashSet<string> stopWords = ["it", "was", "the", "of"];

foreach (string word in Text.Lines(lines).Words().Without(stopWords).FirstOccurrences().TakeFirst(4))
{
    Console.WriteLine($"  -> {word}");
}
Console.WriteLine($"lines read: {Text.LinesRead} of {lines.Length}");

static class Text
{
    public static int LinesRead;

    public static IEnumerable<string> Lines(string[] lines)
    {
        foreach (string line in lines)
        {
            LinesRead++;
            Console.WriteLine($"reading line {LinesRead}");
            yield return line;
        }
    }

    extension(IEnumerable<string> source)
    {
        public IEnumerable<string> Words()
        {
            foreach (string line in source)
            {
                foreach (string raw in line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                {
                    yield return raw.Trim(',', '.', ';').ToLowerInvariant();
                }
            }
        }

        public IEnumerable<string> Without(HashSet<string> excluded)
        {
            foreach (string word in source)
            {
                if (!excluded.Contains(word)) yield return word;
            }
        }

        public IEnumerable<string> FirstOccurrences()
        {
            var seen = new HashSet<string>();              // one set per walk, created when the walk starts
            foreach (string word in source)
            {
                if (seen.Add(word)) yield return word;
            }
        }

        public IEnumerable<string> TakeFirst(int count)
        {
            if (count <= 0) yield break;
            foreach (string word in source)
            {
                yield return word;
                if (--count == 0) yield break;
            }
        }
    }
}
