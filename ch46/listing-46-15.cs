// Listing 46.15: a span is a view, not a copy
int[] loans = [3, 7, 2, 9, 4, 6, 1];                           // one number for each day of a week

int[] copy = loans[5..];                                       // a range of an array: a new array
Span<int> weekend = loans.AsSpan(5, 2);                        // a view of the last two elements
weekend[0] = 60;
copy[1] = 100;
Console.WriteLine($"the array: {string.Join(" ", loans)}, the copy: {string.Join(" ", copy)}");

Span<int> all = loans;                                         // an array converts to a span by itself
Span<int> middle = all[2..5];                                  // a range of a span: another view
middle.Fill(0);
Console.WriteLine($"after Fill: {string.Join(" ", loans)}, length of the view: {middle.Length}");

foreach (ref int number in weekend)                            // the element itself, not a copy
{
    number += 1;
}
Console.WriteLine($"after the loop: {string.Join(" ", loans)}");

ReadOnlySpan<char> title = "The Left Hand of Darkness";
ReadOnlySpan<char> word = title[4..8];
Console.WriteLine($"a part of a text: {word}, {word.Length} letters, first: {word[0]}, as a string: {word.ToString()}");

Span<int> numbers = stackalloc int[3];                         // memory on the stack, without any array
numbers[0] = 1965;
Console.WriteLine($"on the stack: {string.Join(" ", numbers.ToArray())}");

try
{
    middle[3] = 1;                                             // the array has an element there, the view does not
}
catch (IndexOutOfRangeException e)
{
    Console.WriteLine(e.Message);
}
Console.WriteLine($"empty: {default(Span<int>).IsEmpty}, from null: {((int[]?)null).AsSpan().Length}");
