// Listing 24.18: generic and non-generic overloads
Print.Value(5);                                    // generic: T = int is an exact match
Print.Value("Dune");                               // generic: T = string is an exact match
Print.Value<object>(5);                            // explicit type argument: only the generic method
Print.Value((object)5);                            // tie between Value(object) and Value<object>: non-generic wins

Print.Number(5);                                   // generic: int is better than int -> long
Print.Number(5L);                                  // tie: the non-generic method wins

Print.Items(new[] { 1, 2, 3 });                    // T[] is more specific than T
Print.Items("Dune");                               // only Items<T>(T) applies

new Counter<int>().Add(5);                         // Add(int) and Add(T) with T = int: Add(int) is more specific
new Counter<string>().Add("Dune");                 // only Add(T) applies

class Counter<T>
{
    public void Add(int value) => Console.WriteLine($"Add(int): {value}");
    public void Add(T value) => Console.WriteLine($"Add(T), T = {typeof(T).Name}: {value}");
}

static class Print
{
    public static void Value(object value) => Console.WriteLine($"Value(object): {value}");
    public static void Value<T>(T value) => Console.WriteLine($"Value<{typeof(T).Name}>: {value}");

    public static void Number(long value) => Console.WriteLine($"Number(long): {value}");
    public static void Number<T>(T value) => Console.WriteLine($"Number<{typeof(T).Name}>: {value}");

    public static void Items<T>(T value) => Console.WriteLine($"Items<{typeof(T).Name}>(T)");
    public static void Items<T>(T[] values) => Console.WriteLine($"Items<{typeof(T).Name}>(T[]), {values.Length} values");
}
