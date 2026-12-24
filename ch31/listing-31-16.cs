// Listing 31.16: streaming and buffering operators, endless sources, and exceptions that wait for the query
int[] numbers = [3, 8, 5];

// Where streams: it hands out an item as soon as it has found one.
// OrderBy buffers: before it can hand out the first item, it must read them all.
IEnumerable<int> traced = numbers.Select(n =>
{
    Console.Write($"read {n}; ");
    return n;
});
Console.Write("Where:   ");
foreach (int n in traced.Where(n => n > 0))
{
    Console.Write($"GOT {n}; ");
}
Console.WriteLine();
Console.Write("OrderBy: ");
foreach (int n in traced.OrderBy(n => n))
{
    Console.Write($"GOT {n}; ");
}
Console.WriteLine();

// On an endless source, streaming operators work as long as something stops reading
IEnumerable<long> squares = Naturals().Select(n => n * n);
Console.WriteLine($"first odd squares: {string.Join(" ", squares.Where(s => s % 2 == 1).Take(5))}");
IEnumerable<long> sortedForever = squares.OrderByDescending(s => s);   // defining it is harmless...
Console.WriteLine("an OrderBy over an endless source is defined, and never enumerated");  // ...running it would never end

// An exception thrown inside a query appears during the enumeration, at the item that causes it
int[] divisors = [4, 2, 0, 1];
IEnumerable<int> quotients = divisors.Select(d => 100 / d);
Console.WriteLine("the query with a division by zero is defined");
try
{
    foreach (int q in quotients)
    {
        Console.WriteLine($"  100 / ... = {q}");
    }
}
catch (DivideByZeroException e)
{
    Console.WriteLine($"  {e.GetType().Name} during the enumeration");
}

static IEnumerable<long> Naturals()
{
    for (long n = 1; ; n++)
    {
        yield return n;
    }
}
