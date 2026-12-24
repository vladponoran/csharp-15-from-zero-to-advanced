// Exercise 29.5: a tiny message board with subscribing and unsubscribing
var board = new Board();
Action<string> toScreen = text => Console.WriteLine($"  screen: {text}");
board.Subscribe("returns", toScreen);
board.Subscribe("returns", text => Console.WriteLine($"  log: {text}"));
board.Subscribe("loans", toScreen);
board.Publish("returns", "Dune is back");

board.Unsubscribe("returns", text => Console.WriteLine($"  log: {text}"));   // a NEW lambda: not found
board.Publish("returns", "Emma is back");

board.Unsubscribe("returns", toScreen);                                     // the same delegate: removed
board.Publish("returns", "Walden is back");
board.Publish("loans", "Middlemarch lent");
board.Unsubscribe("loans", toScreen);
board.Publish("loans", "nobody hears this");
Console.WriteLine($"topics with subscribers: {board.Topics}");

sealed class Board
{
    private readonly Dictionary<string, Action<string>> handlers = [];

    public int Topics => handlers.Count;

    public void Subscribe(string topic, Action<string> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        handlers[topic] = handlers.TryGetValue(topic, out Action<string>? existing) ? existing + handler : handler;
    }

    public void Unsubscribe(string topic, Action<string> handler)
    {
        if (!handlers.TryGetValue(topic, out Action<string>? existing))
        {
            return;
        }
        Action<string>? rest = existing - handler;
        if (rest is null)
        {
            handlers.Remove(topic);                      // nobody left: forget the topic
        }
        else
        {
            handlers[topic] = rest;
        }
    }

    public void Publish(string topic, string text)
    {
        Console.WriteLine($"{topic}: {text}");
        if (handlers.TryGetValue(topic, out Action<string>? handler))
        {
            handler(text);
        }
    }
}
