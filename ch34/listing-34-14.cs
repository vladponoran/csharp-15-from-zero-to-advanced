// Listing 34.14: recursive data: a binary search tree processed with positional patterns
Node? tree = null;
foreach (int value in (int[])[50, 30, 70, 20, 40, 60, 80, 35])
{
    tree = Insert(tree, value);
}

Console.WriteLine($"in order: {string.Join(" ", InOrder(tree))}");
Console.WriteLine($"sum: {Sum(tree)}, depth: {Depth(tree)}, leaves: {Leaves(tree)}, smallest: {Smallest(tree)}");
Console.WriteLine($"contains 35: {Contains(tree, 35)}, contains 36: {Contains(tree, 36)}");
Console.WriteLine($"shape of the root: {Shape(tree)}, of 40: {Shape(Find(tree, 40))}, of 20: {Shape(Find(tree, 20))}");
Console.WriteLine($"shape of nothing: {Shape(null)}");

// Each function is one switch: an arm for the empty tree, then arms for the shapes of a node
static Node Insert(Node? node, int value) => node switch
{
    null => new Node(null, value, null),
    (var left, var v, var right) when value < v => new Node(Insert(left, value), v, right),
    (var left, var v, var right) when value > v => new Node(left, v, Insert(right, value)),
    _ => node,                                                     // already there: the tree is unchanged
};

static bool Contains(Node? node, int value) => node switch
{
    null => false,
    (_, var v, _) when v == value => true,
    (var left, var v, _) when value < v => Contains(left, value),
    (_, _, var right) => Contains(right, value),
};

static Node? Find(Node? node, int value) => node switch
{
    null => null,
    (_, var v, _) when v == value => node,
    (var left, var v, var right) => Find(value < v ? left : right, value),
};

static int Sum(Node? node) => node switch
{
    null => 0,
    (var left, var v, var right) => Sum(left) + v + Sum(right),
};

static int Depth(Node? node) => node switch
{
    null => 0,
    (var left, _, var right) => 1 + Math.Max(Depth(left), Depth(right)),
};

static int Leaves(Node? node) => node switch
{
    null => 0,
    (null, _, null) => 1,
    (var left, _, var right) => Leaves(left) + Leaves(right),
};

static int? Smallest(Node? node) => node switch
{
    null => null,
    (null, var v, _) => v,                                         // nothing on the left: this is the minimum
    (var left, _, _) => Smallest(left),
};

// Patterns can look two levels down: the children's shapes are part of the pattern
static string Shape(Node? node) => node switch
{
    null => "empty",
    (null, _, null) => "a leaf",
    ((null, _, null), _, (null, _, null)) => "a node with two leaves",
    ((null, _, null), _, null) or (null, _, (null, _, null)) => "a node with one leaf",
    (not null, _, not null) => "a node with two subtrees",
    _ => "a node with one subtree",
};

static IEnumerable<int> InOrder(Node? node)
{
    if (node is (var left, var v, var right))
    {
        foreach (int x in InOrder(left))
        {
            yield return x;
        }
        yield return v;
        foreach (int x in InOrder(right))
        {
            yield return x;
        }
    }
}

record Node(Node? Left, int Value, Node? Right);
