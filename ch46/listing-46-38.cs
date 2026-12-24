#!/usr/bin/env dotnet
#:property AllowUnsafeBlocks=true
// Listing 46.38: nobody checks a pointer
unsafe
{
    int* memory = stackalloc int[6];                           // all of it belongs to us, so the mistake does no harm here
    int* title = memory;                                       // 4 places for one thing
    int* price = memory + 4;                                   // and the next one directly behind it
    price[0] = 100;

    for (int i = 0; i <= 4; i++)                               // one step too many
    {
        title[i] = -1;
    }
    Console.WriteLine($"with pointers: the price is {price[0]}, and there was no error");
}

Span<int> all = stackalloc int[6];
Span<int> name = all[..4], cost = all[4..];
cost[0] = 100;
try
{
    for (int i = 0; i <= 4; i++)
    {
        name[i] = -1;
    }
}
catch (IndexOutOfRangeException)
{
    Console.WriteLine($"with spans: an exception, and the price is still {cost[0]}");
}
