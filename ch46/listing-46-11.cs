// Listing 46.11: finalizers
using System.Runtime.CompilerServices;

Lamp.MainThread = Environment.CurrentManagedThreadId;
Create("forgotten", dispose: false);
Create("closed", dispose: true);
var kept = new Lamp("kept until the end");

GC.Collect();                                                  // only for the demonstration
Console.WriteLine("GC.Collect has returned");
GC.WaitForPendingFinalizers();

// The object itself survives the collection that finds it: its finalizer needs it
(WeakReference shortWatch, WeakReference longWatch) = Watch();
GC.Collect();
GC.WaitForPendingFinalizers();
Console.WriteLine($"after one collection:  reachable: {shortWatch.IsAlive}, in memory: {longWatch.IsAlive}");
GC.Collect();
Console.WriteLine($"after two collections: reachable: {shortWatch.IsAlive}, in memory: {longWatch.IsAlive}");
GC.KeepAlive(kept);
Console.WriteLine("the program ends");                         // no finalizer runs for the lamp that was kept

[MethodImpl(MethodImplOptions.NoInlining)]
static void Create(string name, bool dispose)
{
    var lamp = new Lamp(name);
    if (dispose)
    {
        lamp.Dispose();
    }
}

[MethodImpl(MethodImplOptions.NoInlining)]
static (WeakReference, WeakReference) Watch()
{
    var lamp = new Lamp("watched");
    return (new WeakReference(lamp), new WeakReference(lamp, trackResurrection: true));
}

sealed class Lamp(string name) : IDisposable
{
    public static int MainThread { get; set; }

    public void Dispose()
    {
        Console.WriteLine($"  {name}: switched off by Dispose");
        GC.SuppressFinalize(this);                             // the finalizer has nothing left to do
    }

    ~Lamp()
    {
        string where = Environment.CurrentManagedThreadId == MainThread ? "the main thread" : "another thread";
        Console.WriteLine($"  {name}: the finalizer, on {where}");
    }
}
