// Listing 24.8: static members belong to each constructed type
Registry<string>.Register("Dune");
Registry<string>.Register("Emma");
Registry<int>.Register(1965);
Registry<DateOnly>.Register(new DateOnly(2027, 1, 6));

Console.WriteLine($"Registry<string>:   {Registry<string>.Count} items, last {Registry<string>.Last}");
Console.WriteLine($"Registry<int>:      {Registry<int>.Count} item,  last {Registry<int>.Last}");
Console.WriteLine($"Registry<DateOnly>: {Registry<DateOnly>.Count} item,  last {Registry<DateOnly>.Last:yyyy-MM-dd}");
Console.WriteLine($"Registry<double>:   {Registry<double>.Count} items, last {Registry<double>.Last}");

static class Registry<T>
{
    private static int count;
    private static T? last;

    static Registry()                              // runs once for each constructed type
    {
        Console.WriteLine($"  (static constructor of Registry<{typeof(T).Name}>)");
    }

    public static int Count => count;
    public static T? Last => last;

    public static void Register(T item)
    {
        count++;
        last = item;
    }
}
