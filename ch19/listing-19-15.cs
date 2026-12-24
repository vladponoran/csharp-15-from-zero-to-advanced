// Listing 19.15: boxing and unboxing
int count = 42;
object boxed = count;                         // boxing: a copy on the heap
count = 43;
Console.WriteLine($"count = {count}, boxed = {boxed}");

int back = (int)boxed;                        // unboxing: a copy back
Console.WriteLine($"back = {back}, type of the box: {boxed.GetType()}");

try
{
    long wide = (long)boxed;                  // the box holds an int, not a long
}
catch (InvalidCastException e)
{
    Console.WriteLine($"(long)boxed: {e.Message}");
}
long converted = (long)(int)boxed;            // unbox first, then convert
Console.WriteLine($"(long)(int)boxed = {converted}");

try
{
    string text = (string)boxed;              // a reference conversion that fails
}
catch (InvalidCastException e)
{
    Console.WriteLine($"(string)boxed: {e.Message}");
}

object first = 5;
object second = 5;
Console.WriteLine($"first == second: {first == second}");           // two boxes: references compared
Console.WriteLine($"first.Equals(second): {first.Equals(second)}"); // the values compared
object same = first;
Console.WriteLine($"same == first: {same == first}");

Console.WriteLine(Describe(7));
Console.WriteLine(Describe(7L));
Console.WriteLine(Describe(7.0));
Console.WriteLine(Describe("7"));

static string Describe(object value)
{
    if (value is int i)                       // tests the type and unboxes
    {
        return $"an int, doubled: {i * 2}";
    }
    if (value is long l)
    {
        return $"a long: {l}";
    }
    if (value is ValueType)
    {
        return $"another value type: {value.GetType().Name}";
    }
    return $"a reference type: {value.GetType().Name}";
}
