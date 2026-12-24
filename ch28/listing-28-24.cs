// Listing 28.24: a pipeline of iterators, one element at a time
IEnumerable<int> pipeline = Numbers.From(1)
    .Show("source")
    .Evens()
    .Show("  evens")
    .Squares()
    .Show("    squares")
    .TakeFirst(3);
Console.WriteLine("the pipeline is built; nothing has run");

foreach (int value in pipeline)
{
    Console.WriteLine($"      => {value}");
}

static class Numbers
{
    public static IEnumerable<int> From(int start)
    {
        for (int n = start; ; n++)                           // infinite
        {
            yield return n;
        }
    }
}

static class Pipeline
{
    extension(IEnumerable<int> source)
    {
        public IEnumerable<int> Evens()
        {
            foreach (int n in source)
            {
                if (n % 2 == 0) yield return n;
            }
        }

        public IEnumerable<int> Squares()
        {
            foreach (int n in source)
            {
                yield return n * n;
            }
        }
    }

    extension<T>(IEnumerable<T> source)
    {
        public IEnumerable<T> Show(string label)
        {
            foreach (T item in source)
            {
                Console.WriteLine($"{label}: {item}");
                yield return item;
            }
        }

        public IEnumerable<T> TakeFirst(int count)
        {
            if (count <= 0) yield break;
            foreach (T item in source)
            {
                yield return item;
                if (--count == 0) yield break;
            }
        }
    }
}
