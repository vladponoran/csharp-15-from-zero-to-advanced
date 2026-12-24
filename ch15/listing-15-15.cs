// Listing 15.15: three ways to create a shared object, and what happens when creation fails
Console.WriteLine("1. static readonly field (eager)");
Console.WriteLine($"   Eager.Name = {Eager.Name}");               // initializes the class: the catalog is created
Console.WriteLine($"   Eager.Catalog.Count = {Eager.Catalog.Count}");

Console.WriteLine("2. property with ??= (lazy)");
Console.WriteLine($"   Lazy.Name = {Lazy.Name}");                 // the catalog is not needed yet
Console.WriteLine($"   Lazy.Catalog.Count = {Lazy.Catalog.Count}");   // created here, on first use

Console.WriteLine("3. failures");
Catalog.FailNext = true;
try
{
    Console.WriteLine(FailingEager.Catalog.Count);
}
catch (Exception e)
{
    Console.WriteLine($"   eager: {e.GetType().Name}, inner: {e.InnerException?.GetType().Name}");
}
Catalog.FailNext = true;
try
{
    Console.WriteLine(Lazy2.Catalog.Count);
}
catch (Exception e)
{
    Console.WriteLine($"   lazy:  {e.GetType().Name}: {e.Message}");
}
Console.WriteLine($"   lazy, second attempt: {Lazy2.Catalog.Count} items");   // the next attempt works
try
{
    Console.WriteLine(FailingEager.Catalog.Count);
}
catch (TypeInitializationException)
{
    Console.WriteLine("   eager, second attempt: TypeInitializationException again");
}

class Catalog
{
    public static bool FailNext;

    public Catalog(string source)
    {
        if (FailNext)
        {
            FailNext = false;                       // fail once, as a missing file might
            throw new InvalidOperationException($"Cannot load {source}.");
        }
        Console.WriteLine($"   (loading the catalog from {source})");
        Count = 3;
    }

    public int Count { get; }
}

static class Eager
{
    public static readonly string Name = "books";
    public static readonly Catalog Catalog = new Catalog("eager.txt");

    static Eager() { }                              // exact timing (section 15.2)
}

static class Lazy
{
    private static Catalog? catalog;

    public static string Name => "books";

    public static Catalog Catalog => catalog ??= new Catalog("lazy.txt");
}

static class FailingEager
{
    public static readonly Catalog Catalog = new Catalog("broken.txt");

    static FailingEager() { }
}

static class Lazy2
{
    private static Catalog? catalog;

    public static Catalog Catalog => catalog ??= new Catalog("lazy2.txt");
}
