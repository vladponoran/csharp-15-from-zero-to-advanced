// Listing 27.4: a method named with, before and after C# 15
List<string> labels = [with(3)];              // C# 15: List<string>(capacity: 3), not a call
List<string> called = [@with(3), @with(4)];   // @with: two calls to the method below
List<string> also = [(with(5))];              // parentheses: the element no longer starts with "with ("

Console.WriteLine($"labels: Count {labels.Count}, Capacity {labels.Capacity}");
Console.WriteLine($"called: {string.Join(", ", called)}");
Console.WriteLine($"also:   {string.Join(", ", also)}");
Console.WriteLine($"direct: {with(6)}");     // outside a collection expression, a normal call

static string with(int shelf) => $"shelf {shelf}";
