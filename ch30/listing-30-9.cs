// Listing 30.9: declarations of events that the compiler refuses (build only)
class Widget
{
    public event int Count;                              // CS0066: not a delegate type

    public event EventHandler Opened                     // CS0065: add without remove
    {
        add { }
    }
}

interface INotifier
{
    event EventHandler Changed = null;                   // CS0068: an initializer in an interface
}

class Notifier : INotifier
{
    event EventHandler INotifier.Changed;                // CS0071: explicit implementation needs accessors
}

readonly struct Reading
{
    public event EventHandler? Updated;                  // CS8342: field-like event in a readonly struct
}
