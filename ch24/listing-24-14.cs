// Listing 24.14: one generic union instead of one union per result type
Console.WriteLine(ShowYear(ParseYear("1965")));
Console.WriteLine(ShowYear(ParseYear("19x5")));
Console.WriteLine(ShowTitle(FindTitle("978-0441013593")));
Console.WriteLine(ShowTitle(FindTitle("000")));

static Result<int> ParseYear(string text) =>
    int.TryParse(text, out int year) ? year : new Problem($"'{text}' is not a year");

static Result<string> FindTitle(string isbn) =>
    isbn == "978-0441013593" ? "Dune" : new Problem($"no book with ISBN {isbn}");

static string ShowYear(Result<int> result) => result switch
{
    int year => $"year {year}",
    Problem problem => $"problem: {problem.Message}",
};

static string ShowTitle(Result<string> result) => result switch
{
    string title => $"title {title}",
    Problem problem => $"problem: {problem.Message}",
};

record Problem(string Message);

union Result<T>(T, Problem);
