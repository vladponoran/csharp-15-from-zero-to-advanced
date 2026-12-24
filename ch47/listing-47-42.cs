// Listing 47.42: the same tasks without reflection
string[] titles = ["Dune", "Emma", "Kim", "Solaris"];

// 1. Instead of searching for classes: a list in one place
Dictionary<string, Func<IReport>> reports = new()
{
    ["count"] = () => new Counter(),
    ["longest"] = () => new Longest(),
};
foreach ((string name, Func<IReport> create) in reports)
{
    Console.WriteLine($"{name,-8} {create().Write(titles)}");
}

// 2. Instead of asking a type for its properties: the type says it itself, as an obligation from an interface
Console.WriteLine(ToLines<Book>([new("Dune", 1965), new("Emma", 1815)]));
Console.WriteLine(ToLines<Reader>([new(1, "Ana")]));

// 3. Instead of a method found by its name: a delegate
Func<Book, object> column = book => book.Year;
Console.WriteLine(column(new Book("Dune", 1965)));

static string ToLines<T>(IEnumerable<T> items) where T : IRow =>
    string.Join('\n', [string.Join(';', T.Columns), .. items.Select(item => string.Join(';', item.Fields))]);

interface IRow
{
    static abstract string[] Columns { get; }
    object[] Fields { get; }
}

record Book(string Title, int Year) : IRow
{
    public static string[] Columns => ["title", "year"];
    public object[] Fields => [Title, Year];
}

record Reader(int Id, string Name) : IRow
{
    public static string[] Columns => ["id", "name"];
    public object[] Fields => [Id, Name];
}

interface IReport { string Write(string[] titles); }
class Counter : IReport { public string Write(string[] titles) => $"{titles.Length} titles"; }
class Longest : IReport { public string Write(string[] titles) => titles.MaxBy(title => title.Length)!; }
