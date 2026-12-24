// Listing 30.16: composing functions, and passing a value through a pipeline of functions
Func<string, string> trim = s => s.Trim();
Func<string, string> lower = s => s.ToLowerInvariant();
Func<string, string> singleSpaces = s => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries));
var length = (string s) => s.Length;                             // natural type: Func<string, int>

Func<string, string> normalize = trim.Then(lower).Then(singleSpaces);
Func<string, int> normalizedLength = normalize.Then(length);     // the result type changes along the chain

string input = "   The  LEFT Hand   of Darkness ";
Console.WriteLine($"normalize:        [{normalize(input)}]");
Console.WriteLine($"normalizedLength: {normalizedLength(input)} (the raw text has {input.Length})");

Func<string, string> prefix = s => "ID-" + s;
Console.WriteLine($"lower, then prefix: {lower.Then(prefix)("Ab7")}");          // the order matters
Console.WriteLine($"prefix, then lower: {Functions.Compose(prefix, lower)("Ab7")}");

// The same steps applied to a value, read from left to right
int words = input.Pipe(normalize).Pipe(s => s.Split(' ').Length);
Console.WriteLine($"words: {words}");

// Any number of steps, chosen at run time
Func<string, string>[] steps = [trim, lower, singleSpaces, s => s.Replace(' ', '-')];
Func<string, string> slug = Functions.ComposeAll(steps);
Console.WriteLine($"slug: {slug(input)}");
Console.WriteLine($"no steps: [{Functions.ComposeAll<string>()(input)}]");

static class Functions
{
    public static Func<T, TResult> Compose<T, TMiddle, TResult>(Func<T, TMiddle> first, Func<TMiddle, TResult> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return x => second(first(x));
    }

    public static Func<T, T> Identity<T>() => static x => x;

    public static Func<T, T> ComposeAll<T>(params Func<T, T>[] steps)
    {
        Func<T, T> result = Identity<T>();
        foreach (Func<T, T> step in steps)
        {
            result = Compose(result, step);
        }
        return result;
    }

    extension<T, TResult>(Func<T, TResult> first)
    {
        // f.Then(g) is "first f, then g": the order in which the steps run.
        public Func<T, TNext> Then<TNext>(Func<TResult, TNext> second) => Compose(first, second);
    }

    extension<T>(T value)
    {
        public TResult Pipe<TResult>(Func<T, TResult> function) => function(value);
    }
}
