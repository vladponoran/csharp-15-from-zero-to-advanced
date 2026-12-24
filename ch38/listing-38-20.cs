// Listing 38.20: the class that the compiler generates for an async iterator
#:property PublishAot=false
using System.Reflection;
using System.Runtime.CompilerServices;

const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;

Type machine = typeof(Shop).GetMethod("PagesAsync")!.GetCustomAttribute<AsyncIteratorStateMachineAttribute>()!.StateMachineType;
Console.WriteLine($"PagesAsync is implemented by the {(machine.IsClass ? "class" : "struct")} {machine.Name}");
Console.WriteLine($"  interfaces: {string.Join(", ", machine.GetInterfaces().Select(i => i.Name))}");
foreach (FieldInfo field in machine.GetFields(All))
{
    Console.WriteLine($"  {field.FieldType.Name,-33} {field.Name}");
}

IAsyncEnumerable<string> pages = Shop.PagesAsync(2);
Console.WriteLine($"first enumerator is the sequence itself:  {ReferenceEquals(pages, pages.GetAsyncEnumerator())}");
Console.WriteLine($"second enumerator is the sequence itself: {ReferenceEquals(pages, pages.GetAsyncEnumerator())}");

static class Shop
{
    public static async IAsyncEnumerable<string> PagesAsync(int count, [EnumeratorCancellation] CancellationToken token = default)
    {
        for (int page = 1; page <= count; page++)
        {
            await Task.Delay(10, token);
            yield return $"page {page}";
        }
    }
}
