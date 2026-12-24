// Listing 15.8: sharing code between the top-level statements and classes
Log.Write("start");                                 // a static class, usable from everywhere
Worker worker = new Worker();
worker.Run();
Log.Write($"runs so far: {runs}");                  // a static field of Program, by its simple name
Console.WriteLine($"lines written: {Log.Lines}");

static class Log
{
    public static int Lines { get; private set; }

    public static void Write(string message)
    {
        Lines++;
        Console.WriteLine($"{Lines}: {message}");
    }
}

class Worker
{
    public void Run()
    {
        Program.runs++;                             // the generated class Program, extended below
        Log.Write("working");
    }
}

partial class Program                               // adds members to the class of the top-level code
{
    internal static int runs;
}
