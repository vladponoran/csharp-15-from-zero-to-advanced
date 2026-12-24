// Listing 51.17: seven answers that depend on how the program was published
using System.Diagnostics;
using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Show("JIT compiler", () => RuntimeFeature.IsDynamicCodeCompiled ? "yes" : "no");
Show("location of the assembly", () => typeof(Book).Assembly.Location is { Length: > 0 } path ? Path.GetFileName(path) : "an empty text");
Show("comparisons in OrderBy().First()", () =>
{
    var counter = new CountingComparer();
    int[] numbers = [.. Enumerable.Range(0, 1_000).Select(i => i * 7919 % 1_000)];
    _ = numbers.OrderBy(n => n, counter).First();
    return counter.Calls < 2_000 ? "about 1,000, the smallest one is enough" : "about 10,000, everything is sorted";
});
Show("a compiled expression", () =>
{
    Expression<Func<int, int>> formula = x => x * 3 + 1;
    Func<int, int> compiled = formula.Compile(), direct = x => x * 3 + 1;
    return Time(compiled) / Time(direct) > 8 ? "much slower than a lambda" : "similar to a lambda";
});
Show("RegexOptions.Compiled", () =>
{
    string text = string.Concat(Enumerable.Repeat("lend dune to Ana; ", 500));
    Regex normal = new("[a-z]+ to ([A-Z][a-z]+)"), compiled = new("[a-z]+ to ([A-Z][a-z]+)", RegexOptions.Compiled);
    double first = double.MaxValue, second = double.MaxValue;
    for (int i = 0; i < 10; i++)                                               // by turns, so that a disturbance hits both of them
    {
        first = Math.Min(first, TimeOf(() => normal.Count(text), 40));
        second = Math.Min(second, TimeOf(() => compiled.Count(text), 40));
    }
    return first / second > 1.5 ? "faster" : "no difference";
});
Show("a method made at run time", () =>
{
    var method = new DynamicMethod("Answer", typeof(int), []);
    ILGenerator il = method.GetILGenerator();
    il.Emit(OpCodes.Ldc_I4, 42);
    il.Emit(OpCodes.Ret);
    return $"{method.Invoke(null, null)}";
});
Show("loading an assembly", () => Assembly.LoadFrom(typeof(Enumerable).Assembly.Location).GetName().Name);

static double Time(Func<int, int> f) => TimeOf(() => f(5), 2_000_000);

static double TimeOf<T>(Func<T> work, int times)
{
    double best = double.MaxValue;
    for (int round = 0; round < 5; round++)
    {
        long start = Stopwatch.GetTimestamp();
        for (int i = 0; i < times; i++)
        {
            _ = work();
        }
        best = Math.Min(best, Stopwatch.GetElapsedTime(start).TotalMilliseconds);
    }
    return best;
}

static void Show(string what, Func<string?> question)
{
    string? answer;
    try
    {
        answer = question();
    }
    catch (Exception e)
    {
        answer = e.GetType().Name;
    }
    Console.WriteLine($"{what,-34} {answer}");
}

record Book(string Title);

class CountingComparer : IComparer<int>
{
    public int Calls { get; private set; }
    public int Compare(int x, int y) { Calls++; return x.CompareTo(y); }
}
