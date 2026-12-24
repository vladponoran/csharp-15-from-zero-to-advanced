// Listing 12.13: rethrowing: throw; keeps the stack trace, throw e; replaces it
using System.Runtime.ExceptionServices;

Show("throw;", 1);
Show("throw e;", 2);
Show("ExceptionDispatchInfo", 3);

static void Show(string label, int mode)
{
    try
    {
        Rethrow(mode);
    }
    catch (Exception e)
    {
        Console.WriteLine($"=== {label}");
        Console.WriteLine(e.StackTrace);
    }
}

static void Rethrow(int mode)
{
    try
    {
        Validate(-1);
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"Rethrow: logging \"{e.Message}\"");
        if (mode == 1)
        {
            throw;                                  // the original exception, the original stack trace
        }
        if (mode == 2)
        {
#pragma warning disable CA2200                      // the analyzer warns about exactly this mistake
            throw e;                                // the same object, but the stack trace starts here
#pragma warning restore CA2200
        }
        ExceptionDispatchInfo.Capture(e).Throw();   // rethrow later, keeping the original trace
    }
}

static void Validate(int value)
{
    if (value < 0)
    {
        throw new ArgumentException("negative value");
    }
}
