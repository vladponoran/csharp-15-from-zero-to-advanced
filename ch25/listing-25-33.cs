// Listing 25.33: declarations at the limits of generics (build only)
Console.WriteLine("never compiled");

class Holder<T> where T : allows ref struct
{
    private T value = default!;                            // CS8345: only a ref struct can hold a ref struct
}

class Wrong1<T> where T : class, allows ref struct { }     // CS9243: a class is never a ref struct
class Wrong2<T> where T : allows ref struct, new() { }     // CS9242: allows ref struct comes last

class Tagged<T>
{
    [Kind(typeof(T))]                                      // CS0416: attribute arguments are fixed at compile time
    public void Mark() { }
}

class Box<Int32>                                           // compiles: Int32 is just the name of a type parameter
{
    public Int32 Value = default!;
}

class KindAttribute(Type type) : Attribute
{
    public Type Type { get; } = type;
}
