// Listing 38.10: WaitAsync ends the wait, not the work
Task<string> report = PrintAsync("report");                    // a method without a token
try
{
    await report.WaitAsync(TimeSpan.FromMilliseconds(100));
}
catch (TimeoutException e)
{
    Console.WriteLine($"TimeoutException: {e.Message} The task itself is {report.Status}");
}
Console.WriteLine($"asked again: {await report}");             // still the same work, now finished

using var source = new CancellationTokenSource(100);
Task<string> letter = PrintAsync("letter");
Task<string> wait = letter.WaitAsync(TimeSpan.FromSeconds(10), source.Token);      // a limit and a token
try
{
    await wait;
}
catch (OperationCanceledException)
{
    Console.WriteLine($"the wait is {wait.Status}, the task itself is {letter.Status}");
}
await letter;

Task<string> done = Task.FromResult("finished long ago");      // a completed task wins against every limit
Console.WriteLine($"limit 0:        {await done.WaitAsync(TimeSpan.Zero)}");
Console.WriteLine($"canceled token: {await done.WaitAsync(new CancellationToken(canceled: true))}");

static async Task<string> PrintAsync(string text)
{
    await Task.Delay(300);
    Console.WriteLine($"  the {text} is printed");
    return $"{text} finished";
}
