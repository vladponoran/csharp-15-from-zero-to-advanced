// Listing 12.10: an exception that cannot be caught: stack overflow
Console.WriteLine("Starting the recursion");
try
{
    Console.WriteLine(Depth(1));
}
catch (Exception e)                                 // never runs: a stack overflow cannot be caught
{
    Console.WriteLine($"caught {e.GetType().Name}");
}
finally
{
    Console.WriteLine("finally");                   // never runs either
}

static int Depth(int level)
{
    return Depth(level + 1) + 1;                    // no base case: every call adds a frame
}
