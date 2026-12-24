// Listing 12.17: one catch clause for several exception types
string[] inputs = ["25", "abc", "99999999999", "-4", "0"];
foreach (string input in inputs)
{
    try
    {
        Console.WriteLine($"\"{input}\" -> 1000 / {input} = {Divide(input)}");
    }
    catch (Exception e) when (e is FormatException or OverflowException)
    {
        Console.WriteLine($"\"{input}\" -> not a valid int ({e.GetType().Name})");
    }
    catch (ArgumentException e) when (e.ParamName == "divisor")
    {
        Console.WriteLine($"\"{input}\" -> argument '{e.ParamName}' rejected ({e.GetType().Name})");
    }
    catch (Exception e) when (e is DivideByZeroException division)
    {
        Console.WriteLine($"\"{input}\" -> {division.Message}");   // the pattern variable is in scope here
    }
}

static int Divide(string text)
{
    int divisor = int.Parse(text);
    ArgumentOutOfRangeException.ThrowIfNegative(divisor);
    return 1000 / divisor;
}
