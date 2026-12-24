// Listing 37.19: an async Main, its exit code, and a task that nobody awaits
using System.Reflection;

class Program
{
    static async Task<int> Main(string[] args)
    {
        MethodInfo entry = Assembly.GetExecutingAssembly().EntryPoint!;
        Console.WriteLine($"entry point: {entry.ReturnType.Name} {entry.Name}");

        Task saved = SaveAsync("loans", 50);
        _ = SaveAsync("history", 500);                         // forgotten
        await saved;
        Console.WriteLine("Main returns 3");
        return 3;
    }

    static async Task SaveAsync(string name, int milliseconds)
    {
        Console.WriteLine($"  saving {name}");
        await Task.Delay(milliseconds);
        Console.WriteLine($"  {name} saved");
    }
}
