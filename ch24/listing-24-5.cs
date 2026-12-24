// Listing 24.5: what the compiler refuses in and around a generic class (build only)
var years = new Shelf<int>();
years.Add("1974");                                 // CS1503: string is not int
Shelf untyped = new Shelf<int>();                  // CS0305: the type argument is missing

class Shelf<T>
{
    private T[] items = new T[4];

    public void Add(T item) => items[0] = item;
    public T Sum(T a, T b) => a + b;               // CS0019: no + for an arbitrary T
    public T CreateItem() => new T();              // CS0304: no constructor known for T
    public int LengthOf(T item) => item.Length;    // CS1061: T has no member Length
    public T Nothing() => null;                    // CS0403: T may be a value type
    public int AsInt(T item) => (int)item;         // CS0030: no conversion from T to int
    public T FromInt(int number) => (T)number;     // CS0030: no conversion from int to T
}
