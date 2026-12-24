// Listing 30.17: currying and partial application
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

// A function that returns a function: one argument at a time
Func<decimal, Func<decimal, decimal>> withTax = rate => price => Math.Round(price * (1 + rate), 2);
Func<decimal, decimal> romania = withTax(0.21m);                 // the rate is fixed, the price is not
Func<decimal, decimal> books = withTax(0.11m);
Console.WriteLine($"100 with 21%: {romania(100m)}, with 11%: {books(100m)}, directly: {withTax(0.05m)(100m)}");

// Partial application of an ordinary two-parameter function
Func<int, int, int> power = (b, e) => (int)Math.Pow(b, e);
Func<int, int> powerOfTwo = Functions.Partial(power, 2);         // base fixed to 2
Func<int, int, int> flipped = power.Flip();
Func<int, int> square = Functions.Partial(flipped, 2);           // exponent fixed to 2
Console.WriteLine($"2^10 = {powerOfTwo(10)}, 9^2 = {square(9)}");

// Curry and uncurry convert between the two shapes
Func<int, Func<int, int>> curried = power.Curry();
Func<int, int, int> back = curried.Uncurry();
Console.WriteLine($"curried(3)(4) = {curried(3)(4)}, back(3, 4) = {back(3, 4)}");

// Method groups with overloads need help: the type arguments cannot be inferred from Math.Max
Func<int, int> atLeastTen = Functions.Partial<int, int, int>(Math.Max, 10);
Console.WriteLine($"at least ten: {atLeastTen(3)}, {atLeastTen(42)}");

static class Functions
{
    public static Func<T2, TResult> Partial<T1, T2, TResult>(Func<T1, T2, TResult> function, T1 first) =>
        second => function(first, second);

    extension<T1, T2, TResult>(Func<T1, T2, TResult> function)
    {
        public Func<T1, Func<T2, TResult>> Curry() => a => b => function(a, b);
        public Func<T2, T1, TResult> Flip() => (b, a) => function(a, b);
    }

    extension<T1, T2, TResult>(Func<T1, Func<T2, TResult>> curried)
    {
        public Func<T1, T2, TResult> Uncurry() => (a, b) => curried(a)(b);
    }
}
