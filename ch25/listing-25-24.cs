// Listing 25.24: variance that the compiler refuses (build only)
Console.WriteLine("never compiled");

interface IShelfReader<out T> { T Get(int index); }

interface IWrong1<out T> { void Add(T item); }             // CS1961: an out T used as an input
interface IWrong2<in T> { T Take(); }                      // CS1961: an in T used as a result
interface IWrong3<out T> { bool TryGet(out T item); }      // CS1961: out parameters are not outputs here
interface IWrong4<out T> { T this[int index] { get; set; } }   // CS1961: the setter takes a T
interface IWrong5<out T> { void Sort(IShelfReader<T> other); } // CS1961: a covariant type in an input
class Wrong6<out T> { }                                    // CS1960: only interfaces and delegates
interface IWrong7 { void Show<out T>(T value); }           // CS1960: methods cannot be variant
