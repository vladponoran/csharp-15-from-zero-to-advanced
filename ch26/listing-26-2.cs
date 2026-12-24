// Listing 26.2: watching a list grow
var numbers = new List<int>();
Console.WriteLine($"new list:          Count {numbers.Count}, Capacity {numbers.Capacity}");

int lastCapacity = numbers.Capacity;
for (int i = 1; i <= 40; i++)
{
    numbers.Add(i);
    if (numbers.Capacity != lastCapacity)
    {
        Console.WriteLine($"after {i,2} additions: Count {numbers.Count,2}, Capacity {numbers.Capacity}");
        lastCapacity = numbers.Capacity;
    }
}

numbers.RemoveRange(10, 30);                         // removes 30 elements, keeps the array
Console.WriteLine($"after RemoveRange: Count {numbers.Count}, Capacity {numbers.Capacity}");
numbers.TrimExcess();                                // shrinks the array to the count
Console.WriteLine($"after TrimExcess:  Count {numbers.Count}, Capacity {numbers.Capacity}");

int capacity = numbers.EnsureCapacity(15);           // at least 15: the list doubles to 20
Console.WriteLine($"EnsureCapacity(15) returned {capacity}");
capacity = numbers.EnsureCapacity(500);              // more than double: exactly 500
Console.WriteLine($"EnsureCapacity(500) returned {capacity}");

numbers.Clear();                                     // Count 0, but the array stays
Console.WriteLine($"after Clear:       Count {numbers.Count}, Capacity {numbers.Capacity}");

var sized = new List<int>(1000);                     // room for 1000 elements from the start
Console.WriteLine($"new List(1000):    Count {sized.Count}, Capacity {sized.Capacity}");

List<int> fromExpression = [1, 2, 3];
Console.WriteLine($"[1, 2, 3]:         Count {fromExpression.Count}, Capacity {fromExpression.Capacity}");

try
{
    fromExpression.Capacity = 2;                     // smaller than Count
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
