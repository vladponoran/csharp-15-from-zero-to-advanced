// Listing 24.12: generic declarations that the compiler refuses (build only)
Console.WriteLine("never compiled");
class Shelf<T> { }

class Wrong1 : Shelf<TItem> { }                        // CS0246: TItem is not declared
class Wrong2<T> : T { }                                // CS0689: a type parameter is not a base class
class Wrong3 : Shelf { }                               // CS0305: Shelf needs a type argument
class Wrong4<T, T> { }                                 // CS0692: the same name twice
class Wrong5<T>
{
    public void Show<T>(T value) { }                   // CS0693 (warning): hides the outer T
    private class Node<T> { }                          // CS0693 (warning): the same for a nested type
}
