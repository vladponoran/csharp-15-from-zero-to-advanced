// Exercise 28.4: an endless sequence of primes, and finite Collatz sequences
Console.WriteLine($"first 15 primes: {string.Join(" ", Sequences.TakeFirst(Sequences.Primes(), 15))}");

foreach (int p in Sequences.Primes())
{
    if (p > 100)
    {
        Console.WriteLine($"first prime above 100: {p}");
        break;
    }
}

Console.WriteLine($"Collatz(6):  {string.Join(" ", Sequences.Collatz(6))}");
Console.WriteLine($"Collatz(1):  {string.Join(" ", Sequences.Collatz(1))}");

int best = 1, bestLength = 0;
for (int start = 1; start < 30; start++)
{
    int length = 0;
    foreach (long value in Sequences.Collatz(start)) length++;
    if (length > bestLength)
    {
        (best, bestLength) = (start, length);
    }
}
Console.WriteLine($"longest below 30: Collatz({best}) has {bestLength} numbers");

static class Sequences
{
    public static IEnumerable<int> Primes()
    {
        var found = new List<int>();
        for (int candidate = 2; ; candidate++)
        {
            bool isPrime = true;
            foreach (int p in found)
            {
                if (p * p > candidate) break;            // no divisor above the square root
                if (candidate % p == 0)
                {
                    isPrime = false;
                    break;
                }
            }
            if (isPrime)
            {
                found.Add(candidate);
                yield return candidate;
            }
        }
    }

    public static IEnumerable<long> Collatz(long start)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(start);
        return Walk(start);

        static IEnumerable<long> Walk(long n)
        {
            yield return n;
            while (n != 1)
            {
                n = n % 2 == 0 ? n / 2 : checked(3 * n + 1);
                yield return n;
            }
        }
    }

    public static IEnumerable<T> TakeFirst<T>(IEnumerable<T> source, int count)
    {
        if (count <= 0) yield break;
        foreach (T item in source)
        {
            yield return item;
            if (--count == 0) yield break;
        }
    }
}
