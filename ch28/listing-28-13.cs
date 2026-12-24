// Listing 28.13: finally blocks in iterators, and why the enumerator must be disposed
Console.WriteLine("1. walk to the end:");
foreach (string page in Pages("Dune", 2)) Console.WriteLine($"   read {page}");

Console.WriteLine("2. break after the first page:");
foreach (string page in Pages("Emma", 3))
{
    Console.WriteLine($"   read {page}");
    break;                                            // foreach calls Dispose, which runs the finally block
}

Console.WriteLine("3. an exception in the body of foreach:");
try
{
    foreach (string page in Pages("Walden", 3))
    {
        throw new InvalidOperationException($"cannot read {page}");
    }
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"   caught: {e.Message}");
}

Console.WriteLine("4. MoveNext by hand, without Dispose:");
IEnumerator<string> forgotten = Pages("Persuasion", 3).GetEnumerator();
forgotten.MoveNext();
Console.WriteLine($"   read {forgotten.Current}, and the enumerator is abandoned");

Console.WriteLine("5. the same, with Dispose:");
IEnumerator<string> cursor = Pages("Ulysses", 3).GetEnumerator();
try
{
    cursor.MoveNext();
    Console.WriteLine($"   read {cursor.Current}");
}
finally
{
    cursor.Dispose();
}
Console.WriteLine("end of the program");

static IEnumerable<string> Pages(string book, int count)
{
    Console.WriteLine($"   open {book}");
    try
    {
        for (int page = 1; page <= count; page++)
        {
            yield return $"{book} p.{page}";
        }
    }
    finally
    {
        Console.WriteLine($"   close {book}");          // runs at the end, on break, on an exception, on Dispose
    }
}
