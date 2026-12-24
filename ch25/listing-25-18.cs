// Listing 25.18: type arguments that do not satisfy an interface constraint (build only)
Ranking.Largest(new[] { new Note("b") });                  // CS0311: Note is not IComparable<Note>
Ranking.Largest(new[] { new Point(1, 2) });                // CS0315: Point is not IComparable<Point> either
string key = Keys.Of(new Book("978-0441013593"));          // CS0411: constraints do not take part in inference
string same = Keys.Of<Book, string>(new Book("978-0141439587"));   // correct: both type arguments given

static class Ranking
{
    public static T Largest<T>(T[] items) where T : IComparable<T> => items[0];
}

static class Keys
{
    public static TKey Of<TItem, TKey>(TItem item) where TItem : IHasKey<TKey> => item.Key;
}

interface IHasKey<TKey> { TKey Key { get; } }
record Book(string Key) : IHasKey<string>;
class Note(string text) { public string Text => text; }
record struct Point(int X, int Y);
