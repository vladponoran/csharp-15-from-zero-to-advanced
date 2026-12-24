// Listing 37.22: testing async code with a runner of a few lines
await RunAsync("retries twice", async () =>
{
    var pauses = new List<int>();                              // the test records the pauses instead of waiting
    int calls = 0;
    string answer = await Retry.RunAsync(
        () => ++calls < 3 ? Task.FromException<string>(new IOException("busy")) : Task.FromResult("done"),
        3, ms => { pauses.Add(ms); return Task.CompletedTask; });
    Check(answer == "done" && calls == 3 && pauses is [100, 200], $"calls {calls}, pauses {string.Join(" ", pauses)}");
});
await RunAsync("gives up", async () =>
{
    IOException e = await ThrowsAsync<IOException>(() =>
        Retry.RunAsync(() => Task.FromException<int>(new IOException("busy")), 2, _ => Task.CompletedTask));
    Check(e.Message == "busy", e.Message);
});
await RunAsync("waits for the job", async () =>
{
    var gate = new TaskCompletionSource<int>();                // the test decides when the job ends
    Task<int> running = Retry.RunAsync(() => gate.Task, 1, _ => Task.CompletedTask);
    Check(!running.IsCompleted, "completed too early");
    gate.SetResult(7);
    Check(await running == 7, "wrong result");
});
await RunAsync("wrong on purpose", async () =>
{
    await Task.Delay(10);
    Check(1 + 1 == 3, "1 + 1 is not 3");
});
await RunAsync("forgot to await", () =>
{
    _ = ThrowsAsync<IOException>(() => Task.Delay(10));        // fails, but only after the test has ended
    return Task.CompletedTask;
});

static async Task RunAsync(string name, Func<Task> test)       // Func<Task>: the runner can await the test
{
    try
    {
        await test();
        Console.WriteLine($"passed  {name}");
    }
    catch (Exception e)
    {
        Console.WriteLine($"FAILED  {name}: {e.Message}");
    }
}

static void Check(bool condition, string message)
{
    if (!condition)
    {
        throw new InvalidOperationException(message);
    }
}

static async Task<TException> ThrowsAsync<TException>(Func<Task> action) where TException : Exception
{
    try
    {
        await action();
    }
    catch (TException e)
    {
        return e;
    }
    throw new InvalidOperationException($"no {typeof(TException).Name} was thrown");
}

static class Retry
{
    // The pause is a parameter: Task.Delay in the program, something faster in a test
    public static async Task<T> RunAsync<T>(Func<Task<T>> job, int attempts, Func<int, Task>? pause = null)
    {
        pause ??= Task.Delay;
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return await job();
            }
            catch (IOException) when (attempt < attempts)
            {
                await pause(100 * attempt);
            }
        }
    }
}
