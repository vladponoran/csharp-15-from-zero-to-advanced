// Challenge 24: a sorted binary search tree with keys and values
var byTitle = new SortedTree<string, int>();
string[] titles = ["Middlemarch", "Dune", "Walden", "Emma", "Beloved", "Ulysses"];
int[] years = [1871, 1965, 1854, 1815, 1987, 1922];
for (int i = 0; i < titles.Length; i++)
{
    byTitle.Add(titles[i], years[i]);
}
byTitle.Add("Dune", 1966);                           // replaces the value

Console.WriteLine($"count {byTitle.Count}, height {byTitle.Height}");
Console.WriteLine($"keys:   {string.Join(", ", byTitle.Keys())}");
Console.WriteLine($"values: {string.Join(", ", byTitle.Values())}");
Console.WriteLine($"min {byTitle.Min}, max {byTitle.Max}");
Console.WriteLine($"Emma: {(byTitle.TryGet("Emma", out int emma) ? emma : -1)}, Dracula: {(byTitle.TryGet("Dracula", out int dracula) ? dracula : -1)}");

var descending = new SortedTree<int, string>(new Descending<int>());
for (int i = 0; i < titles.Length; i++)
{
    descending.Add(years[i], titles[i]);
}
Console.WriteLine($"newest first: {string.Join(", ", descending.Values())}");

var sorted = new SortedTree<int, bool>();
for (int i = 1; i <= 7; i++)
{
    sorted.Add(i, true);                             // sorted input: a degenerate tree
}
Console.WriteLine($"sorted input of 7 keys: height {sorted.Height}");

try
{
    _ = new SortedTree<int, int>().Min;
}
catch (InvalidOperationException e)
{
    Console.WriteLine(e.Message);
}

class Descending<T> : IComparer<T>
{
    public int Compare(T? x, T? y) => Comparer<T>.Default.Compare(y, x);
}

class SortedTree<TKey, TValue>
{
    private sealed class Node(TKey key, TValue value)
    {
        public TKey Key { get; } = key;
        public TValue Value { get; set; } = value;
        public Node? Left { get; set; }
        public Node? Right { get; set; }
    }

    private readonly IComparer<TKey> comparer;
    private Node? root;

    public SortedTree() : this(Comparer<TKey>.Default) { }

    public SortedTree(IComparer<TKey> comparer) => this.comparer = comparer;

    public int Count { get; private set; }

    public int Height => HeightOf(root);

    private static int HeightOf(Node? node) =>
        node is null ? 0 : 1 + Math.Max(HeightOf(node.Left), HeightOf(node.Right));

    public void Add(TKey key, TValue value)
    {
        if (root is null)
        {
            root = new Node(key, value);
            Count = 1;
            return;
        }
        Node current = root;
        while (true)
        {
            int order = comparer.Compare(key, current.Key);
            if (order == 0)
            {
                current.Value = value;
                return;
            }
            Node? next = order < 0 ? current.Left : current.Right;
            if (next is null)
            {
                if (order < 0) current.Left = new Node(key, value);
                else current.Right = new Node(key, value);
                Count++;
                return;
            }
            current = next;
        }
    }

    public bool TryGet(TKey key, out TValue value)
    {
        Node? current = root;
        while (current is not null)
        {
            int order = comparer.Compare(key, current.Key);
            if (order == 0)
            {
                value = current.Value;
                return true;
            }
            current = order < 0 ? current.Left : current.Right;
        }
        value = default!;
        return false;
    }

    public TKey Min => Edge(left: true).Key;
    public TKey Max => Edge(left: false).Key;

    private Node Edge(bool left)
    {
        Node current = root ?? throw new InvalidOperationException("The tree is empty.");
        while ((left ? current.Left : current.Right) is Node next)
        {
            current = next;
        }
        return current;
    }

    public TKey[] Keys()
    {
        var keys = new TKey[Count];
        var values = new TValue[Count];
        int index = 0;
        Walk(root, keys, values, ref index);
        return keys;
    }

    public TValue[] Values()
    {
        var keys = new TKey[Count];
        var values = new TValue[Count];
        int index = 0;
        Walk(root, keys, values, ref index);
        return values;
    }

    private static void Walk(Node? node, TKey[] keys, TValue[] values, ref int index)
    {
        if (node is null)
        {
            return;
        }
        Walk(node.Left, keys, values, ref index);
        keys[index] = node.Key;
        values[index] = node.Value;
        index++;
        Walk(node.Right, keys, values, ref index);
    }
}
