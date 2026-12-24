// Listing 12.7: what the compiler refuses or warns about in try statements and throw
Rethrows();
RethrowInFinally();
ThrowExpressions(null);
UnusedVariable();
ThrowNull();
Console.WriteLine(Unassigned("1"));

try
{
    Console.WriteLine(int.Parse("1"));
}
catch (Exception)
{
    Console.WriteLine("everything");
}
catch (FormatException)                             // CS0160: already caught above
{
    Console.WriteLine("never");
}

try
{
    Console.WriteLine("try");
}
finally
{
    return;                                         // CS0157: no jumps out of finally
}

throw "text";                                       // CS0029: only exceptions can be thrown

static void Rethrows()
{
    throw;                                          // CS0156: throw; only inside a catch block
}

static void RethrowInFinally()
{
    try
    {
        Console.WriteLine("try");
    }
    catch (FormatException)
    {
        try
        {
            Console.WriteLine("inner try");
        }
        finally
        {
            throw;                                  // CS0724: not in a finally inside the catch
        }
    }
}

static void ThrowExpressions(string? text)
{
    int length = throw new InvalidOperationException();     // CS8115: not allowed here
    Console.WriteLine(text ?? throw new ArgumentNullException(nameof(text)));    // allowed
}

static void UnusedVariable()
{
    try
    {
        Console.WriteLine(int.Parse("x"));
    }
    catch (FormatException e)                       // CS0168: e is declared but never used
    {
        Console.WriteLine("not a number");
    }
}

static void ThrowNull()
{
    throw null;                                     // CS8597 warning: throws NullReferenceException
}

static int Unassigned(string text)
{
    int value;
    try
    {
        value = int.Parse(text);
    }
    catch (FormatException)
    {
        Console.WriteLine("not a number");
    }
    return value;                                   // CS0165: not assigned if the catch ran
}
