// Listing 25.15: a type parameter as a constraint, and constraints in overload resolution
var shelf = new Shelf<Publication>();
shelf.AddAll(new[] { new Book("Dune"), new Book("Emma") });   // TOther = Book, and Book : Publication
shelf.AddAll(new[] { new Magazine("Locus") });                 // TOther = Magazine
Console.WriteLine($"{shelf.Count} publications: {shelf.Describe()}");

string[] titles = ["Walden", "Emma"];
object[] targets = new object[2];
Arrays.CopyInto(titles, targets);                              // TSource = string, TTarget = object
Console.WriteLine($"copied: {targets[0]}, {targets[1]}");

Show.Value(1965);                                              // the generic method: int is IComparable<int>
Show.Value(new Book("Dune"));                                  // Book is not: the generic method drops out

class Shelf<T>
{
    private T[] items = new T[4];
    private int count;

    public int Count => count;

    public void AddAll<TOther>(TOther[] others) where TOther : T   // any type that converts to T
    {
        foreach (TOther other in others)
        {
            if (count == items.Length)
            {
                Array.Resize(ref items, count * 2);
            }
            items[count++] = other;                    // TOther converts to T because of the constraint
        }
    }

    public string Describe() => string.Join(", ", items[..count]);
}

static class Arrays
{
    public static void CopyInto<TSource, TTarget>(TSource[] from, TTarget[] to) where TSource : TTarget
    {
        for (int i = 0; i < from.Length; i++)
        {
            to[i] = from[i];
        }
    }
}

static class Show
{
    public static void Value<T>(T value) where T : IComparable<T> => Console.WriteLine($"Value<{typeof(T).Name}>: {value}");
    public static void Value(object value) => Console.WriteLine($"Value(object): {value}");
}

record Publication(string Title);
record Book(string Title) : Publication(Title);
record Magazine(string Title) : Publication(Title);
