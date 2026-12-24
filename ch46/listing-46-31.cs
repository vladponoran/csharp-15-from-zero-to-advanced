// Listing 46.31: borrowing an array
using System.Buffers;

ArrayPool<int> pool = ArrayPool<int>.Shared;

int[] first = pool.Rent(100);
Console.WriteLine($"asked for 100, received {first.Length}");
first.AsSpan(0, 100).Fill(7);
pool.Return(first);

int[] second = pool.Rent(120);
Console.WriteLine($"the same array: {second == first}, and it is not empty: {second[0]}, {second[99]}, {second[100]}");
pool.Return(second, clearArray: true);

int[] third = pool.Rent(128);
Console.WriteLine($"after clearArray: {third[0]}");
int[] fourth = pool.Rent(128);                                 // the first one has not come back yet
Console.WriteLine($"a second one at the same time is another array: {fourth != third}");
pool.Return(third);
pool.Return(fourth);

Console.WriteLine($"sizes: {pool.Rent(1).Length}, {pool.Rent(17).Length}, {pool.Rent(1000).Length}, {pool.Rent(1025).Length}, {pool.Rent(0).Length}");
try
{
    pool.Return(new int[100]);                                 // an array that never came from the pool
}
catch (ArgumentException e)
{
    Console.WriteLine(e.Message);
}
