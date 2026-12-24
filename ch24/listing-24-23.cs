// Listing 24.23: one generic method for every Result<T>
Console.WriteLine(Describe(ParseYear("1965")));
Console.WriteLine(Describe(ParseYear("19x5")));
Console.WriteLine(Describe(FindTitle("978-0441013593")));
Console.WriteLine(Describe(FindTitle("000")));
Console.WriteLine(ValueOr(ParseYear("19x5"), 0));

static Result<int> ParseYear(string text) =>
    int.TryParse(text, out int year) ? year : new Problem($"'{text}' is not a year");

static Result<string> FindTitle(string isbn) =>
    isbn == "978-0441013593" ? "Dune" : new Problem($"no book with ISBN {isbn}");

static string Describe<T>(Result<T> result) => result switch
{
    T value => $"{typeof(T).Name}: {value}",
    Problem problem => $"problem: {problem.Message}",
};

static T ValueOr<T>(Result<T> result, T fallback) => result switch
{
    T value => value,
    _ => fallback,
};

record Problem(string Message);

union Result<T>(T, Problem);
