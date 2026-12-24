// Listing 36.9: the life of a task, read through its Status
var cold = new Task<int>(() => { Thread.Sleep(200); return 42; });       // created, not started
Console.WriteLine($"new Task:       {Describe(cold)}");
cold.Start();
Thread.Sleep(50);
Console.WriteLine($"while it runs:  {Describe(cold)}");
Console.WriteLine($"result:         {cold.Result}");
Console.WriteLine($"afterwards:     {Describe(cold)}");

Task failed = Task.Run(() => { throw new FormatException("bad input"); });
Task delay = Task.Delay(100);                                            // no code to run: a timer completes it
Task next = delay.ContinueWith(_ => { });
Thread.Sleep(30);
Console.WriteLine($"failed:         {Describe(failed)}");
Console.WriteLine($"Task.Delay:     {Describe(delay)}");
Console.WriteLine($"a continuation: {Describe(next)}");

// Tasks that are born completed
Console.WriteLine($"CompletedTask:  {Describe(Task.CompletedTask)}");
Console.WriteLine($"FromResult(7):  {Describe(Task.FromResult(7))}, Result = {Task.FromResult(7).Result}");
Console.WriteLine($"FromException:  {Describe(Task.FromException(new IOException("disk")))}");

try
{
    cold.Start();
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}
try
{
    delay.Start();
}
catch (InvalidOperationException e)
{
    Console.WriteLine($"{e.GetType().Name}: {e.Message}");
}

static string Describe(Task task) =>
    $"{task.Status,-20} completed: {task.IsCompleted,-5} successfully: {task.IsCompletedSuccessfully,-5} faulted: {task.IsFaulted}";
