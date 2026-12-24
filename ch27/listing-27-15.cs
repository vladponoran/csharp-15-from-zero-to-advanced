// Listing 27.15: which collection implements which interface
using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Collections.ObjectModel;

Console.WriteLine($"{"",-23} IEnum ROColl ROList  Coll  List  ISet ROSet");
Row("int[]", new int[] { 1 });
Row("List<int>", new List<int> { 1 });
Row("ReadOnlyCollection<int>", new List<int> { 1 }.AsReadOnly());
Row("ImmutableArray<int>", ImmutableArray.Create(1));        // boxed into an object here
Row("ImmutableList<int>", ImmutableList.Create(1));
Row("HashSet<int>", new HashSet<int> { 1 });
Row("FrozenSet<int>", FrozenSet.Create(1));
Row("SortedSet<int>", new SortedSet<int> { 1 });
Row("Queue<int>", new Queue<int>([1]));
Row("Stack<int>", new Stack<int>([1]));
Row("LinkedList<int>", new LinkedList<int>([1]));

var map = new Dictionary<string, int> { ["Dune"] = 1965 };
Console.WriteLine($"Dictionary: IDictionary {map is IDictionary<string, int>}, " +
                  $"IReadOnlyDictionary {map is IReadOnlyDictionary<string, int>}, " +
                  $"ICollection<KeyValuePair> {map is ICollection<KeyValuePair<string, int>>}");

static void Row(string name, object collection)
{
    Console.WriteLine($"{name,-23} {Mark(collection is IEnumerable<int>),5} {Mark(collection is IReadOnlyCollection<int>),6} " +
                      $"{Mark(collection is IReadOnlyList<int>),6} {Mark(collection is ICollection<int>),5} " +
                      $"{Mark(collection is IList<int>),5} {Mark(collection is ISet<int>),5} {Mark(collection is IReadOnlySet<int>),5}");
}

static string Mark(bool yes) => yes ? "yes" : "-";
