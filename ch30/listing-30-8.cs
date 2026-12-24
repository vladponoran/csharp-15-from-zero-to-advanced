// Listing 30.8: events in hierarchies, in interfaces, static events and events in structs
var printer = new Printer();
printer.Finished += (s, e) => Console.WriteLine($"  printer finished, sender {s?.GetType().Name}");
printer.Run();                                          // raised by the base class through OnFinished
printer.Fail();                                         // raised by the derived class through OnFinished

var broken = new BrokenDerived();
broken.Done += () => Console.WriteLine("  never printed");
broken.Run();

IJob job = printer;
job.Finished += (s, e) => Console.WriteLine("  through the interface");
job.Run();

Clock.Tick += () => Console.WriteLine("  static event: tick");
Clock.Advance();

var first = new Counter();
first.Changed += () => Console.WriteLine("  struct listener A");
Counter copy = first;                                   // copies the field, and with it the list
copy.Changed += () => Console.WriteLine("  struct listener B");
Console.WriteLine("raising on the original:");
first.Raise();
Console.WriteLine("raising on the copy:");
copy.Raise();

interface IJob
{
    event EventHandler? Finished;                       // a contract: add and remove
    void Run();
}

class Job : IJob
{
    public event EventHandler? Finished;

    public void Run() => OnFinished(EventArgs.Empty);

    protected virtual void OnFinished(EventArgs e) => Finished?.Invoke(this, e);
}

sealed class Printer : Job
{
    public void Fail() => OnFinished(EventArgs.Empty);   // Finished?.Invoke(...) here would be CS0070

    protected override void OnFinished(EventArgs e)
    {
        Console.WriteLine("  Printer.OnFinished runs first");
        base.OnFinished(e);
    }
}

class BrokenBase
{
    public virtual event Action? Done;

    public void Run()
    {
        Console.WriteLine($"  base sees its own field as null: {Done is null}");
        Done?.Invoke();
    }
}

class BrokenDerived : BrokenBase
{
    public override event Action? Done;                  // a second, separate field
}

static class Clock
{
    public static event Action? Tick;
    public static void Advance() => Tick?.Invoke();
}

struct Counter
{
    public event Action? Changed;
    public void Raise() => Changed?.Invoke();
}
