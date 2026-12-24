// Challenge 39: a lock for each key
using System.Diagnostics;

var locks = new KeyedLock<string>();
var balances = new Dictionary<string, int[]> { ["Ana"] = [0], ["Ion"] = [0], ["Mia"] = [0] };    // the dictionary does not change
var watch = Stopwatch.StartNew();
await Task.WhenAll(Enumerable.Range(0, 30).Select(n => PayInAsync(n % 3 == 0 ? "Ana" : n % 3 == 1 ? "Ion" : "Mia")));
Console.WriteLine($"balances: {string.Join(", ", balances.Select(b => $"{b.Key} {b.Value[0]}"))}");
Console.WriteLine($"ten payments one after another, three readers together: {watch.ElapsedMilliseconds < 600}; keys left: {locks.Count}");

using (await locks.LockAsync("Ana"))
{
    using var source = new CancellationTokenSource(50);
    try
    {
        await locks.LockAsync("Ana", source.Token);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine($"gave up waiting for Ana; keys: {locks.Count}");
    }
    using (await locks.LockAsync("Ion"))
    {
        Console.WriteLine($"Ion is free all the time; keys: {locks.Count}");
    }
}
Console.WriteLine($"in the end, keys: {locks.Count}");

// Many threads, few keys: entries come and go all the time
int[] counters = new int[4];
var numbers = new KeyedLock<int>();
await Task.WhenAll(Enumerable.Range(0, 8).Select(_ => Task.Run(async () =>
{
    for (int i = 0; i < 20_000; i++)
    {
        using (await numbers.LockAsync(i % 4))
        {
            counters[i % 4]++;
        }
    }
})));
Console.WriteLine($"counters: {string.Join(" ", counters)}; keys: {numbers.Count}");

async Task PayInAsync(string name)
{
    using (await locks.LockAsync(name))
    {
        int read = balances[name][0];
        await Task.Delay(20);
        balances[name][0] = read + 1;
    }
}

sealed class KeyedLock<TKey> where TKey : notnull
{
    private sealed class Entry
    {
        public readonly SemaphoreSlim Semaphore = new(1, 1);
        public int Users;                                      // holding it or waiting for it; protected by gate
    }

    private readonly Lock gate = new();                        // held only for a few instructions
    private readonly Dictionary<TKey, Entry> entries = [];

    public int Count
    {
        get
        {
            lock (gate)
            {
                return entries.Count;
            }
        }
    }

    public async Task<IDisposable> LockAsync(TKey key, CancellationToken token = default)
    {
        Entry? entry;
        lock (gate)
        {
            if (!entries.TryGetValue(key, out entry))
            {
                entry = new Entry();
                entries.Add(key, entry);
            }
            entry.Users++;                                     // announced: from now on, nobody removes the entry
        }
        try
        {
            await entry.Semaphore.WaitAsync(token);
        }
        catch
        {
            Leave(key, entry);                                 // not entered, but no longer waiting
            throw;
        }
        return new Releaser(this, key, entry);
    }

    private void Leave(TKey key, Entry entry)
    {
        lock (gate)
        {
            if (--entry.Users == 0)
            {
                entries.Remove(key);
            }
        }
    }

    private sealed class Releaser(KeyedLock<TKey> owner, TKey key, Entry entry) : IDisposable
    {
        private bool released;

        public void Dispose()
        {
            if (!Interlocked.Exchange(ref released, true))
            {
                entry.Semaphore.Release();                     // first let the next one in...
                owner.Leave(key, entry);                       // ...then sign off
            }
        }
    }
}
