// Listing 47.8: which members are searched
using System.Reflection;

Type type = typeof(Reader);
Show("without flags", type.GetMethods());
Show("Public", type.GetMethods(BindingFlags.Public));
Show("Public | Instance", type.GetMethods(BindingFlags.Public | BindingFlags.Instance));
Show("... | DeclaredOnly", type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly));
Show("NonPublic | Instance", type.GetMethods(BindingFlags.NonPublic | BindingFlags.Instance));
Show("Public | Static", type.GetMethods(BindingFlags.Public | BindingFlags.Static));
Show("... | FlattenHierarchy", type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy));

Console.WriteLine($"a wrong name: {type.GetMethod("borrow")?.Name ?? "null"}");
Console.WriteLine($"with IgnoreCase: {type.GetMethod("borrow", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)}");
try
{
    Console.WriteLine(type.GetMethod("Return"));
}
catch (AmbiguousMatchException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
Console.WriteLine($"with the types of the parameters: {type.GetMethod("Return", [typeof(string), typeof(DateOnly)])}");

static void Show(string flags, MethodInfo[] methods) =>
    Console.WriteLine($"{flags,-24} {(methods.Length == 0 ? "nothing" : string.Join(", ", methods.Select(m => m.Name)))}");

class Person
{
    public void Greet() { }
    protected void Rename() { }
    private void Forget() { }
    public static Person Create() => new();
}

class Reader : Person
{
    public void Borrow(string title) { }
    public void Return(string title) { }
    public void Return(string title, DateOnly day) { }
    private void Pay() { }
    public static int Count() => 0;
}
