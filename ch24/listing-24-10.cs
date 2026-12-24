// Listing 24.10: nested types share the type parameter of the outer type
var returns = new Pile<string>();
returns.Push("Dune");
returns.Push("Emma");
returns.Push("Walden");
Console.WriteLine($"{returns.Count} books, top: {returns.Peek()}");
Console.WriteLine($"popped {returns.Pop()}, then {returns.Pop()}; {returns.Count} left");

Catalog<int>.Entry first = new(1965, "first edition");
Catalog<string>.Entry other = new("Dune", "paperback");
Console.WriteLine($"{first.Key}: {first.Note}");
Console.WriteLine($"{other.Key}: {other.Note}");
Console.WriteLine(first.GetType() == other.GetType());

class Pile<T>
{
    private Node? top;
    private int count;

    public int Count => count;

    public void Push(T item)
    {
        top = new Node(item, top);
        count++;
    }

    public T Peek() => top is null ? throw new InvalidOperationException("The pile is empty.") : top.Value;

    public T Pop()
    {
        T item = Peek();
        top = top!.Next;
        count--;
        return item;
    }

    private sealed class Node                      // Node uses the T of Pile<T>
    {
        public Node(T value, Node? next) => (Value, Next) = (value, next);
        public T Value { get; }
        public Node? Next { get; }
    }
}

class Catalog<TKey>
{
    public sealed class Entry(TKey key, string note)
    {
        public TKey Key { get; } = key;
        public string Note { get; } = note;
    }
}
