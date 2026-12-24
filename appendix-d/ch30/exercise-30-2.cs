// Exercise 30.2: an event that replays its latest values to every new subscriber
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var prices = new ReplayEvent<decimal>(capacity: 2);
prices.Published += p => Console.WriteLine($"  early listener: {p}");
prices.Publish(10.5m);
prices.Publish(11.0m);
prices.Publish(11.25m);

Console.WriteLine("a late listener subscribes:");
Action<decimal> late = p => Console.WriteLine($"  late listener: {p}");
prices.Published += late;                                  // receives 11.0 and 11.25 at once

prices.Publish(12m);
prices.Published -= late;
prices.Publish(12.5m);
Console.WriteLine($"remembered: {string.Join(", ", prices.Latest)}");

sealed class ReplayEvent<T>(int capacity)
{
    private readonly Queue<T> latest = new();
    private Action<T>? handlers;

    public IReadOnlyCollection<T> Latest => latest;

    public event Action<T> Published
    {
        add
        {
            ArgumentNullException.ThrowIfNull(value);
            foreach (T item in latest)                     // the newcomer catches up first
            {
                value(item);
            }
            handlers += value;
        }
        remove => handlers -= value;
    }

    public void Publish(T item)
    {
        if (latest.Count == capacity)
        {
            latest.Dequeue();
        }
        latest.Enqueue(item);
        handlers?.Invoke(item);
    }
}
