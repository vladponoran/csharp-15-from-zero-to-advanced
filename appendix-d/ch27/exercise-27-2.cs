// Exercise 27.2: an editor whose versions are immutable lists
using System.Collections.Immutable;

var editor = new Editor();
editor.Append("Chapter 1");
editor.Append("It was a dark night.");
editor.Replace(1, "It was a bright morning.");
editor.Append("The end.");
Print("now", editor.Lines);

ImmutableList<string> kept = editor.Lines;                    // a version can be kept for free
editor.Undo();
Print("undo", editor.Lines);
editor.Undo();
Print("undo", editor.Lines);
Console.WriteLine($"kept is still {kept.Count} lines; versions left to undo: {editor.UndoCount}");
editor.Undo();
editor.Undo();
Console.WriteLine($"Undo on the first version: {editor.Undo()}");

static void Print(string label, ImmutableList<string> lines) =>
    Console.WriteLine($"{label,-5}{lines.Count} lines: {string.Join(" | ", lines)}");

class Editor
{
    private ImmutableStack<ImmutableList<string>> previous = [];

    public ImmutableList<string> Lines { get; private set; } = [];
    public int UndoCount { get; private set; }

    public void Append(string line) => Change(Lines.Add(line));
    public void Replace(int index, string line) => Change(Lines.SetItem(index, line));

    public bool Undo()
    {
        if (previous.IsEmpty)
        {
            return false;
        }
        previous = previous.Pop(out ImmutableList<string> last);
        Lines = last;
        UndoCount--;
        return true;
    }

    private void Change(ImmutableList<string> next)
    {
        previous = previous.Push(Lines);                       // no copy: the old version is shared
        Lines = next;
        UndoCount++;
    }
}
