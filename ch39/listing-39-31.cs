// Listing 39.31: a collection that lets its users wait
using System.Collections.Concurrent;

using var belt = new BlockingCollection<string>(boundedCapacity: 2);
int longest = 0;

Task packing = Task.Factory.StartNew(() =>                     // a thread of its own: it blocks most of the time
{
    foreach (string parcel in belt.GetConsumingEnumerable())   // waits for parcels, ends after CompleteAdding
    {
        longest = Math.Max(longest, belt.Count);
        Thread.Sleep(30);
        Console.WriteLine($"  packed {parcel}");
    }
    Console.WriteLine("  the belt is empty, and nothing more will come");
}, TaskCreationOptions.LongRunning);

foreach (string title in new[] { "Dune", "Emma", "Kim", "Persuasion", "Ulysses" })
{
    belt.Add(title);                                           // waits while two parcels are on the belt
}
Console.WriteLine($"everything is on the belt or packed, completed: {belt.IsCompleted}");
belt.CompleteAdding();
await packing;
Console.WriteLine($"never more than 2 on the belt: {longest <= 2}, completed: {belt.IsCompleted}");

try
{
    belt.Add("too late");
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
Console.WriteLine($"TryTake: {belt.TryTake(out _, millisecondsTimeout: 1_000)}");
