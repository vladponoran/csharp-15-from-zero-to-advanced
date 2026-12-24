// Listing 25.19: interface and base class constraints that the compiler refuses (build only)
Console.WriteLine("never compiled");

class Wrong1<T> where T : string { }                       // CS0701: a sealed class says nothing more than string
class Wrong2<T> where T : DateOnly { }                     // CS0701: so does a struct
class Wrong3<T> where T : object { }                       // CS0702: object is a special class
class Wrong4<T> where T : IComparable<T>, Publication { }  // CS0406: the base class must come first
class Wrong5<T> where T : class, Publication { }           // CS0450: the base class already says class
class Wrong6<T> where T : Publication, Book { }            // CS0406: only one base class
class Wrong7<T> where T : IHasKey<int>, IHasKey<int> { }   // CS0405: the same constraint twice
class Wrong8<T, U> where T : U where U : T { }             // CS0454: a circular constraint

interface IHasKey<TKey> { TKey Key { get; } }
abstract record Publication;
record Book : Publication;
