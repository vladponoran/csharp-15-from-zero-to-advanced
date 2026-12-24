// Listing 24.30: generic types and methods in a stack trace
var returns = new Pile<string>();
try
{
    Checks.Require(returns.Pop(), "a returned book");
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
    Console.WriteLine(e.StackTrace);
}

try
{
    Checks.Require<string>(null, "a title");
}
catch (ArgumentNullException e)
{
    Console.WriteLine(e.Message);
    Console.WriteLine(e.StackTrace);
}

class Pile<T>
{
    private T[] items = new T[4];
    private int count;

    public T Pop() => count > 0 ? items[--count] : throw new InvalidOperationException($"The pile of {typeof(T).Name} is empty.");
}

static class Checks
{
    public static T Require<T>(T? value, string what) => value ?? throw new ArgumentNullException(nameof(value), $"Missing {what}.");
}
