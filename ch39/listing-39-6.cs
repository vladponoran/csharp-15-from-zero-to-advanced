// Listing 39.6: a change that another thread never sees
#:property Optimize=true

var worker = new Worker();
Console.WriteLine($"ordinary field:  the loop has ended: {EndsAfter(worker.WaitOrdinary, () => worker.Stop = true)}");
Console.WriteLine($"volatile field:  the loop has ended: {EndsAfter(worker.WaitVolatile, () => worker.VolatileStop = true)}");
worker.Stop = false;
Console.WriteLine($"Volatile.Read:   the loop has ended: {EndsAfter(worker.WaitRead, () => Volatile.Write(ref worker.Stop, true))}");

static bool EndsAfter(ThreadStart loop, Action stop)
{
    var thread = new Thread(loop) { IsBackground = true };     // must not keep the process alive
    thread.Start();
    Thread.Sleep(500);                                         // the loop is running, and has been optimized
    stop();
    return thread.Join(1_000);
}

class Worker
{
    public bool Stop;
    public volatile bool VolatileStop;

    public void WaitOrdinary()
    {
        int rounds = 0;
        while (!Stop)
        {
            rounds++;
        }
    }

    public void WaitVolatile()
    {
        int rounds = 0;
        while (!VolatileStop)
        {
            rounds++;
        }
    }

    public void WaitRead()
    {
        int rounds = 0;
        while (!Volatile.Read(ref Stop))
        {
            rounds++;
        }
    }
}
