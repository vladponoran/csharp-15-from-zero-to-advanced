// Listing 32.5: Aggregate, LINQ's fold, in its three overloads
using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
int[] numbers = [1, 2, 3, 4];

// 1. Without a seed: the first item is the starting value, and the function combines from the left
Console.WriteLine($"sum:        {numbers.Aggregate((total, n) => total + n)}");
Console.WriteLine($"difference: {numbers.Aggregate((total, n) => total - n)}");
Console.WriteLine($"the order:  {numbers.Select(n => n.ToString()).Aggregate((acc, n) => $"({acc} - {n})")}");

// 2. With a seed: the accumulated value may have another type than the items
string[] titles = ["Dune", "Emma", "Neuromancer", "Kim", "Persuasion"];
string longest = titles.Aggregate((best, t) => t.Length > best.Length ? t : best);
int letters = titles.Aggregate(0, (count, t) => count + t.Length);
Console.WriteLine($"longest title: {longest}, letters in all titles: {letters}");

// One pass that computes several results at once, carried in a tuple
var stats = numbers.Aggregate(
    (Count: 0, Sum: 0, Min: int.MaxValue, Max: int.MinValue),
    (s, n) => (s.Count + 1, s.Sum + n, Math.Min(s.Min, n), Math.Max(s.Max, n)));
Console.WriteLine($"one pass: {stats}");

// 3. With a seed and a result selector, which turns the final accumulated value into the result
string initials = titles.Aggregate(new StringBuilder(), (sb, t) => sb.Append(t[0]), sb => sb.ToString());
Console.WriteLine($"initials: {initials}");

// Sum has no overload for Money; Aggregate adds any type that has a +
Money[] fines = [new(0.50m), new(2.25m), new(1.75m)];
Money total = fines.Aggregate(Money.Zero, (sum, fine) => sum + fine);
Console.WriteLine($"total fines: {total}");

// Empty sequences: without a seed there is nothing to start from; with a seed, the seed is the result
Money[] noFines = [];
Console.WriteLine($"no fines, with a seed: {noFines.Aggregate(Money.Zero, (sum, fine) => sum + fine)}");
try
{
    Console.WriteLine(noFines.Aggregate((sum, fine) => sum + fine));
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"no fines, without a seed: {e.Message}");
}

// A fold of functions: the identity as the seed, composition as the step (ComposeAll of section 30.3)
Func<int, int>[] steps = [x => x + 1, x => x * 10, x => x - 3];
Func<int, int> pipeline = steps.Aggregate((Func<int, int>)(x => x), (f, g) => x => g(f(x)));
Console.WriteLine($"pipeline(4) = {pipeline(4)}");

readonly record struct Money(decimal Amount)
{
    public static Money Zero => new(0m);
    public static Money operator +(Money left, Money right) => new(left.Amount + right.Amount);
    public override string ToString() => $"EUR {Amount:0.00}";
}
