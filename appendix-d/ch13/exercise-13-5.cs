// Exercise 13.5 (solution): an encapsulated stack of integers
IntStack stack = new IntStack();
for (int i = 1; i <= 5; i++)
{
    stack.Push(i * i);
}
Console.WriteLine($"count: {stack.Count()}, capacity: {stack.Capacity()}, top: {stack.Peek()}");
Console.WriteLine($"contents: {stack.Describe()}");
Console.WriteLine($"popped {stack.Pop()} and {stack.Pop()}");
Console.WriteLine($"contents: {stack.Describe()}");
while (!stack.IsEmpty())
{
    stack.Pop();
}
try
{
    stack.Pop();
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

class IntStack
{
    private int[] items;
    private int count;

    public IntStack(int capacity = 2)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        items = new int[capacity];
    }

    public void Push(int value)
    {
        if (count == items.Length)
        {
            Array.Resize(ref items, items.Length * 2);
        }
        items[count] = value;
        count++;
    }

    public int Pop()
    {
        int top = Peek();                           // throws if the stack is empty
        count--;
        return top;
    }

    public int Peek()
    {
        if (count == 0)
        {
            throw new InvalidOperationException("The stack is empty.");
        }
        return items[count - 1];
    }

    public int Count() => count;

    public int Capacity() => items.Length;

    public bool IsEmpty() => count == 0;

    public string Describe() => $"[{string.Join(", ", items[..count])}] (top on the right)";
}
