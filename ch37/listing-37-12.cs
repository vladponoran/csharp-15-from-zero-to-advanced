// Listing 37.12: the same kind of method, compiled for runtime async
#:property Features=$(Features);runtime-async=on
#:property PublishAot=false
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

MethodInfo method = typeof(Catalog).GetMethod("DescribeAsync")!;
Console.WriteLine($"implementation flags: {method.MethodImplementationFlags}");
Console.WriteLine($"state machine:        {method.GetCustomAttribute<AsyncStateMachineAttribute>()?.StateMachineType.Name ?? "none"}");
Console.WriteLine(await Catalog.DescribeAsync("Dune"));

static class Catalog
{
    public static async Task<string> DescribeAsync(string title)
    {
        int pages = await PagesAsync(title);
        await Task.Delay(10);
        return $"{title}, {pages} pages";
    }

    static async Task<int> PagesAsync(string title)
    {
        var frames = new StackTrace().GetFrames().Select(f => f.GetMethod()!).Select(m => $"{m.DeclaringType!.Name}.{m.Name}");
        Console.WriteLine($"stack: {string.Join(" <- ", frames)}");
        await Task.Delay(10);
        return title.Length * 103;
    }
}
