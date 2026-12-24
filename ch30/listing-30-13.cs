// Listing 30.13: a long-lived publisher keeps short-lived subscribers alive
using System.Globalization;
using System.Runtime.CompilerServices;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var settings = new Settings();                            // lives as long as the program
WeakReference leaked = OpenAndCloseWindow(settings, unsubscribe: false);
WeakReference released = OpenAndCloseWindow(settings, unsubscribe: true);

GC.Collect();                                             // only for the demonstration (section 46.1)
GC.WaitForPendingFinalizers();
GC.Collect();

Console.WriteLine($"window that did not unsubscribe is alive: {leaked.IsAlive}");
Console.WriteLine($"window that unsubscribed is alive:        {released.IsAlive}");
Console.WriteLine($"listeners still attached to settings:     {settings.ListenerCount}");
settings.Theme = "dark";                                  // the closed window still reacts

[MethodImpl(MethodImplOptions.NoInlining)]
static WeakReference OpenAndCloseWindow(Settings settings, bool unsubscribe)
{
    var window = new Window($"window {(unsubscribe ? 2 : 1)}", settings);
    window.Close(unsubscribe);
    return new WeakReference(window);                     // nobody else refers to the window now... or so it seems
}

sealed class Settings
{
    public event EventHandler? Changed;

    public string Theme
    {
        get;
        set
        {
            field = value;
            Changed?.Invoke(this, EventArgs.Empty);
        }
    } = "light";

    public int ListenerCount => Changed?.GetInvocationList().Length ?? 0;
}

sealed class Window
{
    private readonly Settings settings;
    private readonly byte[] pixels = new byte[10_000_000];   // a big object kept alive with the window

    public Window(string title, Settings settings)
    {
        Title = title;
        this.settings = settings;
        settings.Changed += OnSettingsChanged;            // the delegate's Target is this window
    }

    public string Title { get; }

    public void Close(bool unsubscribe)
    {
        if (unsubscribe)
        {
            settings.Changed -= OnSettingsChanged;
        }
    }

    private void OnSettingsChanged(object? sender, EventArgs e) =>
        Console.WriteLine($"  {Title} redraws itself ({pixels.Length:N0} bytes), although it is closed");
}
