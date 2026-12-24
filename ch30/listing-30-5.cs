// Listing 30.5: a cancelable "before" event and a plain "after" event
using System.ComponentModel;

var editor = new Editor("notes.txt");
editor.Closing += (sender, e) =>
{
    if (((Editor)sender!).HasChanges)
    {
        Console.WriteLine("  first listener: unsaved changes, cancel");
        e.Cancel = true;
    }
};
editor.Closed += (sender, e) => Console.WriteLine("  closed");

editor.Type("hello");
Console.WriteLine($"Close() returned {editor.Close()}");
editor.Save();
Console.WriteLine($"Close() returned {editor.Close()}");

var careless = new Editor("draft.txt");
careless.Closing += (sender, e) => e.Cancel = true;                    // says no
careless.Closing += (sender, e) => e.Cancel = false;                   // and this one overrules it
careless.Type("text");
Console.WriteLine($"draft.txt: Close() returned {careless.Close()}");

var strict = new Editor("report.txt");
strict.Closing += (sender, e) => e.Cancel = true;
strict.Closing += (sender, e) => e.Cancel |= false;                    // keeps an earlier "no"
Console.WriteLine($"report.txt: Close() returned {strict.Close()}");

sealed class Editor(string file)
{
    public string File { get; } = file;
    public bool HasChanges { get; private set; }
    public bool IsOpen { get; private set; } = true;

    public event EventHandler<CancelEventArgs>? Closing;   // before: listeners may say no
    public event EventHandler? Closed;                     // after: nothing to decide

    public void Type(string text) => HasChanges = true;
    public void Save() => HasChanges = false;

    public bool Close()
    {
        var e = new CancelEventArgs();
        Closing?.Invoke(this, e);
        if (e.Cancel)
        {
            return false;
        }
        IsOpen = false;
        Closed?.Invoke(this, EventArgs.Empty);
        return true;
    }
}
