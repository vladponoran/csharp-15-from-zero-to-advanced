// Listing 47.13: calling methods
using System.Globalization;
using System.Reflection;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var desk = new Desk();
Type type = typeof(Desk);

object? answer = type.GetMethod("Lend")!.Invoke(desk, ["Dune", 14]);
Console.WriteLine($"Lend: {answer}");
Console.WriteLine($"a method without a result gives {type.GetMethod("Close")!.Invoke(desk, null) ?? "null"}");
Console.WriteLine($"a static method needs no object: {type.GetMethod("Fine")!.Invoke(null, [3])}");

// out: the array of arguments takes the new value
object?[] arguments = ["978-0441013593", null];
bool found = (bool)type.GetMethod("TryFind")!.Invoke(desk, arguments)!;
Console.WriteLine($"TryFind: {found}, {arguments[1]}");

// Default values are the business of the compiler. Here, one has to ask for them
MethodInfo renew = type.GetMethod("Renew")!;
Console.WriteLine($"Renew: {renew.Invoke(desk, ["Dune", Type.Missing])}");

// The call finds the method of the object, as every virtual call does
Console.WriteLine($"ToString of object: {typeof(object).GetMethod("ToString")!.Invoke(desk, null)}");

Try("too few arguments", () => renew.Invoke(desk, ["Dune"]));
Try("a wrong type", () => renew.Invoke(desk, ["Dune", "7"]));
Try("a wrong object", () => renew.Invoke("not a desk", ["Dune", 7]));

static void Try(string what, Action action)
{
    try
    {
        action();
    }
    catch (Exception e)
    {
        Console.WriteLine($"{what}: {e.GetType().Name}: {e.Message}");
    }
}

class Desk
{
    public string Lend(string title, int days) => $"{title} for {days} days";
    public void Close() { }
    public static decimal Fine(int days) => days * 0.5m;
    public bool TryFind(string isbn, out string title)
    {
        title = "Dune";
        return isbn == "978-0441013593";
    }
    public string Renew(string title, int days = 7) => $"{title}, {days} days more";
    public override string ToString() => "the desk at the entrance";
}
