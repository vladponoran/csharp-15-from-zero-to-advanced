// Listing 30.19: folding a sequence into one value, and unfolding a value into a sequence
string[] words = ["functions", "are", "values", "in", "csharp"];

int letters = words.Fold(0, (total, w) => total + w.Length);
string longest = words.Fold("", (best, w) => w.Length > best.Length ? w : best);
string initials = words.Fold("", (text, w) => text + char.ToUpperInvariant(w[0]));
Console.WriteLine($"letters: {letters}, longest: {longest}, initials: {initials}");

// Folding a list of functions with composition gives one function
Func<int, int>[] steps = [x => x + 1, x => x * 10, x => x - 3];
Func<int, int> all = steps.Fold<Func<int, int>, Func<int, int>>(static x => x, (f, g) => x => g(f(x)));
Console.WriteLine($"((4 + 1) * 10) - 3 = {all(4)}");

// Unfolding: a seed and a rule produce an endless sequence; While ends it
IEnumerable<int> collatz = Sequences.Iterate(27, n => n % 2 == 0 ? n / 2 : 3 * n + 1).While(n => n != 1);
int stepsTo1 = collatz.Fold(0, (count, _) => count + 1);
int highest = collatz.Fold(0, Math.Max);
Console.WriteLine($"Collatz from 27: {stepsTo1} steps before 1, highest value {highest}");
Console.WriteLine($"powers of 2 below 1000: {string.Join(" ", Sequences.Iterate(1, n => n * 2).While(n => n < 1000))}");

static class Sequences
{
    extension<T>(IEnumerable<T> source)
    {
        // Combines the items one by one, starting from seed: (((seed op a) op b) op c)
        public TAccumulate Fold<TAccumulate>(TAccumulate seed, Func<TAccumulate, T, TAccumulate> combine)
        {
            TAccumulate result = seed;
            foreach (T item in source)
            {
                result = combine(result, item);
            }
            return result;
        }

        public IEnumerable<T> While(Func<T, bool> condition)
        {
            foreach (T item in source)
            {
                if (!condition(item))
                {
                    yield break;
                }
                yield return item;
            }
        }
    }

    public static IEnumerable<T> Iterate<T>(T seed, Func<T, T> next)
    {
        for (T value = seed; ; value = next(value))
        {
            yield return value;
        }
    }
}
