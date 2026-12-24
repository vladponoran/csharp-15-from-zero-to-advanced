// Listing 10.14: spread elements: order of evaluation, empty and null sources, shared rows
int[] ordered = [Next("first"), .. Make("second"), Next("third")];
Console.WriteLine($"ordered: {string.Join(", ", ordered)}");

int[] empty = [];
int[] withEmpty = [.. empty, 1, .. empty, 2, .. empty];
Console.WriteLine($"withEmpty: {string.Join(", ", withEmpty)} (Length {withEmpty.Length})");

int[]? nothing = null;
try
{
    int[] broken = [1, .. nothing!];
    Console.WriteLine(broken.Length);
}
catch (Exception e)                                 // the exact type depends on the compiler's code
{
    Console.WriteLine($"[1, .. nothing]: {e.GetType().Name}, a null array cannot be spread");
}

int[][] rows = [[1, 2], [3, 4]];
int[][] outer = [.. rows];                          // a new outer array, the same rows
int[] flat = [.. rows[0], .. rows[1]];              // the numbers themselves
outer[0][0] = 99;
Console.WriteLine($"rows[0][0] = {rows[0][0]}, outer == rows: {outer == rows}, flat = {string.Join(", ", flat)}");

static int Next(string label)
{
    Console.WriteLine($"  evaluating {label}");
    return label.Length;
}

static int[] Make(string label)
{
    Console.WriteLine($"  evaluating {label} (a spread)");
    return [label.Length, label.Length * 10];
}
