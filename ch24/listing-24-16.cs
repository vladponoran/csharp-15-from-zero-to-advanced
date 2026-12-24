// Listing 24.16: how the compiler infers type arguments
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int? noYear = null;
Show.Pick(1, 2);                                   // int and int
Show.Pick(1, 2.5);                                 // int and double: double
Show.Pick(1L, 2);                                  // long and int: long
Show.Pick(noYear, 3);                              // int? and int: int?
Show.Pick("Dune", null);                           // string and null: string
Show.Pick<object>(1, "Dune");                      // no common type: given explicitly
Show.Pick<double>(1, 2);                           // explicit: both converted to double

Show.FirstOf(new[] { 'a', 'b' });                  // T[] matched against char[]
Show.Both(new Pair<string, int>("Dune", 1965));    // Pair<T1, T2> matched against Pair<string, int>

Show.Both(Pair.Create("Emma", 1815));              // a factory method: inference does the work
Pair<string, int> walden = new("Walden", 1854);    // target-typed new: the type comes from the variable
Show.Both(walden);

record Pair<T1, T2>(T1 First, T2 Second);

static class Pair                                  // arity 0: coexists with Pair<T1, T2>
{
    public static Pair<T1, T2> Create<T1, T2>(T1 first, T2 second) => new(first, second);
}

static class Show
{
    public static void Pick<T>(T first, T second) =>
        Console.WriteLine($"Pick<{typeof(T).Name}>({first?.ToString() ?? "null"}, {second?.ToString() ?? "null"})");

    public static void FirstOf<T>(T[] items) =>
        Console.WriteLine($"FirstOf<{typeof(T).Name}>: {items[0]}");

    public static void Both<T1, T2>(Pair<T1, T2> pair) =>
        Console.WriteLine($"Both<{typeof(T1).Name}, {typeof(T2).Name}>: {pair.First}, {pair.Second}");
}
