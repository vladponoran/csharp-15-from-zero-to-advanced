// Listing 13.16: a linked list built from objects that refer to each other
Node? head = new Node(20, null);                    // the list: 20
head = new Node(10, head);                          // insert at the front: 10 20
Print("after two inserts at the front", head);

Node twenty = head.GetNext()!;
twenty.InsertAfter(40);                             // 10 20 40
twenty.InsertAfter(30);                             // 10 20 30 40
Print("after two inserts after 20", head);

head.RemoveNext();                                  // unlinks 20: 10 30 40
Print("after removing the node after 10", head);
Console.WriteLine($"the removed node still holds {twenty.GetValue()}, " +
    $"and still refers to {twenty.GetNext()!.GetValue()}");

head = head.GetNext();                              // drop the first node: 30 40
Print("after dropping the head", head);
head = null;                                        // the empty list
Print("empty", head);

static void Print(string label, Node? head)
{
    Console.Write($"{label}: ");
    int count = 0;
    for (Node? current = head; current != null; current = current.GetNext())
    {
        Console.Write($"{current.GetValue()} ");
        count++;
    }
    Console.WriteLine($"({count} nodes)");
}

class Node
{
    private readonly int value;
    private Node? next;                             // the link: null marks the last node

    public Node(int value, Node? next)
    {
        this.value = value;
        this.next = next;
    }

    public int GetValue() => value;

    public Node? GetNext() => next;

    public void InsertAfter(int newValue)
    {
        next = new Node(newValue, next);            // the new node takes over the old link
    }

    public void RemoveNext()
    {
        if (next != null)
        {
            next = next.next;                       // skip one node; private access, same class
        }
    }
}
