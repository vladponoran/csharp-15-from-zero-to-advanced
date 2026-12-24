// Listing 46.12: the pattern for classes that others derive from
using System.Runtime.CompilerServices;

using (var device = new LabelPrinter())
{
    device.Print("Dune");
}
Console.WriteLine("and now without Dispose:");
Forget();
GC.Collect();                                                  // only for the demonstration
GC.WaitForPendingFinalizers();

[MethodImpl(MethodImplOptions.NoInlining)]
static void Forget() => new LabelPrinter().Print("Emma");

class Device : IDisposable
{
    protected bool Disposed { get; private set; }

    public Device() => Console.WriteLine("  Device: line opened");

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!Disposed)
        {
            Console.WriteLine($"  Device: line closed (disposing: {disposing})");       // something outside of .NET: always
            Disposed = true;
        }
    }

    ~Device() => Dispose(disposing: false);
}

class LabelPrinter : Device
{
    private readonly StringWriter paper = new();

    public void Print(string title)
    {
        ObjectDisposedException.ThrowIf(Disposed, this);
        paper.Write(title);
        Console.WriteLine($"  printed: {title}");
    }

    protected override void Dispose(bool disposing)
    {
        if (!Disposed)
        {
            if (disposing)
            {
                paper.Dispose();                               // another object: only when Dispose was called
            }
            Console.WriteLine($"  LabelPrinter: finished (disposing: {disposing})");
        }
        base.Dispose(disposing);                               // the base class comes last
    }
}
