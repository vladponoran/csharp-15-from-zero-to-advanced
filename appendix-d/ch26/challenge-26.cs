// Challenge 26: the shortest chain of readers
var loans = new Dictionary<string, List<string>>
{
    ["Ana"] = ["Dune", "Emma"],
    ["Ion"] = ["Emma", "Walden"],
    ["Maria"] = ["Walden", "Ulysses"],
    ["Dan"] = ["Ulysses", "Beloved"],
    ["Elena"] = ["Dune", "Beloved"],
    ["Radu"] = ["Middlemarch"],
};
var graph = BuildGraph(loans);
foreach (var (from, to) in new[] { ("Ana", "Maria"), ("Ana", "Dan"), ("Ion", "Ion"), ("Ana", "Radu") })
{
    List<string>? path = ShortestChain(graph, from, to);
    Console.WriteLine($"{from} -> {to}: {(path is null ? "no chain" : string.Join(" -> ", path))}");
}

static Dictionary<string, HashSet<string>> BuildGraph(Dictionary<string, List<string>> loans)
{
    var readersOf = new Dictionary<string, List<string>>();               // book -> readers
    foreach (var (reader, books) in loans)
    {
        foreach (string book in books)
        {
            if (!readersOf.TryGetValue(book, out List<string>? readers))
            {
                readers = [];
                readersOf.Add(book, readers);
            }
            readers.Add(reader);
        }
    }
    var graph = new Dictionary<string, HashSet<string>>();
    foreach (string reader in loans.Keys)
    {
        graph[reader] = [];                          // every reader, even one with no neighbors
    }
    foreach (var (book, readers) in readersOf)
    {
        foreach (string a in readers)
        {
            foreach (string b in readers)
            {
                if (a != b)
                {
                    graph[a].Add(b);                 // a set: a pair that shares two books is added once
                }
            }
        }
    }
    return graph;
}

static List<string>? ShortestChain(Dictionary<string, HashSet<string>> graph, string from, string to)
{
    var previous = new Dictionary<string, string?> { [from] = null };    // also the set of visited readers
    var frontier = new Queue<string>([from]);
    while (frontier.TryDequeue(out string? reader))
    {
        if (reader == to)
        {
            var path = new Stack<string>();                               // walk back, then reverse
            for (string? step = to; step is not null; step = previous[step])
            {
                path.Push(step);
            }
            return [.. path];
        }
        foreach (string neighbor in graph[reader])
        {
            if (previous.TryAdd(neighbor, reader))                        // false if already seen
            {
                frontier.Enqueue(neighbor);
            }
        }
    }
    return null;
}
