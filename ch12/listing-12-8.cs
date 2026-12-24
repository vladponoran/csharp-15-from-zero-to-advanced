// Listing 12.8: the exception hierarchy: every exception is an Exception
Exception[] samples =
[
    new ArgumentNullException("text"),
    new ArgumentOutOfRangeException("index"),
    new DivideByZeroException(),
    new OverflowException(),
    new FormatException(),
    new IndexOutOfRangeException(),
    new NullReferenceException(),
    new InvalidOperationException(),
    new ObjectDisposedException("file"),
    new NotSupportedException(),
    new System.Diagnostics.UnreachableException(),
];

foreach (Exception sample in samples)
{
    string chain = "";
    Type? type = sample.GetType();
    while (type is not null)                        // walk up to object, whose BaseType is null
    {
        chain += (chain.Length > 0 ? " -> " : "") + type.Name;
        type = type.BaseType;
    }
    Console.WriteLine(chain);
}

// A catch clause for a base class also catches every derived exception
foreach (Exception sample in samples)
{
    try
    {
        throw sample;
    }
    catch (ArgumentException e)
    {
        Console.WriteLine($"ArgumentException clause:   {e.GetType().Name}");
    }
    catch (ArithmeticException e)
    {
        Console.WriteLine($"ArithmeticException clause: {e.GetType().Name}");
    }
    catch (SystemException e)
    {
        Console.WriteLine($"SystemException clause:     {e.GetType().Name}");
    }
    catch (Exception e)
    {
        Console.WriteLine($"Exception clause:           {e.GetType().Name}");
    }
}
