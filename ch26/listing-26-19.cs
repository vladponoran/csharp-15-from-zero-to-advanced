// Listing 26.19: a queue, first in, first out
var waiting = new Queue<string>();
waiting.Enqueue("Ana");
waiting.Enqueue("Ion");
waiting.Enqueue("Maria");
Console.WriteLine($"waiting:  {string.Join(", ", waiting)} (Count {waiting.Count})");
Console.WriteLine($"Peek:     {waiting.Peek()}, still {waiting.Count} waiting");
Console.WriteLine($"Dequeue:  {waiting.Dequeue()}, then {waiting.Dequeue()}");
waiting.Enqueue("Dan");
Console.WriteLine($"waiting:  {string.Join(", ", waiting)}");
Console.WriteLine($"Contains Dan: {waiting.Contains("Dan")}");

while (waiting.TryDequeue(out string? reader))       // the Try pattern: stops when the queue is empty
{
    Console.WriteLine($"  serving {reader}");
}

try
{
    waiting.Dequeue();
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
Console.WriteLine($"TryPeek on empty: {waiting.TryPeek(out string? next)}, next is {next ?? "null"}");

var numbers = new Queue<int>([1, 2, 3]);             // filled from a collection, in its order
int[] asArray = numbers.ToArray();                   // the order in which Dequeue would return them
Console.WriteLine($"from [1, 2, 3]: ToArray gives {string.Join(", ", asArray)}");
