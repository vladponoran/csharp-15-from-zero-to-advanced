#!/usr/bin/env dotnet
#:property AllowUnsafeBlocks=true
// Listing 46.36: pointers
unsafe
{
    int year = 1965;
    int* p = &year;                                            // the address of the variable
    *p = 1815;                                                 // what is at this address
    Console.WriteLine($"year: {year}, size of a pointer: {sizeof(int*)} bytes, sizeof(nint): {sizeof(nint)}");

    Point point = new() { X = 3, Y = 4 };
    Point* q = &point;
    q->X = 30;                                                 // short for (*q).X
    Console.WriteLine($"point: {point.X}, {point.Y}, sizeof(Point): {sizeof(Point)}");

    int* numbers = stackalloc int[4] { 10, 20, 30, 40 };
    int* third = numbers + 2;                                  // two elements further, so 8 bytes
    Console.WriteLine($"*third: {*third}, third[1]: {third[1]}, third[-1]: {third[-1]}");
    Console.WriteLine($"distance: {third - numbers} elements, {(byte*)third - (byte*)numbers} bytes, before: {numbers < third}");

    int value = 0x01020304;
    byte* bytes = (byte*)&value;                               // the same memory, seen as bytes
    Console.WriteLine($"the bytes of 0x01020304: {bytes[0]} {bytes[1]} {bytes[2]} {bytes[3]}");

    void* anything = p;                                        // any pointer converts to void*, and back with a cast
    Console.WriteLine($"through void*: {*(int*)anything}, null: {anything == null}");
}

Console.WriteLine($"swapped: {Swapped(1, 2)}");

static unsafe (int, int) Swapped(int a, int b)                 // the whole method is an unsafe context
{
    Swap(&a, &b);
    return (a, b);
}

static unsafe void Swap(int* a, int* b) => (*a, *b) = (*b, *a);

struct Point { public int X; public int Y; }
