using System.Collections.Concurrent;
using System.Collections.Immutable;

namespace Library;

// Counts how often each title is asked for. May be used by any number of threads.
public sealed class Popularity
{
    private readonly ConcurrentDictionary<string, int> requests = new(StringComparer.OrdinalIgnoreCase);

    public int Count(string title) => requests.AddOrUpdate(title, 1, static (_, old) => old + 1);

    public int Of(string title) => requests.GetValueOrDefault(title);

    // The most popular titles at one moment; equal numbers in alphabetical order.
    public ImmutableArray<(string Title, int Requests)> Top(int count) =>
    [
        .. requests.ToArray()
                   .OrderByDescending(p => p.Value)
                   .ThenBy(p => p.Key, StringComparer.Ordinal)
                   .Take(count)
                   .Select(p => (p.Key, p.Value)),
    ];
}
