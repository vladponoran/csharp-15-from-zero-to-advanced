// Exercise 31.3: operators of our own, with eager argument checks and lazy work
int[] numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];

Console.WriteLine($"Every(3):     {string.Join(" ", numbers.Every(3))}");
Console.WriteLine($"Except evens: {string.Join(" ", numbers.WhereNot(n => n % 2 == 0))}");
var traced = numbers.Tap(n => Console.Write($"<{n}>")).WhereNot(n => n < 8).Every(2);
Console.WriteLine("defined, nothing tapped yet");
Console.WriteLine($" result: {string.Join(" ", traced)}");

// A naive iterator checks its argument only when the query runs; ours check at the call
try
{
    var bad = numbers.NaiveEvery(0);
    Console.WriteLine("NaiveEvery(0): no error at the call");
    Console.WriteLine(string.Join(" ", bad));
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"NaiveEvery(0): {e.GetType().Name} only when enumerated");
}
try
{
    var bad = numbers.Every(0);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Every(0): {e.GetType().Name} at the call, parameter '{e.ParamName}'");
}

static class MoreLinq
{
    extension<T>(IEnumerable<T> source)
    {
        // Every n-th item, starting with the first
        public IEnumerable<T> Every(int step)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step);
            return Iterate(source, step);

            static IEnumerable<T> Iterate(IEnumerable<T> source, int step)
            {
                int index = 0;
                foreach (T item in source)
                {
                    if (index++ % step == 0)
                    {
                        yield return item;
                    }
                }
            }
        }

        public IEnumerable<T> WhereNot(Func<T, bool> predicate)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(predicate);
            return source.Where(item => !predicate(item));
        }

        // Runs an action for each item as it passes, without changing the sequence
        public IEnumerable<T> Tap(Action<T> action)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(action);
            return source.Select(item =>
            {
                action(item);
                return item;
            });
        }

        // The same check inside an iterator runs only at the first MoveNext
        public IEnumerable<T> NaiveEvery(int step)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step);
            int index = 0;
            foreach (T item in source)
            {
                if (index++ % step == 0)
                {
                    yield return item;
                }
            }
        }
    }
}
