// Listing 48.13: what is not compiled does not exist
#:property PublishAot=false
using System.Reflection;

var desk = new Desk();
desk.Lend("Dune");
Console.WriteLine($"methods: {string.Join(", ", Methods().Select(m => m.Name))}");
foreach (MethodInfo method in Methods())
{
    Console.WriteLine($"{method.Name,-6} {method.GetMethodBody()!.GetILAsByteArray()!.Length} bytes of IL");
}

static IEnumerable<MethodInfo> Methods() => typeof(Desk).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

class Desk
{
    public void Lend(string title)
    {
#if DEBUG
        Check();
#endif
        Console.WriteLine($"lent: {title}");
    }

#if DEBUG
    public void Check() => Console.WriteLine("the desk has been checked");
#endif
}
