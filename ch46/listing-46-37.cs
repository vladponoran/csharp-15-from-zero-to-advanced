#!/usr/bin/env dotnet
#:property AllowUnsafeBlocks=true
// Listing 46.37: fixed, a pointer into the heap
int[] years = [1965, 1815, 1901];
Console.WriteLine($"sum: {Sum(years)}, of nothing: {Sum([])}");
Console.WriteLine($"length of a text up to the zero: {Length("Dune")}");
Console.WriteLine($"sum of a part: {SumOfSpan(years.AsSpan(1))}");

unsafe
{
    Tag tag = new() { Number = 7 };
    tag.Letters[0] = 'D';                                      // a buffer inside of the struct, without any check
    tag.Letters[1] = 'U';
    Console.WriteLine($"tag: {tag.Letters[0]}{tag.Letters[1]}, number {tag.Number}, {sizeof(Tag)} bytes");
}

static unsafe int Sum(int[] values)
{
    int sum = 0;
    fixed (int* first = values)                                // the array stays where it is until the end of the block
    {
        for (int* p = first; p < first + values.Length; p++)
        {
            sum += *p;
        }
    }
    return sum;
}

static unsafe int Length(string text)
{
    fixed (char* first = text)                                 // every string ends with a hidden zero
    {
        char* p = first;
        while (*p != '\0')
        {
            p++;
        }
        return (int)(p - first);
    }
}

static unsafe int SumOfSpan(ReadOnlySpan<int> values)
{
    int sum = 0;
    fixed (int* p = values)
    {
        for (int i = 0; i < values.Length; i++)
        {
            sum += p[i];
        }
    }
    return sum;
}

unsafe struct Tag
{
    public int Number;
    public fixed char Letters[8];                              // 16 bytes in the struct itself, not an array
}
