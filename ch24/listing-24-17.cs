// Listing 24.17: calls whose type arguments cannot be inferred (build only)
Tools.Pick(1, "Dune");                             // CS0411: int or string?
Tools.Pick(null, null);                            // CS0411: null has no type
string text = Tools.Empty();                       // CS0411: the return type does not count
Tools.Pick<int>(1, "Dune");                        // CS1503: explicit, and "Dune" is not an int
var pair = new Pair("Dune", 1965);                 // CS0305: a constructor does not infer type arguments

record Pair<T1, T2>(T1 First, T2 Second);

static class Tools
{
    public static T Pick<T>(T first, T second) => first;
    public static T Empty<T>() => default!;
}
