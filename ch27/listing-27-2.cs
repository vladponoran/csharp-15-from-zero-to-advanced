// Listing 27.2: interface targets, and the order of evaluation
IList<string> list = [with(capacity: 32), "Dune"];            // a List<string> with capacity 32
ICollection<string> collection = [with(), "Dune"];            // a List<string>, created with List<T>()
IReadOnlyList<string> readOnly = [with(), "Dune", "Emma"];    // only an empty with() is allowed
IEnumerable<string> one = ["Dune"];
IEnumerable<string> none = [];

Show("IList", list);
Show("ICollection", collection);
Show("IReadOnlyList", readOnly);
Show("IEnumerable (1)", one);
Show("IEnumerable (0)", none);
Console.WriteLine($"capacity of the IList: {((List<string>)list).Capacity}");

Console.WriteLine("order of evaluation, without a spread:");
List<int> early = [with(capacity: Log("argument", 4)), Log("first element", 1965), Log("second element", 1854)];
Console.WriteLine("order of evaluation, with a spread:");
List<int> years = [with(capacity: Log("argument", 8)), Log("first element", 1965), .. Spread(), Log("last element", 1854)];
Console.WriteLine($"years: {string.Join(", ", years)}, Capacity {years.Capacity}");

static void Show(string label, IEnumerable<string> value) =>
    Console.WriteLine($"{label,-16} -> {value.GetType().Name}");

static int Log(string what, int value)
{
    Console.WriteLine($"  {what}");
    return value;
}

static int[] Spread()
{
    Console.WriteLine("  spread");
    return [1815, 1817];
}
