// Listing 5.9: shift counts are masked, and a few classic bit tricks
using System.Numerics;

int one = 1;
long oneL = 1;
Console.WriteLine($"1 << 31 = {one << 31}");
Console.WriteLine($"1 << 32 = {one << 32}");
Console.WriteLine($"1 << 33 = {one << 33}");
Console.WriteLine($"1L << 32 = {oneL << 32}");
Console.WriteLine($"1L << 64 = {oneL << 64}");
Console.WriteLine($"1L << 65 = {oneL << 65}");

int count = -1;
Console.WriteLine($"1 << -1 = {one << count}");
byte small = 1;
Console.WriteLine($"(byte)1 << 9 = {small << 9}, (byte)1 << 33 = {small << 33}");

Console.WriteLine($"~5 = {~5}, -5 - 1 = {-5 - 1}");
foreach (int n in new[] { 1, 6, 64, 100 })
{
    bool powerOfTwo = n > 0 && (n & (n - 1)) == 0;
    Console.WriteLine($"{n,3}: {n:B8}, power of two: {powerOfTwo}, bits set: {BitOperations.PopCount((uint)n)}");
}
uint pattern = 0x8000_0001;
Console.WriteLine($"RotateLeft(0x80000001, 1) = 0x{BitOperations.RotateLeft(pattern, 1):X8}");
