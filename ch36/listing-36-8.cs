// Listing 36.8: an exception that nobody catches, in a task and in a thread
Task task = Task.Run(() => { throw new InvalidOperationException("thrown in a task"); });
Thread.Sleep(200);
Console.WriteLine($"the task is {task.Status}, and the program goes on");

try
{
    var thread = new Thread(() => throw new InvalidOperationException("thrown in a thread"));
    thread.Start();
    thread.Join();
    Console.WriteLine("this line is never reached");
}
catch (InvalidOperationException)
{
    Console.WriteLine("neither is this one: the exception is on another stack");
}
