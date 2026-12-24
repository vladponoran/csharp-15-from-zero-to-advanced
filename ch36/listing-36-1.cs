// Listing 36.1: the process and the threads it starts with
using System.Diagnostics;

using Process process = Process.GetCurrentProcess();
Thread main = Thread.CurrentThread;

Console.WriteLine($"process:            {process.ProcessName}, id {process.Id}");
Console.WriteLine($"logical processors: {Environment.ProcessorCount}");
Console.WriteLine($"threads already running in the process: {process.Threads.Count}");

Console.WriteLine();
Console.WriteLine("the thread that runs this line:");
Console.WriteLine($"  ManagedThreadId    {main.ManagedThreadId} (Environment.CurrentManagedThreadId: {Environment.CurrentManagedThreadId})");
Console.WriteLine($"  Name               {main.Name ?? "(none)"}");
Console.WriteLine($"  IsBackground       {main.IsBackground}");
Console.WriteLine($"  IsThreadPoolThread {main.IsThreadPoolThread}");
Console.WriteLine($"  Priority           {main.Priority}");
Console.WriteLine($"  ThreadState        {main.ThreadState}");
