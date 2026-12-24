// Listing 26.22: a doubly linked list and its nodes
var playlist = new LinkedList<string>();
LinkedListNode<string> second = playlist.AddLast("Track 2");      // every Add returns the new node
playlist.AddFirst("Track 1");
playlist.AddLast("Track 4");
playlist.AddAfter(second, "Track 3");                              // O(1): no elements move
Show("playlist", playlist);

LinkedListNode<string>? node = playlist.First;
Console.Write("forward:  ");
while (node is not null)
{
    Console.Write($"{node.Value} ");
    node = node.Next;
}
Console.WriteLine();
Console.Write("backward: ");
for (node = playlist.Last; node is not null; node = node.Previous)
{
    Console.Write($"{node.Value} ");
}
Console.WriteLine();

LinkedListNode<string>? found = playlist.Find("Track 3");          // O(n): a linear search
playlist.Remove(found!);                                            // O(1) once the node is known
playlist.AddBefore(playlist.First!, "Intro");
Show("edited", playlist);
Console.WriteLine($"removed node: List is {(found!.List is null ? "null" : "set")}, Next is {(found.Next is null ? "null" : "set")}");

playlist.AddLast(found);                                            // a detached node can be added again
Show("re-added", playlist);

node = playlist.First;
while (node is not null)                                            // removing while walking: keep Next first
{
    LinkedListNode<string>? next = node.Next;
    if (node.Value.StartsWith("Track"))
    {
        playlist.Remove(node);
    }
    node = next;
}
Show("filtered", playlist);

var other = new LinkedList<string>();
try
{
    other.AddLast(playlist.First!);                                 // the node belongs to playlist
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static void Show(string label, LinkedList<string> list) =>
    Console.WriteLine($"{label + ":",-10}{string.Join(", ", list)} (Count {list.Count})");
