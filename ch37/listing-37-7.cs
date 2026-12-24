// Listing 37.7: the class that the compiler generates for an async method
#:property PublishAot=false
using System.Reflection;
using System.Runtime.CompilerServices;

const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;

MethodInfo method = typeof(Catalog).GetMethod("DescribeAsync")!;
Type machine = method.GetCustomAttribute<AsyncStateMachineAttribute>()!.StateMachineType;
Console.WriteLine($"DescribeAsync is implemented by {machine.Name}");
Console.WriteLine($"  kind:       {(machine.IsValueType ? "struct" : "class")}, nested in {machine.DeclaringType!.Name}");
Console.WriteLine($"  implements: {string.Join(", ", machine.GetInterfaces().Select(i => i.Name))}");
Console.WriteLine("  fields:");
foreach (FieldInfo field in machine.GetFields(All))
{
    Console.WriteLine($"    {field.FieldType.Name,-24} {field.Name}");
}
Console.WriteLine("  methods:");
foreach (MethodInfo m in machine.GetMethods(All))
{
    Console.WriteLine($"    {m.Name}");
}
Console.WriteLine(await Catalog.DescribeAsync("Dune"));

static class Catalog
{
    public static async Task<string> DescribeAsync(string title)
    {
        int pages = await PagesAsync(title);
        string label = $"{title}, {pages} pages";
        await Task.Delay(10);
        return label.ToUpperInvariant();
    }

    static async Task<int> PagesAsync(string title)
    {
        await Task.Delay(10);
        return title.Length * 103;
    }
}
