// Listing 38.1: the owner asks, and the work agrees to stop
using var source = new CancellationTokenSource();              // the end of the owner: it can ask
CancellationToken token = source.Token;                        // the end of the worker: it can look

Task<int> counting = Task.Run(() => CountPrimes(token));
await Task.Delay(100);
Console.WriteLine($"before: requested {token.IsCancellationRequested}, the task has ended: {counting.IsCompleted}");
source.Cancel();
Console.WriteLine($"after:  requested {token.IsCancellationRequested}");
int found = await counting;
Console.WriteLine($"the task is {counting.Status}, it found more than 1000 primes: {found > 1000}");

static int CountPrimes(CancellationToken token)
{
    int found = 0;
    for (int n = 2; n < int.MaxValue && !token.IsCancellationRequested; n++)       // one look per number
    {
        if (IsPrime(n))
        {
            found++;
        }
    }
    return found;                                              // what is known so far
}

static bool IsPrime(int n)
{
    for (int d = 2; d <= n / d; d++)
    {
        if (n % d == 0)
        {
            return false;
        }
    }
    return true;
}
