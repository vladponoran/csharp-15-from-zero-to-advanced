// Listing 39.8: what the compiler makes of lock, and what the lock guarantees
var gate = new Lock();

lock (gate)                                                    // the statement
{
    Console.WriteLine($"lock:       held {gate.IsHeldByCurrentThread}");
}

Lock.Scope scope = gate.EnterScope();                          // the same, written out
try
{
    Console.WriteLine($"by hand:    held {gate.IsHeldByCurrentThread}");
}
finally
{
    scope.Dispose();
}

object old = new();                                            // any other object: the class Monitor
bool taken = false;
try
{
    Monitor.Enter(old, ref taken);
    Console.WriteLine($"Monitor:    held {Monitor.IsEntered(old)}");
}
finally
{
    if (taken)
    {
        Monitor.Exit(old);
    }
}

try
{
    lock (gate)
    {
        throw new IOException("the disk is full");
    }
}
catch (IOException)
{
    Console.WriteLine($"exception:  held {gate.IsHeldByCurrentThread}");               // released on every path
}

Console.WriteLine($"reentrant:  {Factorial(5)}, held {gate.IsHeldByCurrentThread}");

lock (gate)
{
    bool free = Task.Run(() =>
    {
        bool entered = gate.TryEnter();                        // another thread does not get in
        if (entered)
        {
            gate.Exit();
        }
        return entered;
    }).Result;
    Console.WriteLine($"meanwhile:  another thread got in: {free}");
}

int Factorial(int n)
{
    lock (gate)                                                // the same thread may enter again
    {
        return n <= 1 ? 1 : n * Factorial(n - 1);
    }
}
