// Listing 12.4: finally in detail: returned values, and exceptions that replace others
Console.WriteLine($"Counter() returned {Counter()}");

try
{
    FailTwice();
}
catch (Exception e)
{
    Console.WriteLine($"caught {e.GetType().Name}: {e.Message}");
    Console.WriteLine("the original FormatException is lost");
}

try
{
    FailInCatch();
}
catch (Exception e)
{
    Console.WriteLine($"caught {e.GetType().Name}: {e.Message}");
}

try
{
    throw new NotSupportedException("anything");
}
catch                                               // a general catch: no type, no variable
{
    Console.WriteLine("a general catch clause caught it");
}

static int Counter()
{
    int count = 1;
    try
    {
        return count;                               // the value 1 is stored for the return here
    }
    finally
    {
        count = 100;                                // changes the variable, not the stored value
        Console.WriteLine($"finally: count = {count}");
    }
}

static void FailTwice()
{
    try
    {
        throw new FormatException("the first problem");
    }
    finally
    {
        throw new InvalidOperationException("thrown in finally");
    }
}

static void FailInCatch()
{
    try
    {
        throw new FormatException("the first problem");
    }
    catch (FormatException)
    {
        Console.WriteLine("FailInCatch: catch runs, then throws");
        throw new InvalidOperationException("thrown in catch");
    }
    finally
    {
        Console.WriteLine("FailInCatch: finally still runs");
    }
}
