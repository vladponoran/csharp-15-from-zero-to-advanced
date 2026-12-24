// Listing 37.8: an async method, and the same method written by hand as a state machine
using System.Runtime.CompilerServices;

Console.WriteLine(await DescribeAsync("Dune"));
Console.WriteLine(await DescribeByHand("Dune"));

static async Task<string> DescribeAsync(string title)
{
    int pages = await Catalog.PagesAsync(title);
    await Task.Delay(10);
    return $"{title}, {pages} pages";
}

// The caller's part: fill in the machine, run it to its first pause, return the task
static Task<string> DescribeByHand(string title)
{
    var machine = new DescribeMachine { Title = title, Builder = AsyncTaskMethodBuilder<string>.Create(), State = -1 };
    machine.Builder.Start(ref machine);                        // calls MoveNext on this thread
    return machine.Builder.Task;
}

class DescribeMachine : IAsyncStateMachine
{
    public int State;                                          // -1: running, 0 or 1: paused at an await, -2: ended
    public AsyncTaskMethodBuilder<string> Builder;             // creates the task and completes it
    public required string Title;                              // the parameter
    private int pages;                                         // a local variable that lives across an await
    private TaskAwaiter<int> pagesAwaiter;                     // what the machine is waiting for
    private TaskAwaiter delayAwaiter;

    public void MoveNext()
    {
        Console.WriteLine($"  MoveNext, state {State}");
        string result;
        try
        {
            if (State == 0) goto AfterPages;                   // resume in the middle of the method
            if (State == 1) goto AfterDelay;

            pagesAwaiter = Catalog.PagesAsync(Title).GetAwaiter();
            if (!pagesAwaiter.IsCompleted)
            {
                State = 0;
                DescribeMachine self = this;
                Builder.AwaitUnsafeOnCompleted(ref pagesAwaiter, ref self);     // "call MoveNext when it is done"
                return;                                        // the thread goes back to the caller
            }
        AfterPages:
            State = -1;
            pages = pagesAwaiter.GetResult();                  // the value, or the original exception

            delayAwaiter = Task.Delay(10).GetAwaiter();
            if (!delayAwaiter.IsCompleted)
            {
                State = 1;
                DescribeMachine self = this;
                Builder.AwaitUnsafeOnCompleted(ref delayAwaiter, ref self);
                return;
            }
        AfterDelay:
            State = -1;
            delayAwaiter.GetResult();
            result = $"{Title}, {pages} pages";
        }
        catch (Exception e)
        {
            State = -2;
            Builder.SetException(e);                           // the task becomes Faulted
            return;
        }
        State = -2;
        Builder.SetResult(result);                             // the task completes; its continuations run
    }

    public void SetStateMachine(IAsyncStateMachine stateMachine) { }
}

static class Catalog
{
    public static async Task<int> PagesAsync(string title)
    {
        await Task.Delay(10);
        return title.Length * 103;
    }
}
