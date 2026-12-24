// Listing 40.10: how a channel ends, normally and with an error
using System.Threading.Channels;

Channel<int> good = Channel.CreateUnbounded<int>();
good.Writer.TryWrite(1);
good.Writer.Complete();
bool room = await good.Writer.WaitToWriteAsync();
Console.WriteLine($"after Complete:     TryWrite {good.Writer.TryWrite(2)}, WaitToWriteAsync {room}, TryComplete {good.Writer.TryComplete()}");
Console.WriteLine($"one element left:   Completion {good.Reader.Completion.IsCompleted}");
Console.WriteLine($"it can still be read: {await good.Reader.ReadAsync()}");
Console.WriteLine($"nothing left:       Completion {good.Reader.Completion.Status}");
Report("Complete again   ", await FailureOf(() => { good.Writer.Complete(); return Task.CompletedTask; }));

Channel<int> bad = Channel.CreateUnbounded<int>();
bad.Writer.TryWrite(1);
bad.Writer.Complete(new IOException("the scanner is broken"));
Console.WriteLine($"after an error, what was written before is delivered: {await bad.Reader.ReadAsync()}");
Report("ReadAllAsync     ", await FailureOf(async () => await bad.Reader.ReadAllAsync().CountAsync()));
Report("WaitToReadAsync  ", await FailureOf(async () => await bad.Reader.WaitToReadAsync()));
Report("ReadAsync        ", await FailureOf(async () => await bad.Reader.ReadAsync()));
Report("WriteAsync       ", await FailureOf(async () => await bad.Writer.WriteAsync(2)));
Report("Completion       ", await FailureOf(() => bad.Reader.Completion));

static void Report(string what, Exception? e) =>
    Console.WriteLine($"{what} {e?.GetType().Name}: {e?.Message}{(e?.InnerException is Exception inner ? $" (inner: {inner.Message})" : "")}");

static async Task<Exception?> FailureOf(Func<Task> action)
{
    try
    {
        await action();
        return null;
    }
    catch (Exception e)
    {
        return e;
    }
}
