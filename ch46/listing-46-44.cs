#!/usr/bin/env dotnet
#:property LangVersion=preview
#:property AllowUnsafeBlocks=true
#:property Features=$(Features);updated-memory-safety-rules
// Listing 46.44: a preview: a class whose dangers are written down
using System.Runtime.InteropServices;

using (var years = new NumberBuffer(3))
{
    years[0] = 1965;
    years[2] = 1815;
    Console.WriteLine($"{years[0]} {years[1]} {years[2]}");    // ordinary, safe code
    try
    {
        years[3] = 1;
    }
    catch (ArgumentOutOfRangeException)
    {
        Console.WriteLine("3 is refused");
    }

    unsafe
    {
        // SAFETY: 2 is smaller than the length, which is 3
        Console.WriteLine($"without a check: {years.GetUnchecked(2)}");
    }
}
Console.WriteLine($"bits of 1.0f: 0x{new Bits { Number = 1.0f }.Pattern:X}, a thread: {!OperatingSystem.IsWindows() || Native.GetCurrentThreadId() > 0}");

sealed class NumberBuffer : IDisposable
{
    /// <safety>Is null, or points to Length numbers that belong to this object.</safety>
    private unsafe int* numbers;

    public NumberBuffer(int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        unsafe
        {
            // SAFETY: the new memory has exactly this length
            numbers = (int*)NativeMemory.AllocZeroed((nuint)length, sizeof(int));
        }
        Length = length;
    }

    public int Length { get; private set; }

    public int this[int index]
    {
        get
        {
            Check(index);
            unsafe
            {
                // SAFETY: the index has been checked
                return GetUnchecked(index);
            }
        }
        set
        {
            Check(index);
            unsafe
            {
                // SAFETY: the index has been checked
                numbers[index] = value;
            }
        }
    }

    /// <summary>Returns a number without any check.</summary>
    /// <safety>The index must be at least 0 and less than Length.</safety>
    public unsafe int GetUnchecked(int index)
    {
        unsafe
        {
            // SAFETY: the caller has promised it
            return numbers[index];
        }
    }

    public void Dispose()
    {
        unsafe
        {
            // SAFETY: the memory comes from AllocZeroed, and nobody can reach it afterwards, because the length is 0
            NativeMemory.Free(numbers);
            numbers = null;
        }
        Length = 0;
    }

    private void Check(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Length);
    }
}

[StructLayout(LayoutKind.Explicit)]
struct Bits                                                    // two fields at the same place
{
    [FieldOffset(0)] public safe float Number;                 // every pattern of bits is a valid number, so there is no danger
    [FieldOffset(0)] public safe uint Pattern;
}

static class Native
{
    [DllImport("kernel32")]
    public static safe extern uint GetCurrentThreadId();       // no parameters, and a plain number as the result
}
