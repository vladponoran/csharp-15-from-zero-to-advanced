#!/usr/bin/env dotnet
#:property LangVersion=preview
#:property AllowUnsafeBlocks=true
#:property Features=$(Features);updated-memory-safety-rules
// Listing 46.43: a preview: what the updated rules demand (build only)
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

int year = 1965;
int* p = &year;
Console.WriteLine(*p);                                         // 1. reading through a pointer
Console.WriteLine(ReadTwice(p));                               // 2. a method that is marked with unsafe
Reset();                                                       // 3. the same, although there is no pointer in sight
Func<int> later = Reset;                                       // 4. a delegate would hide the mark
Console.WriteLine(Unsafe.Add(ref year, 0));                    // 5. methods of .NET are marked as well
Console.WriteLine(Marshal.ReadInt32((nint)p));                 // 6. also those that hide a pointer in a number
Console.WriteLine(GetCurrentThreadId());

static unsafe int ReadTwice(int* p) => *p + *p;                // 7. the mark does not make the body an unsafe context

static unsafe int Reset() => 0;

[DllImport("kernel32")]
static extern uint GetCurrentThreadId();                       // 8. safe or unsafe? Somebody has to decide
