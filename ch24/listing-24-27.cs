// Listing 24.27: generic interfaces that the compiler refuses (build only)
IShelf<object> anything = new ArrayShelf<string>();     // CS0266: IShelf<string> is not IShelf<object>
string all = Read.All(new NumberParser(), ["1"]);       // CS0411: IParser<int> or IParser<double>?

interface IShelf<T> { void Add(T item); }
class ArrayShelf<T> : IShelf<T> { public void Add(T item) { } }

interface IParser<T> { T Parse(string text); }
class NumberParser : IParser<int>, IParser<double>
{
    int IParser<int>.Parse(string text) => int.Parse(text);
    double IParser<double>.Parse(string text) => double.Parse(text);
}

static class Read
{
    public static string All<T>(IParser<T> parser, string[] texts) => "";
}
