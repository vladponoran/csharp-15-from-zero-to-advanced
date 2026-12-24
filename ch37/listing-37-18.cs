// Listing 37.18: a ValueTask is awaited once
using System.Runtime.CompilerServices;

ValueTask<int> reading = ReadSensorAsync(21);
Console.WriteLine($"first await:  {await reading}");
try
{
    Console.WriteLine($"second await: {await reading}");
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"second await: {e.GetType().Name}: {e.Message}");
}

Task<int> task = ReadSensorAsync(22).AsTask();                 // a real task: any number of awaits
Console.WriteLine($"as a task:    {await task}, {await task}");
int[] all = await Task.WhenAll(ReadSensorAsync(23).AsTask(), ReadSensorAsync(24).AsTask());
Console.WriteLine($"WhenAll:      {string.Join(", ", all)}");

ValueTask<int> known = ValueTask.FromResult(25);               // no task object at all
Console.WriteLine($"known:        completed {known.IsCompletedSuccessfully}, {await known}");
Console.WriteLine($"size:         {Unsafe.SizeOf<ValueTask<int>>()} bytes; a reference has {IntPtr.Size}");

// This builder takes the objects behind its ValueTasks from a pool, and uses them again
[AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder<>))]
static async ValueTask<int> ReadSensorAsync(int value)
{
    await Task.Delay(20);
    return value;
}
