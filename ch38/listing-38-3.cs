// Listing 38.3: which tasks end as Canceled, and which do not
using var source = new CancellationTokenSource();
CancellationToken token = source.Token;
CancellationToken other = new(canceled: true);                 // a token of somebody else, already canceled

(string Label, Task Task)[] started =
[
    ("async method, its delay is canceled", DelayAsync()),
    ("async method, some other token",      OtherAsync()),
    ("Task.Run(action, token), throws",     Task.Run(() => { Thread.Sleep(100); token.ThrowIfCancellationRequested(); }, token)),
    ("Task.Run(action), throws",            Task.Run(() => { Thread.Sleep(100); token.ThrowIfCancellationRequested(); })),
    ("Task.Run(action, token), other token", Task.Run(() => { Thread.Sleep(100); other.ThrowIfCancellationRequested(); }, token)),
    ("Task.Run(async lambda), throws",      Task.Run(async () => { await Task.Delay(100); token.ThrowIfCancellationRequested(); })),
    ("Task.Run(action, token), ignores it", Task.Run(() => Thread.Sleep(100), token)),
];
await Task.Delay(50);                                          // everything has begun
source.Cancel();
(string Label, Task Task) late = ("Task.Run after the request", Task.Run(() => Console.WriteLine("never printed"), token));

foreach (var (label, task) in started.Append(late))
{
    string thrown = "nothing";
    try
    {
        await task;
    }
    catch (Exception e)
    {
        thrown = e.GetType().Name;
    }
    Console.WriteLine($"{label,-37} {task.Status,-15} await throws {thrown}");
}

async Task DelayAsync() => await Task.Delay(5_000, token);

async Task OtherAsync()
{
    await Task.Delay(100);
    other.ThrowIfCancellationRequested();
}
