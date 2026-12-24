// Listing 26.20: a stack, last in, first out
var undo = new Stack<string>();
undo.Push("add Dune");
undo.Push("add Emma");
undo.Push("lend Emma to Ana");
Console.WriteLine($"stack, top first: {string.Join(" | ", undo)}");
Console.WriteLine($"Peek:  {undo.Peek()}");
Console.WriteLine($"Pop:   {undo.Pop()}");
Console.WriteLine($"Pop:   {undo.Pop()}");
Console.WriteLine($"left:  {string.Join(" | ", undo)} (Count {undo.Count})");

var fromArray = new Stack<int>([1, 2, 3]);           // pushed in order: 3 ends on top
var copied = new Stack<int>(fromArray);              // pushed in the order it is walked: reversed
Console.WriteLine($"from [1, 2, 3]: {string.Join(", ", fromArray)}; copied: {string.Join(", ", copied)}");

foreach (string text in new[] { "f(a[1], {b})", "f(a[1)]", "((x)" })
{
    Console.WriteLine($"{text,-14} balanced: {Balanced(text)}");
}

static bool Balanced(string text)
{
    var open = new Stack<char>();
    foreach (char c in text)
    {
        if (c is '(' or '[' or '{')
        {
            open.Push(c);
        }
        else if (c is ')' or ']' or '}')
        {
            char expected = c switch { ')' => '(', ']' => '[', _ => '{' };
            if (!open.TryPop(out char last) || last != expected)
            {
                return false;
            }
        }
    }
    return open.Count == 0;                          // nothing may stay open
}
