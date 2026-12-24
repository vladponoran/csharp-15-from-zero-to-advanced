// Exercise 29.3: composing functions and remembering results
Func<int, int> addOne = x => x + 1;
Func<int, int> twice = x => x * 2;
Func<int, string> show = x => $"<{x}>";

Func<int, int> addThenDouble = Functions.Compose(addOne, twice);
Func<int, int> doubleThenAdd = Functions.Compose(twice, addOne);
Func<int, string> all = Functions.Compose(Functions.Compose(addOne, twice), show);
Console.WriteLine($"addThenDouble(5) = {addThenDouble(5)}, doubleThenAdd(5) = {doubleThenAdd(5)}, all(5) = {all(5)}");

int slowCalls = 0;
Func<int, long> slowSquare = n => { slowCalls++; return (long)n * n; };
Func<int, long> fastSquare = Functions.Memoize(slowSquare);
long sum = fastSquare(4) + fastSquare(4) + fastSquare(5) + fastSquare(4);
Console.WriteLine($"sum = {sum}, the slow function ran {slowCalls} times");

// A recursive lambda must refer to a variable, which must exist before the lambda is created.
int fibCalls = 0;
Func<int, long> fib = null!;
fib = Functions.Memoize<int, long>(n => { fibCalls++; return n < 2 ? n : fib(n - 1) + fib(n - 2); });
Console.WriteLine($"fib(90) = {fib(90)}, computed with {fibCalls} calls");

static class Functions
{
    public static Func<T, TResult> Compose<T, TMiddle, TResult>(Func<T, TMiddle> first, Func<TMiddle, TResult> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return x => second(first(x));
    }

    public static Func<T, TResult> Memoize<T, TResult>(Func<T, TResult> function) where T : notnull
    {
        var known = new Dictionary<T, TResult>();         // captured: one cache per memoized function
        return x =>
        {
            if (!known.TryGetValue(x, out TResult? result))
            {
                result = function(x);
                known[x] = result;
            }
            return result;
        };
    }
}
