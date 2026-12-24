// Listing 31.3: Where, Select, Take and TakeWhile written by hand, and found before LINQ's
int[] numbers = [5, 12, 8, 21, 3, 16];

// Our Where and Select are declared in the global namespace, like this code, so they win over System.Linq.
Console.WriteLine($"ours:      {string.Join(" ", numbers.Where(n => n > 4).Select(n => n * 10))}");
Console.WriteLine($"LINQ's:    {string.Join(" ", Enumerable.Select(Enumerable.Where(numbers, n => n > 4), n => n * 10))}");

// Query syntax is translated into calls of methods named Where and Select: ours again.
var query = from n in numbers where n % 2 == 0 select -n;
Console.WriteLine($"query:     {string.Join(" ", query)}");

// Take and TakeWhile stop reading: they work on an endless sequence.
Console.WriteLine($"Take(4):   {string.Join(" ", Naturals().Take(4))}");
Console.WriteLine($"TakeWhile: {string.Join(" ", Naturals().Select(n => n * n).TakeWhile(n => n < 50))}");

static IEnumerable<int> Naturals()
{
    for (int n = 1; ; n++)
    {
        yield return n;
    }
}

static class MiniLinq
{
    extension<T>(IEnumerable<T> source)
    {
        public IEnumerable<T> Where(Func<T, bool> predicate)
        {
            Console.Write("[our Where] ");
            foreach (T item in source)
            {
                if (predicate(item))
                {
                    yield return item;
                }
            }
        }

        public IEnumerable<TResult> Select<TResult>(Func<T, TResult> selector)
        {
            Console.Write("[our Select] ");
            foreach (T item in source)
            {
                yield return selector(item);
            }
        }

        public IEnumerable<T> Take(int count)
        {
            if (count <= 0)
            {
                yield break;
            }
            foreach (T item in source)
            {
                yield return item;
                if (--count == 0)
                {
                    yield break;
                }
            }
        }

        public IEnumerable<T> TakeWhile(Func<T, bool> predicate)
        {
            foreach (T item in source)
            {
                if (!predicate(item))
                {
                    yield break;
                }
                yield return item;
            }
        }
    }
}
