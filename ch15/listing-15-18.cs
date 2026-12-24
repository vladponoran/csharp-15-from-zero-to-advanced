// Listing 15.18: a module initializer runs before the first line of the program
using System.Runtime.CompilerServices;

Console.WriteLine($"first line of the program, started at step {Startup.Step}");

static class Startup
{
    public static int Step { get; private set; }

    [ModuleInitializer]                             // called by the runtime when the assembly loads
    internal static void Initialize()
    {
        Step++;
        Console.WriteLine("module initializer");
    }

    static Startup()
    {
        Console.WriteLine("static constructor of Startup");
    }
}
