// Listing 47.29: arguments that the compiler fills in, and calls that it leaves out
using System.Diagnostics;
using System.Runtime.CompilerServices;

int calls = 0;
Log.Write("the desk is open");
Log.Audit($"expensive: {Count()}");
Console.WriteLine($"Count was called {calls} times");
try
{
    new Desk().Lend("Dune", days: -3);
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}

int Count() => ++calls;

class Desk
{
    public void Lend(string title, int days)
    {
        Log.Write($"lending {title}");
        Guard.That(title.Length > 0);
        Guard.That(days > 0 && days <= 30);
    }
}

static class Log
{
    public static void Write(string text, [CallerMemberName] string member = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0) =>
        Console.WriteLine($"{Path.GetFileName(file)}, line {line}, {member}: {text}");

    [Conditional("AUDIT")]                                     // without the symbol AUDIT, no call of it is compiled
    public static void Audit(string text) => Console.WriteLine($"audit: {text}");
}

static class Guard
{
    public static void That(bool condition, [CallerArgumentExpression(nameof(condition))] string text = "")
    {
        if (!condition)
        {
            throw new ArgumentException($"this has to be true: {text}");
        }
    }
}
