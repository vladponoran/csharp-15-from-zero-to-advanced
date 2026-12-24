// Listing 12.3: try, catch and finally: the order of execution
string[] inputs = ["42", "abc", "99999999999", "0"];
foreach (string input in inputs)
{
    Console.WriteLine($"--- input \"{input}\"");
    try
    {
        Console.WriteLine("  try: parsing");
        int number = int.Parse(input);
        Console.WriteLine($"  try: 1000 / {number} = {1000 / number}");
    }
    catch (FormatException)                         // no variable needed
    {
        Console.WriteLine("  catch FormatException: not a number");
    }
    catch (OverflowException e)
    {
        Console.WriteLine($"  catch OverflowException: {e.Message}");
    }
    catch (ArithmeticException e)                   // the base class of DivideByZeroException
    {
        Console.WriteLine($"  catch ArithmeticException ({e.GetType().Name})");
    }
    finally
    {
        Console.WriteLine("  finally: always runs");
    }
}

// finally also runs when the exception is not caught here
try
{
    try
    {
        Console.WriteLine("inner try: throwing InvalidOperationException");
        throw new InvalidOperationException("not handled by the inner try");
    }
    catch (FormatException)
    {
        Console.WriteLine("inner catch: never runs");
    }
    finally
    {
        Console.WriteLine("inner finally: runs before the outer catch");
    }
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"outer catch: {e.Message}");
}

// finally runs when break, continue or return leave the try block
for (int i = 1; i <= 3; i++)
{
    try
    {
        if (i == 2)
        {
            continue;
        }
        Console.WriteLine($"loop {i}: body");
    }
    finally
    {
        Console.WriteLine($"loop {i}: finally");
    }
}
Console.WriteLine($"Describe(5) = {Describe(5)}");

static string Describe(int n)
{
    try
    {
        return n > 0 ? "positive" : "not positive";
    }
    finally
    {
        Console.WriteLine("Describe: finally runs before the caller receives the result");
    }
}
