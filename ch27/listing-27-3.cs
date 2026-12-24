// Listing 27.3: what the compiler refuses in collection expression arguments
List<int> a = [1965, with(capacity: 10)];                       // with(...) must come first
int[] b = [with(), 1965];                                       // arrays take no arguments
IReadOnlyList<int> c = [with(capacity: 10), 1965];              // read-only interfaces: only with()
List<int> d = [with(size: 10)];                                 // no constructor has a parameter 'size'
HashSet<string> e = [with(null)];                               // two constructors accept null
dynamic capacity = 10;
List<int> f = [with(capacity)];                                 // no dynamic arguments
Stack<int> g = [1965, 1854];                                    // Stack<T> has no Add method
Dictionary<string, int> h = [new KeyValuePair<string, int>("Dune", 1965)];   // no elements for a dictionary
IDictionary<string, int> i = [];                                // not a target type in C# 15
Shelf j = [];                                                   // Shelf has no parameterless constructor
Shelf k = [with(size: 3), "Dune"];                              // fine: with(...) calls Shelf(int)

class Shelf(int size) : System.Collections.IEnumerable
{
    private readonly List<string> titles = new(size);
    public void Add(string title) => titles.Add(title);
    public System.Collections.IEnumerator GetEnumerator() => titles.GetEnumerator();
}
