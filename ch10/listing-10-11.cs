// Listing 10.11: indices from the end (^) and ranges (..)
int[] values = [10, 20, 30, 40, 50, 60];

Console.WriteLine($"values[^1] = {values[^1]}, values[^2] = {values[^2]}, values[^6] = {values[^6]}");

Index last = ^1;                                    // an Index value, stored in a variable
Index third = 2;                                    // an int converts to an Index from the start
Console.WriteLine($"last: {values[last]}, third: {values[third]}, last.IsFromEnd = {last.IsFromEnd}, last.Value = {last.Value}");
Console.WriteLine($"^1 is offset {last.GetOffset(values.Length)} in an array of {values.Length}");

Show("values[1..4]", values[1..4]);                 // from 1 up to, but not including, 4
Show("values[..2]", values[..2]);                   // the first two
Show("values[^2..]", values[^2..]);                 // the last two
Show("values[1..^1]", values[1..^1]);               // all but the first and the last
Show("values[..]", values[..]);                     // a copy of the whole array
Show("values[3..3]", values[3..3]);                 // an empty range

Range middle = 2..^2;
Console.WriteLine($"middle: Start {middle.Start}, End {middle.End}");
Show("values[middle]", values[middle]);

int[] slice = values[0..2];
slice[0] = -1;                                      // a range of an array is a copy
Console.WriteLine($"slice[0] = {slice[0]}, values[0] = {values[0]}");

string word = "Constantinople";
Console.WriteLine($"word[^4..] = {word[^4..]}, word[..^10] = {word[..^10]}, word[^1] = {word[^1]}");

try
{
    Console.WriteLine(values[^0]);
}
catch (IndexOutOfRangeException)
{
    Console.WriteLine("values[^0]: IndexOutOfRangeException, ^0 is just past the end");
}
try
{
    Show("values[4..2]", values[4..2]);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"values[4..2]: {e.GetType().Name}");
}

static void Show(string label, int[] part)
{
    Console.WriteLine($"{label,-16} -> [{string.Join(", ", part)}] (Length {part.Length})");
}
