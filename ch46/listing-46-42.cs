#!/usr/bin/env dotnet
#:property LangVersion=preview
#:property AllowUnsafeBlocks=true
// Listing 46.42: a preview: only the access is unsafe
int year = 1965;
int* p = &year;                                                // no unsafe context: nothing is read here
int[] numbers = [10, 20, 30];

fixed (int* first = numbers)                                   // the same for fixed ...
{
    int* last = first + numbers.Length - 1;                    // ... and for arithmetic
    unsafe
    {
        Console.WriteLine($"the last one: {*last}");           // here the memory is read
    }
}
Console.WriteLine($"sizeof(Guid): {sizeof(Guid)}, year: {unsafe(*p)}");

try
{
    throw new InvalidOperationException("a test");
}
catch (InvalidOperationException) when (unsafe(*p) == 1965)    // a place where no block is possible
{
    Console.WriteLine($"caught, because the year is {year}");
}
