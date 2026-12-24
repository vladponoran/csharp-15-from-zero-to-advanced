// Listing 30.15: a weak event, which does not keep its subscribers alive
using System.Runtime.CompilerServices;

var weather = new WeakEvent<string>();
var kept = new Panel("kept panel");
weather.Subscribe(kept, static (panel, forecast) => panel.Show(forecast));
SubscribeTemporaryPanel(weather);

weather.Raise("sunny");
Console.WriteLine($"subscriptions before collection: {weather.Count}");

GC.Collect();                                             // only for the demonstration
GC.WaitForPendingFinalizers();
GC.Collect();

weather.Raise("rain");
Console.WriteLine($"subscriptions after collection: {weather.Count}");
GC.KeepAlive(kept);                                       // kept is used until here

[MethodImpl(MethodImplOptions.NoInlining)]
static void SubscribeTemporaryPanel(WeakEvent<string> weather)
{
    var temporary = new Panel("temporary panel");
    weather.Subscribe(temporary, static (panel, forecast) => panel.Show(forecast));
}                                                         // nothing refers to temporary any more

sealed class Panel(string name)
{
    public void Show(string forecast) => Console.WriteLine($"  {name}: {forecast}");
}

sealed class WeakEvent<TArgs>
{
    // The subscriber is held weakly; the handler is static and receives it as an argument.
    private readonly List<(WeakReference<object> Target, Action<object, TArgs> Handler)> subscriptions = [];

    public int Count => subscriptions.Count;

    public void Subscribe<TTarget>(TTarget target, Action<TTarget, TArgs> handler) where TTarget : class
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(handler);
        subscriptions.Add((new WeakReference<object>(target), (t, args) => handler((TTarget)t, args)));
    }

    public void Raise(TArgs args)
    {
        subscriptions.RemoveAll(static s => !s.Target.TryGetTarget(out _));   // forget collected subscribers
        foreach (var (target, handler) in subscriptions.ToArray())            // a copy: handlers may subscribe
        {
            if (target.TryGetTarget(out object? subscriber))
            {
                handler(subscriber, args);
            }
        }
    }
}
