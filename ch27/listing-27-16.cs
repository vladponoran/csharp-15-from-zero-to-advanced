// Listing 27.16: one interface, three behaviors: IList<T> on a list, an array and an immutable array
using System.Collections;
using System.Collections.Immutable;

Try("List<string>", new List<string> { "Dune", "Emma" });
Try("string[]", new string[] { "Dune", "Emma" });
Try("ImmutableArray<string>", ImmutableArray.Create("Dune", "Emma"));

IList old = new List<int> { 1965 };                        // the non-generic IList: elements are objects
try
{
    old.Add("Dune");                                        // compiles: Add takes an object
}
catch (ArgumentException e)
{
    Console.WriteLine($"IList.Add(\"Dune\") on a List<int>: {e.GetType().Name}");
    Console.WriteLine($"  {e.Message}");
}

static void Try(string name, IList<string> list)
{
    var array = (IList)list;
    Console.WriteLine($"{name}: IsReadOnly {list.IsReadOnly}, IsFixedSize {array.IsFixedSize}");
    Attempt("  set [0]", list, true);
    Attempt("  Add    ", list, false);
    Console.WriteLine($"  now: {string.Join(", ", list)}");
}

static void Attempt(string what, IList<string> list, bool set)
{
    try
    {
        if (set)
        {
            list[0] = "Dune Messiah";
        }
        else
        {
            list.Add("Walden");
        }
        Console.WriteLine($"{what}: done");
    }
    catch (NotSupportedException e)
    {
        Console.WriteLine($"{what}: {e.GetType().Name}: {e.Message}");
    }
}
