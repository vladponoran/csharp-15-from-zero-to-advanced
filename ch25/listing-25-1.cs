// Listing 25.1: the class constraint
string[] titles = ["Dune", "Emma", "Walden"];
string[] none = [];
string typed = new string(['E', 'm', 'm', 'a']);    // equal text, but a separate string object

Console.WriteLine($"first title:    {Refs.FirstOrNull(titles) ?? "(none)"}");
Console.WriteLine($"first of none:  {Refs.FirstOrNull(none) ?? "(none)"}");
Console.WriteLine($"as string:      {Refs.AsOrNull<string>("Dune") ?? "(none)"}");
Console.WriteLine($"as string:      {Refs.AsOrNull<string>(1965) ?? "(none)"}");
Console.WriteLine($"same text:      {typed == titles[1]}");
Console.WriteLine($"Same (==):      {Refs.Same(typed, titles[1])}");
Console.WriteLine($"Equal:          {Refs.Equal(typed, titles[1])}");

static class Refs
{
    public static T? FirstOrNull<T>(T[] items) where T : class =>
        items.Length > 0 ? items[0] : null;               // null is allowed: T is a reference type

    public static T? AsOrNull<T>(object value) where T : class =>
        value as T;                                       // as needs a reference type (or a nullable one)

    public static bool Same<T>(T first, T second) where T : class =>
        first == second;                                  // compiles, but compares references

    public static bool Equal<T>(T first, T second) where T : class =>
        EqualityComparer<T>.Default.Equals(first, second);
}
