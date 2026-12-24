// Listing 37.2: which statements run when, and on which thread
Say("main: before the call");
Task<int> pages = CountPagesAsync("Dune");
Say($"main: the call has returned, the task is {pages.Status}");
int result = await pages;
Say($"main: after await, the result is {result}");

async Task<int> CountPagesAsync(string title)
{
    Say("  method: started");
    await Task.CompletedTask;                                  // already completed: no pause
    Say("  method: after the first await");
    await Task.Delay(100);                                     // not completed: the method returns to its caller
    Say("  method: after the second await");
    return title.Length * 103;
}

static void Say(string text)
{
    string kind = Thread.CurrentThread.IsThreadPoolThread ? "pool" : "main";
    Console.WriteLine($"[thread {Environment.CurrentManagedThreadId}, {kind}] {text}");
}
