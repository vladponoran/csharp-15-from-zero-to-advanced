// Exercise 12.5 (solution): predict the output
Console.WriteLine($"A returned {A()}");

static int A()
{
    int value = 1;
    try
    {
        Console.WriteLine("A: try");
        value = B(value);
        Console.WriteLine("A: after B");
        return value;
    }
    catch (InvalidOperationException e) when (e.Message.StartsWith('B'))
    {
        Console.WriteLine($"A: catch ({e.Message})");
        value += 10;
        return value;
    }
    finally
    {
        value += 100;
        Console.WriteLine($"A: finally, value = {value}");
    }
}

static int B(int x)
{
    try
    {
        Console.WriteLine("B: try");
        C(x);
        return x + 1;
    }
    finally
    {
        Console.WriteLine("B: finally");
    }
}

static void C(int x)
{
    try
    {
        throw new InvalidOperationException("B or C?");
    }
    catch (FormatException)
    {
        Console.WriteLine("C: catch FormatException");
    }
    finally
    {
        Console.WriteLine($"C: finally (x = {x})");
    }
}
