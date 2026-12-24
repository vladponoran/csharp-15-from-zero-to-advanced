#!/usr/bin/env dotnet
#:property AllowUnsafeBlocks=true
// Listing 46.41: functions of the operating system, and pointers to functions
using System.Runtime.InteropServices;

if (OperatingSystem.IsWindows())
{
    Console.WriteLine($"a thread of the system: {Native.GetCurrentThreadId() > 0}, the same process: {Native.GetCurrentProcessId() == Environment.ProcessId}");
}

unsafe
{
    delegate*<int, int, int> operation = &Add;                 // no object, only an address
    int sum = operation(3, 4);
    operation = &Multiply;
    Console.WriteLine($"with pointers to functions: {sum}, {operation(3, 4)}");
}

static int Add(int a, int b) => a + b;

static int Multiply(int a, int b) => a * b;

static class Native
{
    [DllImport("kernel32")]
    public static extern uint GetCurrentThreadId();

    [DllImport("kernel32")]
    public static extern int GetCurrentProcessId();
}
