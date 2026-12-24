// Exercise 26.5: merging sorted lists with a priority queue
List<List<int>> shelves =
[
    [1815, 1854, 1965],
    [1817, 1922],
    [],
    [1813, 1871, 1974, 1987],
];
Console.WriteLine($"merged: {string.Join(", ", Merge(shelves))}");
Console.WriteLine($"single: {string.Join(", ", Merge([[3, 1, 2]]))}   <- one list is copied as it is");

static List<int> Merge(List<List<int>> lists)
{
    int total = 0;
    var heads = new PriorityQueue<(int List, int Index), int>(lists.Count);
    for (int i = 0; i < lists.Count; i++)
    {
        total += lists[i].Count;
        if (lists[i].Count > 0)
        {
            heads.Enqueue((i, 0), lists[i][0]);      // the first element of every non-empty list
        }
    }

    var result = new List<int>(total);
    while (heads.TryDequeue(out var head, out int value))
    {
        result.Add(value);
        int next = head.Index + 1;
        if (next < lists[head.List].Count)
        {
            heads.Enqueue((head.List, next), lists[head.List][next]);
        }
    }
    return result;
}
