// Exercise 38.3: a stream that ends quietly when its time is over
using System.Runtime.CompilerServices;

using var closing = new CancellationTokenSource(390);
await foreach (int reading in SensorAsync(failAt: 0).UntilCanceledAsync(closing.Token))
{
    Console.WriteLine($"reading {reading}");
}
Console.WriteLine("the loop ended normally");

using var never = new CancellationTokenSource();
try
{
    await foreach (int reading in SensorAsync(failAt: 2).UntilCanceledAsync(never.Token))
    {
        Console.WriteLine($"reading {reading}");
    }
}
catch (IOException e)
{
    Console.WriteLine($"a real failure still arrives: {e.Message}");
}

static async IAsyncEnumerable<int> SensorAsync(int failAt, [EnumeratorCancellation] CancellationToken token = default)
{
    try
    {
        for (int n = 1; ; n++)
        {
            await Task.Delay(100, token);
            yield return n == failAt ? throw new IOException("the sensor is broken") : n;
        }
    }
    finally
    {
        Console.WriteLine("  the sensor is switched off");
    }
}

static class StreamExtensions
{
    extension<T>(IAsyncEnumerable<T> source)
    {
        public async IAsyncEnumerable<T> UntilCanceledAsync([EnumeratorCancellation] CancellationToken token)
        {
            await using IAsyncEnumerator<T> e = source.GetAsyncEnumerator(token);
            while (true)
            {
                bool more;
                try
                {
                    more = await e.MoveNextAsync();            // the wait is inside the try block...
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested)
                {
                    more = false;
                }
                if (!more)
                {
                    yield break;
                }
                yield return e.Current;                        // ...and the yield outside
            }
        }
    }
}
