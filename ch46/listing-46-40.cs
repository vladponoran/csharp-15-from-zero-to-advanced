#!/usr/bin/env dotnet
// Listing 46.40: other names for the same memory, without the word unsafe
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

Color[] pixels = [new(1, 2, 3, 4), new(5, 6, 7, 8)];
Span<byte> bytes = MemoryMarshal.AsBytes(pixels.AsSpan());
bytes[0] = 100;
Console.WriteLine($"{bytes.Length} bytes: {string.Join(" ", bytes.ToArray())}, the first pixel: {pixels[0]}");

Span<int> numbers = MemoryMarshal.Cast<byte, int>(bytes);
Console.WriteLine($"as {numbers.Length} ints: 0x{numbers[0]:X8} 0x{numbers[1]:X8}");
Console.WriteLine($"read in a given order: 0x{BinaryPrimitives.ReadInt32BigEndian(bytes):X8}");

// The class Unsafe checks nothing at all
int[] years = [1965, 1815, 1901];
ref int first = ref years[0];
Console.WriteLine($"two further: {Unsafe.Add(ref first, 2)}");
object text = "Dune";
Console.WriteLine($"without a check of the type: {Unsafe.As<string>(text).Length}");
Console.WriteLine($"a double as bits: 0x{BitConverter.DoubleToInt64Bits(1.0):X}, with Unsafe: 0x{Unsafe.BitCast<double, long>(1.0):X}");

readonly record struct Color(byte Red, byte Green, byte Blue, byte Alpha);
