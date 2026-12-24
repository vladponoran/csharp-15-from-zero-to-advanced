// Listing 30.18: combinators for conditions, and decorators that add behavior to any function
Func<string, bool> isLong = s => s.Length > 6;
Func<string, bool> startsWithS = s => s.StartsWith('S');
Func<string, bool> hasSpace = s => s.Contains(' ');

Func<string, bool> wanted = isLong.And(startsWithS.Or(hasSpace));           // long, and (S... or two words)
Func<string, bool> oneWord = wanted.And(Functions.Not(hasSpace));
string[] titles = ["Solaris", "Dune", "Sense and Sensibility", "Emma", "The Hobbit", "Stardust"];
Console.WriteLine($"{"title",-22}{"wanted",-8}one word");
foreach (string title in titles)
{
    Console.WriteLine($"{title,-22}{wanted(title),-8}{oneWord(title)}");
}

// Decorators: the same function, with something added around every call
Func<int, int> slowSquare = n => n * n;
Func<int, int> logged = Functions.Logged(slowSquare, "square");
Console.WriteLine($"result: {logged(7)}");

int computed = 0;
Func<string> loadCatalog = () =>
{
    computed++;
    return "catalog of 7 books";
};
Func<string> catalog = Functions.Once(loadCatalog);
Console.WriteLine($"{catalog()}; {catalog()}; computed {computed} time(s)");

static class Functions
{
    public static Func<T, bool> Not<T>(Func<T, bool> condition) => x => !condition(x);

    extension<T>(Func<T, bool> first)
    {
        public Func<T, bool> And(Func<T, bool> second) => x => first(x) && second(x);   // short-circuits
        public Func<T, bool> Or(Func<T, bool> second) => x => first(x) || second(x);
    }

    public static Func<T, TResult> Logged<T, TResult>(Func<T, TResult> function, string name) =>
        x =>
        {
            Console.WriteLine($"  -> {name}({x})");
            TResult result = function(x);
            Console.WriteLine($"  <- {name}({x}) = {result}");
            return result;
        };

    public static Func<T> Once<T>(Func<T> function)
    {
        bool done = false;
        T value = default!;
        return () =>
        {
            if (!done)
            {
                value = function();
                done = true;
            }
            return value;
        };
    }
}
