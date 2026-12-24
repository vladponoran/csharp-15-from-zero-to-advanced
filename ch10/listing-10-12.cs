// Listing 10.12: the Index and Range types in detail
int[] values = [10, 20, 30, 40, 50, 60];

Index fromEnd = Index.FromEnd(2);                   // the same as ^2
Index fromStart = Index.FromStart(1);               // the same as 1
Console.WriteLine($"{fromEnd} -> {values[fromEnd]}, {fromStart} -> {values[fromStart]}, (^2).Equals(fromEnd): {(^2).Equals(fromEnd)}");

int k = 2;
Console.WriteLine($"values[^(k + 1)] = {values[^(k + 1)]}, values[k..(k + 3)] = {Join(values[k..(k + 3)])}");

Index start = 1;
Index end = ^1;
Range between = start..end;                         // a range built from two Index variables
Range viaConstructor = new Range(1, ^1);            // the same range
Console.WriteLine($"between.Equals(viaConstructor): {between.Equals(viaConstructor)}, values[between] = {Join(values[between])}");

Console.WriteLine($"Range.All = {Range.All}, Range.StartAt(4) = {Range.StartAt(4)}, Range.EndAt(^4) = {Range.EndAt(^4)}");
Console.WriteLine($"values[Range.StartAt(4)] = {Join(values[Range.StartAt(4)])}, values[Range.EndAt(^4)] = {Join(values[Range.EndAt(^4)])}");

string text = "Constantinople";
Console.WriteLine($"text[3..7] = {text[3..7]}, text.Substring(3, 4) = {text.Substring(3, 4)}");

int n = -1;
try
{
    Index bad = ^n;                                 // the value of an Index cannot be negative
    Console.WriteLine(bad);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"^-1: {e.GetType().Name}");
}
try
{
    Console.WriteLine(values[^7]);                  // 7 from the end of 6 elements is position -1
}
catch (IndexOutOfRangeException)
{
    Console.WriteLine("values[^7]: IndexOutOfRangeException");
}

static string Join(int[] items) => "[" + string.Join(", ", items) + "]";
