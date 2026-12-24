// Listing 35.1: list patterns: elements by position, slices and nesting
int[][] samples = [[], [7], [7, 8], [1, 2, 3], [1, 5, 9, 1], [0, 0, 0, 0, 0]];
foreach (int[] numbers in samples)
{
    string shape = numbers switch
    {
        [] => "empty",
        [var only] => $"one element, {only}",
        [var first, var second] => $"a pair, {first} and {second}",
        [var first, .., var last] when first == last => $"starts and ends with {first}",
        [1, .. var middle, _] => $"starts with 1, middle [{string.Join(", ", middle)}]",
        [_, _, ..] => $"{numbers.Length} elements",
    };
    Console.WriteLine($"[{string.Join(", ", numbers),-13}] {shape}");
}

// Every element pattern is a full pattern: constants, relational, logical, type patterns
string[] words = ["stop", "go", "Stop"];
Console.WriteLine($"words is [\"stop\", ..]:          {words is ["stop", ..]}");
Console.WriteLine($"words is [_, {{ Length: 2 }}, ..]: {words is [_, { Length: 2 }, ..]}");
Console.WriteLine($"words is [.., not \"stop\"]:      {words is [.., not "stop"]}");

// A string is a list of characters, and its slice is a string
string tag = "#csharp";
if (tag is ['#', .. var name])
{
    Console.WriteLine($"tag name: {name} ({name.GetType().Name})");
}
Console.WriteLine($"\"Ab1\" is [>= 'A' and <= 'Z', .., >= '0' and <= '9']: {"Ab1" is [>= 'A' and <= 'Z', .., >= '0' and <= '9']}");

// A List<T> works too; its slice is a new List<T>
List<string> queue = ["Ana", "Ion", "Maria"];
if (queue is [var next, .. var later])
{
    Console.WriteLine($"next: {next}, then {later.Count} more ({later.GetType().Name}), same list: {ReferenceEquals(later, queue)}");
}

// Nested lists, a designation for the whole list, and null
int[][] grid = [[1, 0], [0, 1]];
Console.WriteLine($"grid is [[1, _], [_, 1]] g: {grid is [[1, _], [_, 1]] g} (g has {grid.Length} rows)");
int[]? missing = null;
Console.WriteLine($"null is [..]: {missing is [..]}, null is not []: {missing is not []}");
