// Challenge 36: a small task of our own, built on Thread
Job<int> pages = Job.Run(() => { Thread.Sleep(100); return 412; });
Job<string> report = pages.Then(p => p * 2).Then(p => $"{p} pages in two copies");
Console.WriteLine($"completed at once: {report.IsCompleted}");
Console.WriteLine(report.Result);
Console.WriteLine($"completed now: {report.IsCompleted}, read again: {report.Result}");

Job<int> bad = Job.Run(() => int.Parse("many"));
Job<int> after = bad.Then(n => n + 1);
try
{
    Console.WriteLine(after.Result);
}
catch (AggregateException e)
{
    Console.WriteLine($"{e.InnerExceptions.Count} level(s): {e.InnerException!.GetType().Name}, {e.InnerException.Message}");
}
Console.WriteLine($"after failed: {after.Exception is not null}");

Job<int>[] squares = Enumerable.Range(1, 5).Select(n => Job.Run(() => { Thread.Sleep(60 - n * 10); return n * n; })).ToArray();
Console.WriteLine($"all: {string.Join(" ", Job.All(squares).Result)}");

// The price: one thread per job, blocked while it waits for the job before it
Job<int> chain = Job.Run(() => { Thread.Sleep(200); return 0; });
for (int i = 0; i < 100; i++)
{
    chain = chain.Then(n => n + 1);
}
Console.WriteLine($"live job threads in a chain of 101: {Job.CountAlive(chain)}, result {chain.Result}");

static class Job
{
    public static Job<T> Run<T>(Func<T> work) => new(work, null);

    // A job that waits for all the others; the first failure, in the order of the array, is the one it reports
    public static Job<T[]> All<T>(Job<T>[] jobs) => Run(() => Array.ConvertAll(jobs, job => job.GetValue()));

    public static int CountAlive(IJob? job)
    {
        int alive = 0;
        for (; job is not null; job = job.Previous)
        {
            alive += job.IsCompleted ? 0 : 1;
        }
        return alive;
    }
}

interface IJob
{
    bool IsCompleted { get; }
    IJob? Previous { get; }
}

sealed class Job<T> : IJob
{
    private readonly Thread thread;
    private T? value;                                     // written by the thread, read only after Join
    private Exception? failure;

    public Job(Func<T> work, IJob? previous)
    {
        ArgumentNullException.ThrowIfNull(work);
        Previous = previous;
        thread = new Thread(() =>
        {
            try
            {
                value = work();
            }
            catch (Exception e)                           // kept for whoever asks; it must not leave the thread
            {
                failure = e;
            }
        }) { IsBackground = true };
        thread.Start();
    }

    public IJob? Previous { get; }
    public bool IsCompleted => !thread.IsAlive;

    // Like Task.Result: waits, then returns the value or throws an AggregateException
    public T Result
    {
        get
        {
            thread.Join();
            return failure is null ? value! : throw new AggregateException(failure);
        }
    }

    public AggregateException? Exception
    {
        get
        {
            thread.Join();
            return failure is null ? null : new AggregateException(failure);
        }
    }

    // Like GetAwaiter().GetResult(): the original exception, with its stack trace
    public T GetValue()
    {
        thread.Join();
        if (failure is not null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
        }
        return value!;
    }

    public Job<TNext> Then<TNext>(Func<T, TNext> next) => new(() => next(GetValue()), this);
}
