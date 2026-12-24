// Listing 37.9: what await calls, shown by an awaitable type of our own
using System.Runtime.CompilerServices;

Console.WriteLine("a bell that has already rung:");
Console.WriteLine($"  result: {await new Bell(alreadyRung: true)}");
Console.WriteLine("a bell that rings later:");
Console.WriteLine($"  result: {await new Bell(alreadyRung: false)}");

await TimeSpan.FromMilliseconds(50);                           // GetAwaiter as an extension method
Console.WriteLine("50 ms later");
(int pages, string author) = await (CountAsync(), FindAuthorAsync());
Console.WriteLine($"a tuple of tasks: {pages}, {author}");

static async Task<int> CountAsync() { await Task.Delay(20); return 412; }
static async Task<string> FindAuthorAsync() { await Task.Delay(10); return "Herbert"; }

class Bell(bool alreadyRung)
{
    public Awaiter GetAwaiter() => new(alreadyRung);

    public readonly struct Awaiter(bool alreadyRung) : INotifyCompletion
    {
        public bool IsCompleted
        {
            get
            {
                Console.WriteLine($"  IsCompleted: {alreadyRung}");
                return alreadyRung;
            }
        }

        public void OnCompleted(Action continuation)           // the rest of the method, as a delegate
        {
            Console.WriteLine("  OnCompleted: the method is paused");
            new Thread(() => { Thread.Sleep(50); continuation(); }).Start();
        }

        public string GetResult()
        {
            Console.WriteLine("  GetResult");
            return "ding";
        }
    }
}

static class AwaitExtensions
{
    extension(TimeSpan pause)
    {
        public TaskAwaiter GetAwaiter() => Task.Delay(pause).GetAwaiter();
    }

    extension<T1, T2>((Task<T1> First, Task<T2> Second) tasks)
    {
        public TaskAwaiter<(T1, T2)> GetAwaiter() => BothAsync(tasks.First, tasks.Second).GetAwaiter();
    }

    private static async Task<(T1, T2)> BothAsync<T1, T2>(Task<T1> first, Task<T2> second)
    {
        await Task.WhenAll(first, second);
        return (await first, await second);
    }
}
