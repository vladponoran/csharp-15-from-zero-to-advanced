// Listing 30.7: events with accessors written by hand
var button = new Button();
EventHandler hello = (s, e) => Console.WriteLine("  clicked: hello");
button.Click += hello;
button.Click += (s, e) => Console.WriteLine("  clicked: again");
button.Hover += (s, e) => Console.WriteLine("  hovered");
Console.WriteLine($"events with listeners: {button.ActiveEvents}");
button.SimulateClick();
button.SimulateHover();
button.Click -= hello;
button.SimulateClick();

var thermostat = new Thermostat();
thermostat.Alarm += (s, e) => Console.WriteLine("  alarm!");
try
{
    thermostat.Alarm += null;                          // the accessor decides what is accepted
}
catch (ArgumentNullException ex)
{
    Console.WriteLine($"  {ex.GetType().Name}: {ex.ParamName}");
}
thermostat.Trigger();

// Many possible events, few used: one dictionary instead of one field per event.
sealed class Button
{
    private static readonly object ClickKey = new(), HoverKey = new();
    private readonly Dictionary<object, Delegate> handlers = [];

    public event EventHandler Click
    {
        add => AddHandler(ClickKey, value);
        remove => RemoveHandler(ClickKey, value);
    }

    public event EventHandler Hover
    {
        add => AddHandler(HoverKey, value);
        remove => RemoveHandler(HoverKey, value);
    }

    public int ActiveEvents => handlers.Count;

    public void SimulateClick() => Raise(ClickKey);
    public void SimulateHover() => Raise(HoverKey);

    private void AddHandler(object key, Delegate handler) =>
        handlers[key] = Delegate.Combine(handlers.GetValueOrDefault(key), handler)!;

    private void RemoveHandler(object key, Delegate handler)
    {
        Delegate? rest = Delegate.Remove(handlers.GetValueOrDefault(key), handler);
        if (rest is null)
        {
            handlers.Remove(key);                      // forget the event when nobody listens
        }
        else
        {
            handlers[key] = rest;
        }
    }

    private void Raise(object key) =>
        (handlers.GetValueOrDefault(key) as EventHandler)?.Invoke(this, EventArgs.Empty);
}

// Accessors that check and report what happens.
sealed class Thermostat
{
    private EventHandler? alarm;                       // the field is declared by hand

    public event EventHandler Alarm
    {
        add
        {
            ArgumentNullException.ThrowIfNull(value);
            Console.WriteLine($"  subscribing {value.Method.Name}");
            alarm += value;
        }
        remove => alarm -= value;
    }

    public void Trigger() => alarm?.Invoke(this, EventArgs.Empty);   // raised through the field
}
