// Listing 8.2: assignment inside a while condition
// Console.SetIn replaces the keyboard with a string, so the listing runs without typing.
Console.SetIn(new StringReader("apples\npears\n\nplums"));

string? line;
int number = 0;
while ((line = Console.ReadLine()) != null)
{
    number++;
    Console.WriteLine($"{number}: '{line}' ({line.Length} chars)");
}
Console.WriteLine($"ReadLine returned null after {number} lines");

Console.SetIn(new StringReader("10\n20\n\n30"));
int total = 0;
while (Console.ReadLine() is string text && text.Length > 0)
{
    total += int.Parse(text);
}
Console.WriteLine($"total until the first empty line: {total}");

int value = 5;
int result;
while ((result = value * 2) < 40)
{
    value = result;
}
Console.WriteLine($"value = {value}, result = {result}");
