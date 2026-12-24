// Listing 25.3: class?, notnull, and a switch without a null arm
var strict = new Shelf<string>();
var relaxed = new Labels<string?>();
relaxed.Add(null);                                     // allowed: class? accepts string?
var warned = new Shelf<string?>();                     // warning CS8634: class wants a non-nullable type

Console.WriteLine($"labels: {relaxed.Count}, shelf: {strict.Count}, {warned.Count}");
Console.WriteLine(Describe(ParseYear("1965")));
Console.WriteLine(Describe(ParseYear("19x5")));
Console.WriteLine(Describe(Lookup("Dune")));            // warning CS8714: string? is not notnull

Result<int> nothing = default;                          // a union that holds no case at all
try
{
    Console.WriteLine(Describe(nothing));
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message.ReplaceLineEndings(" ")}");
}

static Result<int> ParseYear(string text) =>
    int.TryParse(text, out int year) ? year : new Problem($"'{text}' is not a year");

static Result<string?> Lookup(string title) => title == "Dune" ? "Herbert" : null;

static string Describe<T>(Result<T> result) where T : notnull => result switch
{
    T value => $"{typeof(T).Name}: {value}",            // no null arm, and no warning CS8655
    Problem problem => $"problem: {problem.Message}",
};

class Shelf<T> where T : class
{
    public int Count { get; private set; }
    public void Add(T item) => Count++;
}

class Labels<T> where T : class?
{
    public int Count { get; private set; }
    public void Add(T item) => Count++;
}

record Problem(string Message);

union Result<T>(T, Problem);
