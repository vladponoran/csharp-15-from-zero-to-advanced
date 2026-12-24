// Exercise 26.2: undo and redo with two stacks
var editor = new TextEditor();
editor.Type("Dune");
editor.Type(" is");
editor.Type(" long");
Console.WriteLine($"typed:      \"{editor.Text}\"");
editor.Undo();
editor.Undo();
Console.WriteLine($"undo x2:    \"{editor.Text}\" (can redo: {editor.CanRedo})");
editor.Redo();
Console.WriteLine($"redo:       \"{editor.Text}\"");
editor.Type(" great");
Console.WriteLine($"typed:      \"{editor.Text}\" (can redo: {editor.CanRedo})");
editor.Undo();
editor.Undo();
editor.Undo();
Console.WriteLine($"undo x3:    \"{editor.Text}\" (can undo: {editor.CanUndo})");
Console.WriteLine($"undo again: {editor.Undo()}");

sealed class TextEditor
{
    private readonly Stack<string> undo = new();     // earlier texts, the latest on top
    private readonly Stack<string> redo = new();     // texts that were undone

    public string Text { get; private set; } = "";
    public bool CanUndo => undo.Count > 0;
    public bool CanRedo => redo.Count > 0;

    public void Type(string addition)
    {
        undo.Push(Text);
        Text += addition;
        redo.Clear();                                // a new edit makes the undone texts unreachable
    }

    public bool Undo()
    {
        if (!undo.TryPop(out string? previous))
        {
            return false;
        }
        redo.Push(Text);
        Text = previous;
        return true;
    }

    public bool Redo()
    {
        if (!redo.TryPop(out string? next))
        {
            return false;
        }
        undo.Push(Text);
        Text = next;
        return true;
    }
}
