// Listing 30.14: subscriptions that know how to end themselves
var bus = new MessageBus();

Action stopScreen = bus.Subscribe(text => Console.WriteLine($"  screen: {text}"));
bus.Subscribe(text => Console.WriteLine($"  log:    {text}"));
bus.SubscribeOnce(text => Console.WriteLine($"  once:   {text}"));

bus.Send("first");
stopScreen();                                       // ends this subscription, and only this one
stopScreen();                                       // a second call does nothing
bus.Send("second");
Console.WriteLine($"listeners: {bus.ListenerCount}");

sealed class MessageBus
{
    private event Action<string>? Received;         // private: the class offers methods instead

    public int ListenerCount => Received?.GetInvocationList().Length ?? 0;

    // Returns the action that undoes the subscription.
    public Action Subscribe(Action<string> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        Received += handler;
        bool active = true;
        return () =>
        {
            if (active)
            {
                active = false;
                Received -= handler;                // the same delegate that was added
            }
        };
    }

    // A handler that removes itself after its first message.
    public void SubscribeOnce(Action<string> handler)
    {
        Action<string>? wrapper = null;
        wrapper = text =>
        {
            Received -= wrapper;
            handler(text);
        };
        Received += wrapper;
    }

    public void Send(string text) => Received?.Invoke(text);
}
