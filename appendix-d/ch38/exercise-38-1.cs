// Exercise 38.1: a copying machine that reports whole percentages and can be stopped
using var source = new CancellationTokenSource();
var seen = new List<int>();
var display = new Direct<int>(seen.Add);
Console.WriteLine($"copied: {await CopyAsync(1_000, display)}, reports: {seen.Count}, first {seen[0]}, last {seen[^1]}");

int last = 0;
var impatient = new Direct<int>(percent =>
{
    last = percent;
    if (percent == 40)
    {
        source.Cancel();
    }
});
Task<int> copying = CopyAsync(200, impatient, source.Token);
try
{
    await copying;
}
catch (OperationCanceledException)
{
    Console.WriteLine($"{copying.Status} at {last} %");
}
Console.WriteLine($"no pages, no reports: {await CopyAsync(0, impatient, source.Token)}");

static async Task<int> CopyAsync(int pages, IProgress<int>? progress = null, CancellationToken token = default)
{
    ArgumentOutOfRangeException.ThrowIfNegative(pages);
    int reported = 0;
    for (int page = 1; page <= pages; page++)
    {
        token.ThrowIfCancellationRequested();
        if (page % 50 == 0)
        {
            await Task.Delay(5, token);                        // the machine takes a new stack of paper
        }
        int percent = (int)(100L * page / pages);
        if (percent > reported)
        {
            reported = percent;
            progress?.Report(percent);
        }
    }
    return pages;
}

class Direct<T>(Action<T> handler) : IProgress<T>
{
    public void Report(T value) => handler(value);
}
