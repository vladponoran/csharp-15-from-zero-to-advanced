// Listing 12.16: exception filters with when
string[] inputs = ["12", "", "  ", "x9", "99999999999"];
foreach (string input in inputs)
{
    try
    {
        Console.WriteLine($"\"{input}\" -> {int.Parse(input)}");
    }
    catch (FormatException) when (string.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine($"\"{input}\" -> empty input, using 0");
    }
    catch (FormatException e) when (Log(e, input))  // Log returns false: never catches, only observes
    {
        Console.WriteLine("never printed");
    }
    catch (FormatException)
    {
        Console.WriteLine($"\"{input}\" -> not a number");
    }
    catch (OverflowException) when (input.Length > 10)
    {
        Console.WriteLine($"\"{input}\" -> too many digits");
    }
}

// A filter runs before the inner finally blocks: the stack has not been unwound yet
try
{
    Inner();
}
catch (InvalidOperationException) when (Note("outer filter runs"))
{
    Console.WriteLine("outer catch runs");
}

// An exception thrown inside a filter is swallowed, and the filter counts as false
try
{
    throw new InvalidOperationException("original");
}
catch (InvalidOperationException) when (BrokenFilter())
{
    Console.WriteLine("never printed");
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"next clause caught: {e.Message}");
}

static void Inner()
{
    try
    {
        throw new InvalidOperationException("from Inner");
    }
    finally
    {
        Console.WriteLine("inner finally runs");
    }
}

static bool Log(Exception e, string input)
{
    Console.WriteLine($"  [log] {e.GetType().Name} for \"{input}\"");
    return false;
}

static bool Note(string text)
{
    Console.WriteLine(text);
    return true;
}

static bool BrokenFilter()
{
    Console.WriteLine("the filter throws");
    throw new FormatException("inside the filter");
}
