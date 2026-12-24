// Listing 25.8: constraint declarations that the compiler refuses (build only)
Console.WriteLine("never compiled");

class Shelf<T> where T : class { }

class Wrong1<T> where T : new(), class { }                 // CS0449: class must come first
class Wrong2<T> where T : struct, new() { }                // CS0451: struct already implies new()
class Wrong3<T> where T : class, struct { }                // CS0449: only one of class, struct, ...
class Wrong4<T> where T : unmanaged, struct { }            // CS0449: unmanaged already implies struct
class Wrong5<T>
{
    private Shelf<T>? shelf;                               // CS0452: T is not known to be a reference type
}
class Wrong6<T> where U : class { }                        // CS0699: there is no type parameter U
class Wrong7
{
    public void Show(int value) where T : class { }        // CS0080: Show is not generic
    public T? First<T>(T[] items) where T : class => null;
    public T? First<T>(T[] items) where T : struct => null; // CS0111: constraints are not part of the signature
}
